. "../publishutils.ps1"

$PublishFolder = "$PSScriptRoot/bin/publish"
$MainProject = "Vcon.csproj"

Write-Host "--- Removing (old) folder $PublishFolder ---"
Remove-Item -Recurse -Force $PublishFolder 2> $null

Write-Host "--- Starting build ---"
dotnet publish --output bin/publish --configuration Release

# $CommonFullVersion = GetVersionFromCsproj "..\Common\Common.csproj"
# $VthlLibraryHs4FullVersion = GetVersionFromCsproj "..\VthlLibrary.Hs4\VthlLibrary.Hs4.csproj"
# $VthlLibraryVconFullVersion = GetVersionFromCsproj "..\VthlLibrary.Vcon\VthlLibrary.Vcon.csproj"
$MainFullVersion = GetVersionFromCsproj "Vcon.csproj"

$VersionFile =
"## Version of main assembly (= the one in the file name)
- $MainProject : ``$MainFullVersion``

## Versions of referenced assemblies:
"

$ReferencedProjects = GetReferencedProjects $MainProject
foreach($Project in $ReferencedProjects)
{
    $Version = GetVersionFromCsproj $Project
    $ProjectShort = $Project.split("\")[-1]
    $VersionFile = $VersionFile + "- $ProjectShort : ``$Version``" + [System.Environment]::NewLine
}

WriteUtf8NoBom "$PublishFolder/ReleaseVersion_$MainFullVersion.md" $VersionFile

Write-Host "--- Building Docker image: vcon_image ---"
docker image rm vcon_image
docker build -t vcon_image -f Dockerfile .

Write-Host "--- Saving Docker image: bin/publish/vcon_image.tar ---"
docker save --output bin/publish/vcon_image.tar vcon_image

Write-Host "--- Compiling license information ---"

Write-Host "--- ... for dotnet ---"
$DotnetDir = "$PublishFolder/openSourceInformation/dotnet"
New-Item -Path $DotnetDir -ItemType "directory" > $null
Copy-Item -Path "c:\Program Files\dotnet\LICENSE.txt" -Destination $DotnetDir
Copy-Item -Path "c:\Program Files\dotnet\ThirdPartyNotices.txt" -Destination $DotnetDir

Write-Host "--- ... for nuget ---"
$NugetDir = "$PublishFolder/openSourceInformation/nuget"
New-Item -Path $NugetDir -ItemType "directory" > $null
# Using https://www.nuget.org/packages/dotnet-project-licenses/2.5.0
dotnet-project-licenses.exe -o -t -md -e -c -l Warning -f $NugetDir -i $MainProject

Write-Host "--- ... for docker ---"
$DockerDir = "$PublishFolder/openSourceInformation/docker"
New-Item -Path $DockerDir -ItemType "directory" > $null

$ImageLicenseInfo = & docker run --rm --entrypoint python3 vcon_image /LicenseInfo/GetLicenseInformation.py
WriteUtf8NoBom "$DockerDir/DockerImageLicenses.md" $ImageLicenseInfo 

$containerId = & docker run --rm -d --entrypoint /bin/bash vcon_image -c 'sleep infinity'
$filesLs = docker exec $containerId sh -c 'cd /usr/share/common-licenses && ls'
[string[]]$files = $filesLs.split(" ")

function CopyLicenseFile{
    param(
        $filename
    )
    docker cp "$containerId`:/usr/share/common-licenses/$filename" $DockerDir 2> $null
}

for ($i = 0; $i -lt $files.Length; $i+=1){
    CopyLicenseFile $files[$i]
}

docker cp "$containerId`:/usr/share/dotnet/LICENSE.txt" "$DockerDir/dotnet_LICENSE.txt" 2> $null
docker cp "$containerId`:/usr/share/dotnet/ThirdPartyNotices.txt" "$DockerDir/dotnet_ThirdPartyNotices.txt" 2> $null

docker stop $containerId > $null

Write-Host "--- Done! ---"

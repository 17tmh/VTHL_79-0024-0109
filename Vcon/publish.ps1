. "../publishutils.ps1"

$PublishFolder = "$PSScriptRoot/bin/publish"
$MainProject = "Vcon.csproj"
$ImageName = "vcon_image"

Write-Host "--- Removing (old) folder $PublishFolder ---"
Remove-Item -Recurse -Force $PublishFolder 2> $null

Write-Host "--- Starting build ---"
dotnet publish $MainProject --output $PublishFolder --configuration Release

$MainFullVersion = GetVersionFromCsproj $MainProject
WriteUtf8NoBom "$PublishFolder/ReleaseVersion_$MainFullVersion.md" (GetVersionFile $MainProject)

Write-Host "--- Building Docker image: vcon_image ---"

docker image rm $ImageName
docker build -t $ImageName -f Dockerfile .

Write-Host "--- Saving Docker image: bin/publish/vcon_image.tar ---"
docker save --output "$PublishFolder\$ImageName.tar" $ImageName

Write-Host "--- Compiling license information ---"

$OpenSourceDir = "openSourceInformation"

Write-Host "--- ... for dotnet ---"
$DotnetDir = "$PublishFolder/$OpenSourceDir/dotnet"
New-Item -Path $DotnetDir -ItemType "directory" > $null
Copy-Item -Path "c:\Program Files\dotnet\LICENSE.txt" -Destination $DotnetDir
Copy-Item -Path "c:\Program Files\dotnet\ThirdPartyNotices.txt" -Destination $DotnetDir

Write-Host "--- ... for nuget ---"
$NugetDir = "$PublishFolder/$OpenSourceDir/nuget"
New-Item -Path $NugetDir -ItemType "directory" > $null

WriteNugetInfo "$NugetDir\$MainProject" $MainProject

foreach ($Project in GetReferencedProjects $MainProject) {
    $ProjectShort = $Project.split("\")[-1]
    WriteNugetInfo "$NugetDir\$ProjectShort" $Project
}

Write-Host "--- ... for docker ---"
$DockerDir = "$PublishFolder/$OpenSourceDir/docker"
New-Item -Path $DockerDir -ItemType "directory" > $null

$ImageLicenseInfo = & docker run --rm --entrypoint python3 $ImageName /LicenseInfo/GetLicenseInformation.py
WriteUtf8NoBom "$DockerDir/DockerImageLicenses.md" $ImageLicenseInfo 

$containerId = & docker run --rm -d --entrypoint /bin/bash $ImageName -c 'sleep infinity'
$filesLs = docker exec $containerId sh -c 'cd /usr/share/common-licenses && ls'
[string[]]$files = $filesLs.split(" ")

function CopyLicenseFile {
    param(
        $filename
    )
    docker cp "$containerId`:/usr/share/common-licenses/$filename" "$DockerDir\$filename.txt" 2> $null
}

for ($i = 0; $i -lt $files.Length; $i += 1) {
    CopyLicenseFile $files[$i]
}

docker cp "$containerId`:/usr/share/dotnet/LICENSE.txt" "$DockerDir/dotnet_LICENSE.txt" 2> $null
docker cp "$containerId`:/usr/share/dotnet/ThirdPartyNotices.txt" "$DockerDir/dotnet_ThirdPartyNotices.txt" 2> $null

docker stop $containerId > $null

Write-Host "--- Done! ---"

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

Write-Host "--- Building Docker image ---"

docker image rm $ImageName
docker build -t $ImageName -f Dockerfile .

Write-Host "--- Saving Docker image ---"
docker save --output "$PublishFolder\$ImageName.tar" $ImageName

Write-Host "--- Compiling license information ---"

$OpenSourceDir = "openSourceInformation"

Write-Host "--- ... for dotnet ---"
$DotnetLicenseDir = "$PublishFolder/$OpenSourceDir/dotnet"
New-Item -Path $DotnetLicenseDir -ItemType "directory" > $null
$DotnetInstallDir = (Get-Command dotnet).Path | Split-Path
Copy-Item -Path "$DotnetInstallDir\LICENSE.txt" -Destination $DotnetLicenseDir
Copy-Item -Path "$DotnetInstallDir\ThirdPartyNotices.txt" -Destination $DotnetLicenseDir

Write-Host "--- ... for nuget ---"
$NugetLicenseDir = "$PublishFolder/$OpenSourceDir/nuget"
New-Item -Path $NugetLicenseDir -ItemType "directory" > $null

WriteNugetInfo "$NugetLicenseDir\$MainProject" $MainProject

foreach ($Project in GetReferencedProjects $MainProject) {
    $ProjectShort = $Project.split("\")[-1]
    WriteNugetInfo "$NugetLicenseDir\$ProjectShort" $Project
}

Write-Host "--- ... for docker ---"
$DockerLicenseDir = "$PublishFolder/$OpenSourceDir/docker"
New-Item -Path $DockerLicenseDir -ItemType "directory" > $null

$ImageLicenseInfo = & docker run --rm --entrypoint python3 $ImageName /LicenseInfo/GetLicenseInformation.py
WriteUtf8NoBom "$DockerLicenseDir/DockerImageLicenses.md" $ImageLicenseInfo 

$containerId = & docker run --rm -d --entrypoint /bin/bash $ImageName -c 'sleep infinity'
$filesLs = docker exec $containerId sh -c 'cd /usr/share/common-licenses && ls'
[string[]]$files = $filesLs.split(" ")

function CopyLicenseFile {
    param(
        $filename
    )
    docker cp "$containerId`:/usr/share/common-licenses/$filename" "$DockerLicenseDir\$filename.txt" 2> $null
}

for ($i = 0; $i -lt $files.Length; $i += 1) {
    CopyLicenseFile $files[$i]
}

docker cp "$containerId`:/usr/share/dotnet/LICENSE.txt" "$DockerLicenseDir/dotnet_LICENSE.txt" 2> $null
docker cp "$containerId`:/usr/share/dotnet/ThirdPartyNotices.txt" "$DockerLicenseDir/dotnet_ThirdPartyNotices.txt" 2> $null

docker stop $containerId > $null

Write-Host "--- Done! ---"

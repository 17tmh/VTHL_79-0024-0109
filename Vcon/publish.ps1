. "../publishutils.ps1"

$PublishFolder = "$PSScriptRoot/bin/publish"
$MainProject = "Vcon.csproj"
$ImageName = "vcon_image"

Write-Host -ForegroundColor Green "Removing (old) folder $PublishFolder"
Remove-Item -Recurse -Force $PublishFolder 2> $null

Write-Host -ForegroundColor Green "Starting build"
dotnet publish $MainProject --output $PublishFolder --configuration Release

WriteVersionFile $PublishFolder $MainProject

Write-Host -ForegroundColor Green "Building Docker image"

docker image rm $ImageName
docker build -t $ImageName -f Dockerfile .

Write-Host -ForegroundColor Green "Saving Docker image"
docker save --output "$PublishFolder\$ImageName.tar" $ImageName

Write-Host -ForegroundColor Green "Compiling license information"

$OpenSourceDir = "openSourceInformation"

Write-Host -ForegroundColor Green "... for dotnet"
CopyDotnetLicense "$PublishFolder/$OpenSourceDir"

Write-Host -ForegroundColor Green "... for nuget"
CompileNugetInfo "$PublishFolder/$OpenSourceDir" $MainProject

Write-Host -ForegroundColor Green "... for docker"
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

Write-Host -ForegroundColor Green "Done!"

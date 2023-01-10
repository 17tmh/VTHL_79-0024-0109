. "../publishutils.ps1"

$PublishFolder = "$PSScriptRoot/bin/publish"

Write-Output "--- Removing folder $PublishFolder ---"
Remove-Item -Recurse -Force $PublishFolder 2> $null # Folder may not exist yet
Start-Sleep -Seconds 1

Write-Output "--- Starting build ---"
Start-Sleep -Seconds 1
dotnet publish --output bin/publish --configuration Release

$CommonFullVersion = GetVersionFromCsproj "..\Common\Common.csproj"
$VthlLibraryHs4FullVersion = GetVersionFromCsproj "..\VthlLibrary.Hs4\VthlLibrary.Hs4.csproj"
$VthlLibraryVconFullVersion = GetVersionFromCsproj "..\VthlLibrary.Vcon\VthlLibrary.Vcon.csproj"
$VconFullVersion = GetVersionFromCsproj "Vcon.csproj"

$VersionFile =
"## Main assembly (= version in file name)
- VconListenerFullVersion = ``$VconFullVersion``

## Library assemblies:
- CommonFullVersion = ``$CommonFullVersion``
- VthlLibraryHs4FullVersion = ``$VthlLibraryHs4FullVersion``
- VthlLibraryVconFullVersion = ``$VthlLibraryVconFullVersion``" 

WriteUtf8NoBom "$PublishFolder/ReleaseVersion_$VconFullVersion.md" $VersionFile

Write-Output "---  Building Docker image: vcon_image ---"
docker image rm vcon_image
docker build -t vcon_image -f Dockerfile .

Write-output "---  Extracting image license information  ---"
$ImageLicenseInfo = & docker run --rm --entrypoint python3 vcon_image /LicenseInfo/GetLicenseInformation.py
WriteUtf8NoBom "$PublishFolder/DockerImageLicenseInfo.md" $ImageLicenseInfo 

New-Item -Path "$PublishFolder/Licenses" -ItemType "directory"

function StoreLicenseFile{
	param (
		$FileName
	)
	$Content = & docker run --rm --entrypoint cat vcon_image "/usr/share/common-licenses/$FileName"
	WriteUtf8NoBom "$PublishFolder/Licenses/$FileName.txt" $Content
}

StoreLicenseFile "Apache-2.0"
StoreLicenseFile "Artistic"
StoreLicenseFile "BSD"
StoreLicenseFile "CC0-1.0"
StoreLicenseFile "GFDL"
StoreLicenseFile "GFDL-1.2"
StoreLicenseFile "GFDL-1.3"
StoreLicenseFile "GPL"
StoreLicenseFile "GPL-1"
StoreLicenseFile "GPL-2"
StoreLicenseFile "GPL-3"
StoreLicenseFile "LGPL"
StoreLicenseFile "LGPL-2"
StoreLicenseFile "LGPL-2.1"
StoreLicenseFile "LGPL-3"
StoreLicenseFile "MPL-1.1"
StoreLicenseFile "MPL-2.0"

Write-Output "---  Saving Docker image: bin/publish/vcon_image.tar ---"
docker save --output bin/publish/vcon_image.tar vcon_image

Write-Output "---  Done! ---"
Start-Sleep -Seconds 1

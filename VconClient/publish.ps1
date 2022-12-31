. "../publishutils.ps1"

$PublishFolder = "$PSScriptRoot/bin/publish"

Remove-Item -Recurse -Force $PublishFolder 2> $null # Folder may not exist yet
Write-Output "--- Removed folder $PublishFolder ---"
Start-Sleep -Seconds 1

Write-Output "--- Start build ---"
Start-Sleep -Seconds 1
dotnet publish --output bin/publish --configuration Release --runtime win-x86 --self-contained true -p:PublishSingleFile=true

$CommonFullVersion = GetVersionFromCsproj "..\Common\Common.csproj"
$VthlLibraryHs4FullVersion = GetVersionFromCsproj "..\VthlLibrary.Hs4\VthlLibrary.Hs4.csproj"
$VthlLibraryVconFullVersion = GetVersionFromCsproj "..\VthlLibrary.Vcon\VthlLibrary.Vcon.csproj"
$VconClientFullVersion = GetVersionFromCsproj "VconClient.csproj"

$VersionFile =
"## Main assembly (= version in file name)
- VconClientFullVersion = ``$VconClientFullVersion``

## Library assemblies:
- CommonFullVersion = ``$CommonFullVersion``
- VthlLibraryHs4FullVersion = ``$VthlLibraryHs4FullVersion``
- VthlLibraryVconFullVersion = ``$VthlLibraryVconFullVersion``" 

WriteUtf8NoBom "$PublishFolder/ReleaseVersion_$VconClientFullVersion.md" $VersionFile

Write-Output "---  Done! Closing ... ---"
Start-Sleep -Seconds 1

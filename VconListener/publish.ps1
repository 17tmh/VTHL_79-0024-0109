. "../publishutils.ps1" # Use Dot sourcing operator here!

$PublishFolder = "bin/publish"

Remove-Item -Recurse -Force $PublishFolder 2> $null # Folder may not exist yet
Write-Output "--- Removed folder $PublishFolder ---"
Start-Sleep -Seconds 1

Write-Output "--- Start build ---"
Start-Sleep -Seconds 1
dotnet publish --output bin/publish --configuration Release --runtime win-x86 --self-contained true -p:PublishSingleFile=true

$CommonFullVersion = GetVersionFromCsproj "..\Common\Common.csproj"
$VthlLibraryVconFullVersion = GetVersionFromCsproj "..\VthlLibrary.Vcon\VthlLibrary.Vcon.csproj"
$VconListenerFullVersion = GetVersionFromCsproj "VconListener.csproj"

$VersionFile =
"## Main assembly (= version in file name)
- VconListenerFullVersion = ``$VconListenerFullVersion``

## Library assemblies:
- CommonFullVersion = ``$CommonFullVersion``
- VthlLibraryVconFullVersion = ``$VthlLibraryVconFullVersion``" 

WriteUtf8NoBom "$PublishFolder/ReleaseVersion_$VconListenerFullVersion.md" $VersionFile

Write-Output "---  Done! Closing ... ---"
Start-Sleep -Seconds 1

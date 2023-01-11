. "../publishutils.ps1"

$PublishFolder = "$PSScriptRoot/bin/publish"
$MainProject = "VconListener.csproj"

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

Write-Output "---  Done! Closing ... ---"
Start-Sleep -Seconds 1

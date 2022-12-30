$PublishFolder = "bin/publish"

Remove-Item -Recurse -Force $PublishFolder 2> $null # Folder may not exist yet
Write-Output "--- Removed folder $PublishFolder ---"
Start-Sleep -Seconds 1

Write-Output "--- Start build ---"
Start-Sleep -Seconds 1
dotnet publish --output bin/publish --configuration Release --runtime win-x86 --self-contained true -p:PublishSingleFile=true

function GetVersionFromCsproj {

    param (
        $Path
    )

    [xml]$CsprojContent = Get-Content -Path $Path
    $VersionPrefix = $CsprojContent.Project.PropertyGroup.VersionPrefix
    $VersionSuffix = $CsprojContent.Project.PropertyGroup.VersionSuffix

    if ([string]::IsNullOrEmpty($versionSuffix)) {
        $FullVersion = $VersionPrefix
    }
    else {
        $FullVersion = $VersionPrefix + "-" + $VersionSuffix
    }

    $FullVersion
}

$CommonFullVersion = GetVersionFromCsproj "..\Common\Common.csproj"
$VthlLibraryHs4FullVersion = GetVersionFromCsproj "..\VthlLibrary.Hs4\VthlLibrary.Hs4.csproj"
$VthlLibraryVconFullVersion = GetVersionFromCsproj "..\VthlLibrary.Vcon\VthlLibrary.Vcon.csproj"
$VconClientFullVersion = GetVersionFromCsproj "VconClient.csproj"

$VersionFile = "Main assembly (= version in file name):" + [System.Environment]::NewLine
$VersionFile += "VconClientFullVersion = $VconClientFullVersion" + [System.Environment]::NewLine
$VersionFile += [System.Environment]::NewLine
$VersionFile += "Library assemblies:" + [System.Environment]::NewLine
$VersionFile += "CommonFullVersion = $CommonFullVersion" + [System.Environment]::NewLine
$VersionFile += "VthlLibraryHs4FullVersion = $VthlLibraryHs4FullVersion" + [System.Environment]::NewLine
$VersionFile += "VthlLibraryVconFullVersion = $VthlLibraryVconFullVersion" 

Write-Output $VersionFile > "$PublishFolder/ReleaseVersion_$VconClientFullVersion.txt"

Write-Output "---  Done! Closing ... ---"
Start-Sleep -Seconds 1

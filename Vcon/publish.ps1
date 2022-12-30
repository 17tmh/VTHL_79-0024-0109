$PublishFolder = "bin/publish"

Write-Output "--- Removing folder $PublishFolder ---"
Remove-Item -Recurse -Force $PublishFolder 2> $null # Folder may not exist yet
Start-Sleep -Seconds 1

Write-Output "--- Starting build ---"
Start-Sleep -Seconds 1
dotnet publish --output bin/publish --configuration Release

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
$VconFullVersion = GetVersionFromCsproj "Vcon.csproj"

$VersionFile = "Main assembly (= version in file name):" + [System.Environment]::NewLine
$VersionFile += "VconFullVersion = $VconFullVersion" + [System.Environment]::NewLine
$VersionFile += [System.Environment]::NewLine
$VersionFile += "Library assemblies:" + [System.Environment]::NewLine
$VersionFile += "CommonFullVersion = $CommonFullVersion" + [System.Environment]::NewLine
$VersionFile += "VthlLibraryHs4FullVersion = $VthlLibraryHs4FullVersion" + [System.Environment]::NewLine
$VersionFile += "VthlLibraryVconFullVersion = $VthlLibraryVconFullVersion" 

Write-Output $VersionFile > "$PublishFolder/ReleaseVersion_$VconFullVersion.txt"

Write-Output "---  Building Docker image: vcon_image ---"
docker image rm vcon_image
docker build -t vcon_image -f Dockerfile .

Write-Output "---  Saving Docker image: bin/publish/vcon_image.tar ---"
docker save --output bin/publish/vcon_image.tar vcon_image

Write-Output "---  Done! ---"
Start-Sleep -Seconds 1

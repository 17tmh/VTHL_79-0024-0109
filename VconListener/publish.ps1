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

function WriteUtf8NoBom{
    param (
        $Path,
        $Content
    )

    $Utf8NoBomEncoding = New-Object System.Text.UTF8Encoding $False
    [System.IO.File]::WriteAllLines($Path, $Content, $Utf8NoBomEncoding)
}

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

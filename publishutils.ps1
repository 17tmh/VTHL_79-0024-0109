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

function GetReferencedProjects {
    param(
        $MainProjectFile
    )

    [xml]$CsprojContent = Get-Content -Path $MainProjectFile
    $list = New-Object Collections.Generic.List[string]
    foreach ($ItemGroup in $CsprojContent.Project.ItemGroup) {
        foreach ($ProjectReference in $ItemGroup.ProjectReference) {
            $list.Add($ProjectReference.Include)
        }
    }
    $list
}
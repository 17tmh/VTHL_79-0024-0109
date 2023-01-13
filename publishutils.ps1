function GetVersionFromCsproj {

    param (
        $Path
    )

    [xml]$CsprojContent = Get-Content -Path $Path
    $VersionPrefix = $CsprojContent.Project.PropertyGroup.VersionPrefix
    $VersionSuffix = $CsprojContent.Project.PropertyGroup.VersionSuffix

    if ([string]::IsNullOrEmpty($VersionSuffix) -and [string]::IsNullOrEmpty($VersionPrefix)) {
        return "not_specified"
    }
    if ([string]::IsNullOrEmpty($VersionSuffix)) {
        return $VersionPrefix
    }
    if ([string]::IsNullOrEmpty($VersionPrefix)) {
        return $VersionSuffix
    }
    return $VersionPrefix + "-" + $VersionSuffix
}

function WriteUtf8NoBom {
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
    return $list
}

function WriteNugetInfo {
    param(
        $OutDir,
        $Project
    )
    # Using https://www.nuget.org/packages/dotnet-project-licenses/2.5.0
    dotnet-project-licenses.exe -o -t -md -e -c -l Warning -f $OutDir -i $Project
}

function GetVersionFile {
    param(
        $MainProject
    )

    $MainFullVersion = GetVersionFromCsproj $MainProject
    
    $VersionFile = "## Version of main project (= the one in the file name)" + [System.Environment]::NewLine
    $VersionFile += "- $MainProject : ``$MainFullVersion``" + [System.Environment]::NewLine
    $VersionFile += [System.Environment]::NewLine
    $VersionFile += "## Versions of referenced projects" + [System.Environment]::NewLine

    foreach ($Project in GetReferencedProjects $MainProject) {
        $Version = GetVersionFromCsproj $Project
        $ProjectShort = $Project.split("\")[-1]
        $VersionFile = $VersionFile + "- $ProjectShort : ``$Version``" + [System.Environment]::NewLine
    }
    return $VersionFile
}

function CopyDotnetLicense {
    param(
        $targetDir
    )
    $fullTargetDir = "$targetDir/dotnet"
    New-Item -Path $fullTargetDir -ItemType "directory" > $null
    $DotnetInstallDir = (Get-Command dotnet).Path | Split-Path
    Copy-Item -Path "$DotnetInstallDir\LICENSE.txt" -Destination $fullTargetDir
    Copy-Item -Path "$DotnetInstallDir\ThirdPartyNotices.txt" -Destination $fullTargetDir
}
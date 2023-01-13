. "../publishutils.ps1"

$PublishFolder = "$PSScriptRoot/bin/publish"
$MainProject = "VconClient.csproj"

Write-Host "--- Removing (old) folder $PublishFolder ---"
Remove-Item -Recurse -Force $PublishFolder 2> $null

Write-Output "--- Start build ---"
dotnet publish $MainProject --output $PublishFolder --configuration Release --runtime win-x86 --self-contained true -p:PublishSingleFile=true

$MainFullVersion = GetVersionFromCsproj $MainProject
WriteUtf8NoBom "$PublishFolder/ReleaseVersion_$MainFullVersion.md" (GetVersionFile $MainProject)

Write-Host "--- Compiling license information ---"

$OpenSourceDir = "openSourceInformation"

Write-Host "--- ... for dotnet ---"
$DotnetLicenseDir = "$PublishFolder/$OpenSourceDir/dotnet"
New-Item -Path $DotnetLicenseDir -ItemType "directory" > $null
$DotnetInstallDir = (Get-Command dotnet).Path | Split-Path
Copy-Item -Path "$DotnetInstallDir\LICENSE.txt" -Destination $DotnetLicenseDir
Copy-Item -Path "$DotnetInstallDir\ThirdPartyNotices.txt" -Destination $DotnetLicenseDir

Write-Host "--- ... for nuget ---"
$NugetLicenseDir = "$PublishFolder/$OpenSourceDir/nuget"
New-Item -Path $NugetLicenseDir -ItemType "directory" > $null

WriteNugetInfo "$NugetLicenseDir\$MainProject" $MainProject

foreach ($Project in GetReferencedProjects $MainProject) {
    $ProjectShort = $Project.split("\")[-1]
    WriteNugetInfo "$NugetLicenseDir\$ProjectShort" $Project
}

Write-Output "---  Done! Closing ... ---"

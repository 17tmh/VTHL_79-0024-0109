. "../publishutils.ps1"

$PublishFolder = "$PSScriptRoot/bin/publish"

Write-Host "--- Removing (old) folder $PublishFolder ---"
Remove-Item -Recurse -Force $PublishFolder 2> $null

Write-Output "--- Start build ---"
dotnet publish --output bin/publish --configuration Release --runtime win-x86 --self-contained true -p:PublishSingleFile=true

$MainProject = "VconListener.csproj"
$MainFullVersion = GetVersionFromCsproj $MainProject
WriteUtf8NoBom "$PublishFolder/ReleaseVersion_$MainFullVersion.md" (CompileVersionFile $MainProject)

Write-Host "--- Compiling license information ---"

Write-Host "--- ... for dotnet ---"
$DotnetDir = "$PublishFolder/openSourceInformation/dotnet"
New-Item -Path $DotnetDir -ItemType "directory" > $null
Copy-Item -Path "c:\Program Files\dotnet\LICENSE.txt" -Destination $DotnetDir
Copy-Item -Path "c:\Program Files\dotnet\ThirdPartyNotices.txt" -Destination $DotnetDir

Write-Host "--- ... for nuget ---"
$NugetDir = "$PublishFolder/openSourceInformation/nuget"
New-Item -Path $NugetDir -ItemType "directory" > $null

GetNugetInfo "$NugetDir\$MainProject" $MainProject

foreach ($Project in GetReferencedProjects $MainProject) {
    $ProjectShort = $Project.split("\")[-1]
    GetNugetInfo "$NugetDir\$ProjectShort" $Project
}

Write-Output "---  Done! Closing ... ---"
Start-Sleep -Seconds 1

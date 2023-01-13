. "../publishutils.ps1"

$PublishFolder = "$PSScriptRoot/bin/publish"
$MainProject = "VconClient.csproj"

Write-Host "--- Removing (old) folder $PublishFolder ---"
Remove-Item -Recurse -Force $PublishFolder 2> $null

Write-Output "--- Start build ---"
dotnet publish $MainProject --output $PublishFolder --configuration Release --runtime win-x86 --self-contained true -p:PublishSingleFile=true

WriteVersionFile $PublishFolder $MainProject

Write-Host "--- Compiling license information ---"
$OpenSourceDir = "openSourceInformation"
Write-Host "--- ... for dotnet ---"
CopyDotnetLicense "$PublishFolder/$OpenSourceDir"
Write-Host "--- ... for nuget ---"
CompileNugetInfo "$PublishFolder/$OpenSourceDir" $MainProject

Write-Output "---  Done! Closing ... ---"

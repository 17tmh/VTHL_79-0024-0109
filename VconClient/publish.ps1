. "../publishutils.ps1"

$PublishFolder = "$PSScriptRoot/bin/publish"
$MainProject = "VconClient.csproj"

Write-Host -ForegroundColor Green "Removing (old) folder $PublishFolder"
Remove-Item -Recurse -Force $PublishFolder 2> $null

Write-Host -ForegroundColor Green "Start build"
dotnet publish $MainProject --output $PublishFolder --configuration Release --runtime win-x86 --self-contained true -p:PublishSingleFile=true

WriteVersionFile $PublishFolder $MainProject

Write-Host -ForegroundColor Green "Compiling license information"
$OpenSourceDir = "openSourceInformation"
Write-Host -ForegroundColor Green "... for dotnet"
CopyDotnetLicense "$PublishFolder/$OpenSourceDir"
Write-Host -ForegroundColor Green "... for nuget"
CompileNugetInfo "$PublishFolder/$OpenSourceDir" $MainProject

Write-Host -ForegroundColor Green "Done!"

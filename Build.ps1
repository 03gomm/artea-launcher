param([string]$Output = "$PSScriptRoot/releases")
$ErrorActionPreference='Stop'
$project=Join-Path $PSScriptRoot 'Artea.csproj'
$version=([xml](Get-Content $project -Raw)).Project.PropertyGroup.Version
$tools=Join-Path $PSScriptRoot '.tools'
$publish=Join-Path $PSScriptRoot 'publish'
if(Test-Path $publish){throw 'Use a clean checkout with no publish directory.'}
dotnet restore $project --locked-mode
if($LASTEXITCODE){throw 'Restore failed'}
dotnet publish $project -c Release --no-restore -o $publish
if($LASTEXITCODE){throw 'Build failed'}
if(!(Test-Path "$tools/vpk.exe")){
    dotnet tool install vpk --version 1.2.0 --tool-path $tools --allow-roll-forward
    if($LASTEXITCODE){throw 'Tool install failed'}
}
& "$tools/vpk.exe" pack --packId ArteaDesktop --packVersion $version --packDir $publish --outputDir $Output --mainExe Artea.exe --packTitle "알테어" --packAuthors "김든든" --channel win --framework net10-x64-desktop --noPortable --shortcuts StartMenu
if($LASTEXITCODE){throw 'Packaging failed'}


param([switch]$Test)
$ErrorActionPreference='Stop'
Set-Location (Split-Path -Parent $PSScriptRoot)
$compiler=Get-ChildItem -Path "$env:ProgramFiles\dotnet\sdk\*\Roslyn\bincore\csc.dll" | Sort-Object FullName -Descending | Select-Object -First 1
if (!$compiler) {throw "A .NET SDK is required to rebuild the desktop player."}
$framework="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$refs=@("mscorlib","System","System.Core","System.Drawing","System.Windows.Forms","System.IO.Compression") | ForEach-Object {"/r:$framework\$_.dll"}
$core=Get-ChildItem Assets/CleanRush/Core/*.cs | ForEach-Object {$_.FullName}
$player=Get-ChildItem Player/*.cs | ForEach-Object {$_.FullName}
$assets=Get-ChildItem Assets/CleanRush/Resources/*.bytes | ForEach-Object {"/resource:$($_.FullName),$($_.Name)"}
New-Item -ItemType Directory -Force Builds | Out-Null
$opts=@('/nologo','/nostdlib','/noconfig','/langversion:9','/unsafe','/optimize+','/platform:x64')
if(Test-Path 'Art/Pip.ico'){$opts+='/win32icon:Art/Pip.ico'}
dotnet $compiler.FullName @opts @refs /target:winexe /out:Builds/CleanRush.exe @assets @core @player
if($LASTEXITCODE -ne 0){throw "Build failed"}
if($Test){
    dotnet $compiler.FullName @opts @refs /target:exe /out:Builds/Tests.exe @core Tests/Check.cs
    if($LASTEXITCODE -ne 0){throw "Test build failed"}
    & '.\Builds\Tests.exe'
    if($LASTEXITCODE -ne 0){throw "Simulation test failed"}
}


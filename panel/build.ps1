$ErrorActionPreference='Stop'
$net='C:\Windows\Microsoft.NET\Framework64\v4.0.30319'
$exe=Join-Path $PSScriptRoot '..\NightShift.exe'
& "$net\csc.exe" /nologo /target:winexe /platform:x64 /optimize "/win32icon:$PSScriptRoot\NightShift.ico" "/resource:$PSScriptRoot\icon.png,NightShift.png" /codepage:65001 "/out:$exe" "/r:$net\WPF\PresentationCore.dll" "/r:$net\WPF\PresentationFramework.dll" "/r:$net\WPF\WindowsBase.dll" /r:System.Xaml.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll "$PSScriptRoot\Panel.cs" "$PSScriptRoot\Link.cs"
if($LASTEXITCODE -ne 0){throw 'Build failed'}

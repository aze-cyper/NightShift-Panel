# Download the exact upstream package expected by Link.cs.
$ErrorActionPreference = 'Stop'
$sha = '8bb647d1ef6093e364cac64c68a36d8827005cea09fc82f263f59a5d5bfd3aad'
$url = 'https://github.com/UE4SS-RE/RE-UE4SS/releases/download/experimental-latest/UE4SS_v4.0.0-44-gdb6627fc.zip'
$path = Join-Path $PSScriptRoot 'ue4ss.zip'
if (Test-Path -LiteralPath $path) {
    if ((Get-FileHash -LiteralPath $path).Hash -ne $sha) {
        throw 'Existing ue4ss.zip has a different digest. Nothing was overwritten.'
    }
    Write-Output 'Verified local UE4SS package.'
    return
}
$temp = Join-Path $PSScriptRoot ([guid]::NewGuid().ToString() + '.part')
try {
    Invoke-WebRequest -Uri $url -OutFile $temp -TimeoutSec 180
    if ((Get-FileHash -LiteralPath $temp).Hash -ne $sha) {
        throw 'UE4SS download does not match the pinned SHA-256.'
    }
    Move-Item -LiteralPath $temp -Destination $path
    Write-Output 'Downloaded and verified UE4SS.'
} finally {
    if (Test-Path -LiteralPath $temp) { Remove-Item -LiteralPath $temp }
}

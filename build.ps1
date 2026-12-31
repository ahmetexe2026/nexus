# NEXUS derleme betiği
#   .\build.ps1            -> build\NEXUS.exe (Release)
#   .\build.ps1 -Kurulum   -> ayrıca installer\Output\NEXUS_Kurulum.exe
#   .\build.ps1 -Dusuk     -> derlemeyi düşük öncelikte çalıştır (oyun oynarken)
param([switch]$Kurulum, [switch]$Dusuk)
$ErrorActionPreference = 'Stop'
$kok = $PSScriptRoot

function Invoke-Low([string]$exe, [string[]]$argv) {
    $p = Start-Process $exe -ArgumentList $argv -NoNewWindow -PassThru
    $null = $p.Handle  # PS 5.1: tutamak alınmazsa ExitCode boş döner
    if ($Dusuk) { try { $p.PriorityClass = 'Idle' } catch {} }
    $p.WaitForExit()
    if ($p.ExitCode -ne 0) { throw "$exe başarısız (çıkış kodu $($p.ExitCode))" }
}

Write-Host '== NEXUS.exe derleniyor ==' -ForegroundColor Cyan
Invoke-Low 'dotnet' @('build', "`"$kok\NEXUS.csproj`"", '-c', 'Release', '-o', "`"$kok\build`"", '-nologo', '-v:minimal', '-m:1', '-clp:ErrorsOnly')
Write-Host "Tamam: $kok\build\NEXUS.exe"

if ($Kurulum) {
    $iscc = @("$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe",
              "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
              "$env:ProgramFiles\Inno Setup 6\ISCC.exe") | Where-Object { Test-Path $_ } | Select-Object -First 1
    if (-not $iscc) { throw 'Inno Setup 6 bulunamadı (winget install JRSoftware.InnoSetup)' }
    Write-Host '== Kurulum derleniyor ==' -ForegroundColor Cyan
    Invoke-Low $iscc @('/Q', "`"$kok\installer\NEXUS.iss`"")
    Write-Host "Tamam: $kok\installer\Output\NEXUS_Kurulum.exe"
}

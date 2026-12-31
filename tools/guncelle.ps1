# Kurulu NEXUS'u en son derlenen kurulum dosyasıyla günceller (yönetici olarak çalışır).
# Kurulum önceki seçenekleri (bileşenler, görevler) hatırlar; ayarlar korunur.
# Eski adla (GHOST.exe, %APPDATA%\GHOST, GHOST_Baslangic) duran her şeyi de NEXUS adına taşır.
$ErrorActionPreference = 'Stop'
$kok = Split-Path $PSScriptRoot
$kurulum = Join-Path $kok 'installer\Output\NEXUS_Kurulum.exe'
try {
    if (-not (Test-Path $kurulum)) { throw "Kurulum dosyası bulunamadı: $kurulum (önce .\build.ps1 -Kurulum)" }
    Write-Host 'NEXUS güncelleniyor...'
    $log = Join-Path $env:TEMP 'NEXUS_guncelle.log'
    $p = Start-Process $kurulum -ArgumentList '/SILENT', '/NORESTART', '/SUPPRESSMSGBOXES', "/LOG=`"$log`"" -PassThru -Wait
    if ($p.ExitCode -ne 0) { throw "Kurulum hata kodu $($p.ExitCode) döndü (kayıt: $log)" }
    schtasks.exe /run /tn NEXUS_Baslangic | Out-Null
    if ($LASTEXITCODE -ne 0) { Start-Process 'C:\Program Files\NEXUS\NEXUS.exe' }
    Write-Host 'NEXUS güncellendi ve yeniden başlatıldı.' -ForegroundColor Green
} catch {
    Write-Host "HATA: $_" -ForegroundColor Red
}
Start-Sleep -Seconds 4

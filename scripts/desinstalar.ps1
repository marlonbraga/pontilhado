<#
.SYNOPSIS
    Remove o Sticky Notions do usuário atual.
.PARAMETER ApagarNotas
    Apaga também todas as notas, sem volta. Sem este parâmetro elas são mantidas.
#>
[CmdletBinding()]
param(
    [switch] $ApagarNotas
)

$ErrorActionPreference = 'Stop'

# O Windows pode segurar o arquivo por alguns instantes depois que o programa fecha.
function Invoke-ComNovasTentativas([scriptblock] $Acao) {
    for ($tentativa = 1; ; $tentativa++) {
        try {
            & $Acao
            return
        }
        catch {
            if ($tentativa -ge 20) { throw }
            Start-Sleep -Milliseconds 500
        }
    }
}

$destino = Join-Path $env:LOCALAPPDATA 'Programs\StickyNotions'
$programa = Join-Path $destino 'StickyNotions.exe'
$notas = Join-Path $env:APPDATA 'StickyNotions'

$emExecucao = Get-Process -Name 'StickyNotions' -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $programa }
if ($emExecucao) {
    Start-Sleep -Seconds 1 # tempo para o salvamento automático terminar
    $emExecucao | Stop-Process
    $emExecucao | Wait-Process -Timeout 10
}

Remove-ItemProperty -Path 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run' -Name 'StickyNotions' -ErrorAction SilentlyContinue

$atalho = Join-Path ([Environment]::GetFolderPath('Programs')) 'Sticky Notions.lnk'
foreach ($caminho in @($atalho, $destino)) {
    if (Test-Path -LiteralPath $caminho) {
        Invoke-ComNovasTentativas { Remove-Item -LiteralPath $caminho -Recurse -Force }
    }
}

if ($ApagarNotas) {
    if (Test-Path -LiteralPath $notas) {
        Remove-Item -LiteralPath $notas -Recurse -Force
    }
    Write-Host 'Sticky Notions e notas removidos.' -ForegroundColor Green
}
else {
    Write-Host "Sticky Notions removido. Suas notas continuam em $notas" -ForegroundColor Green
}

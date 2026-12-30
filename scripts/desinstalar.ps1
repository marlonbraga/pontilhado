<#
.SYNOPSIS
    Remove o Sticky Notions do usuário atual.
.DESCRIPTION
    Remove também o Pontilhado, o nome antigo deste programa, se ele ainda estiver instalado.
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

function Remove-Programa([string] $Nome, [string] $Atalho) {
    $destino = Join-Path $env:LOCALAPPDATA "Programs\$Nome"
    $programa = Join-Path $destino "$Nome.exe"

    $emExecucao = Get-Process -Name $Nome -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $programa }
    if ($emExecucao) {
        Start-Sleep -Seconds 1 # tempo para o salvamento automático terminar
        $emExecucao | Stop-Process
        $emExecucao | Wait-Process -Timeout 10
    }

    Remove-ItemProperty -Path 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run' -Name $Nome -ErrorAction SilentlyContinue

    foreach ($caminho in @((Join-Path ([Environment]::GetFolderPath('Programs')) $Atalho), $destino)) {
        if (Test-Path -LiteralPath $caminho) {
            Invoke-ComNovasTentativas { Remove-Item -LiteralPath $caminho -Recurse -Force }
        }
    }
}

Remove-Programa 'StickyNotions' 'Sticky Notions.lnk'
Remove-Programa 'Pontilhado' 'Pontilhado.lnk'

# As pastas do Pontilhado só existem se o Sticky Notions ainda não trouxe as notas ou não pôde apagá-las.
$notas = @(Get-Item -Path "$env:APPDATA\StickyNotions", "$env:APPDATA\Pontilhado", "$env:APPDATA\Pontilhado.migrado-*" -ErrorAction SilentlyContinue)
if ($ApagarNotas) {
    $notas | ForEach-Object { Remove-Item -LiteralPath $_.FullName -Recurse -Force }
    Write-Host 'Sticky Notions e notas removidos.' -ForegroundColor Green
}
elseif ($notas) {
    Write-Host "Sticky Notions removido. Suas notas continuam em $($notas.FullName -join ' e ')" -ForegroundColor Green
}
else {
    Write-Host 'Sticky Notions removido.' -ForegroundColor Green
}

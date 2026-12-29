<#
.SYNOPSIS
    Instala o Pontilhado para o usuário atual, sem precisar de administrador.
.DESCRIPTION
    Copia Pontilhado.exe para %LOCALAPPDATA%\Programs\Pontilhado e cria um atalho no menu Iniciar.
    Rodar de novo atualiza a versão instalada. As notas não são alteradas.
.PARAMETER Executavel
    Caminho do Pontilhado.exe. Por padrão, procura ao lado deste script e em artifacts\publish.
.PARAMETER NaoAbrir
    Não abre o aplicativo ao terminar.
#>
[CmdletBinding()]
param(
    [string] $Executavel,
    [switch] $NaoAbrir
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

if (-not $Executavel) {
    $candidatos = @(
        (Join-Path $PSScriptRoot 'Pontilhado.exe'),
        (Join-Path $PSScriptRoot '..\artifacts\publish\Pontilhado.exe')
    )
    $Executavel = $candidatos | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
}

if (-not $Executavel -or -not (Test-Path -LiteralPath $Executavel)) {
    throw 'Pontilhado.exe não foi encontrado. Baixe a versão publicada ou rode scripts\publicar.ps1 antes.'
}

$destino = Join-Path $env:LOCALAPPDATA 'Programs\Pontilhado'
$programa = Join-Path $destino 'Pontilhado.exe'

$emExecucao = Get-Process -Name 'Pontilhado' -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $programa }
if ($emExecucao) {
    Write-Host 'Fechando a versão em execução...'
    Start-Sleep -Seconds 1 # tempo para o salvamento automático terminar
    $emExecucao | Stop-Process
    $emExecucao | Wait-Process -Timeout 10
}

New-Item -ItemType Directory -Path $destino -Force | Out-Null
Invoke-ComNovasTentativas { Copy-Item -LiteralPath $Executavel -Destination $programa -Force }
Unblock-File -LiteralPath $programa

$atalho = (New-Object -ComObject WScript.Shell).CreateShortcut(
    (Join-Path ([Environment]::GetFolderPath('Programs')) 'Pontilhado.lnk'))
$atalho.TargetPath = $programa
$atalho.WorkingDirectory = $destino
$atalho.Description = 'Post-its virtuais com os atalhos do Notion'
$atalho.Save()

Write-Host "Pontilhado instalado em $destino" -ForegroundColor Green
if (-not $NaoAbrir) {
    Start-Process -FilePath $programa
}

<#
.SYNOPSIS
    Instala o Sticky Notions para o usuário atual, sem precisar de administrador.
.DESCRIPTION
    Copia StickyNotions.exe para %LOCALAPPDATA%\Programs\StickyNotions e cria um atalho no menu Iniciar.
    Rodar de novo atualiza a versão instalada. As notas não são alteradas.
.PARAMETER Executavel
    Caminho do StickyNotions.exe. Por padrão, procura ao lado deste script e em artifacts\publish;
    se não encontrar, baixa a versão mais recente do GitHub.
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
        (Join-Path $PSScriptRoot 'StickyNotions.exe'),
        (Join-Path $PSScriptRoot '..\artifacts\publish\StickyNotions.exe')
    )
    $Executavel = $candidatos | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
}

$baixado = $null
if (-not $Executavel) {
    $origem = 'https://github.com/marlonbraga/sticky-notions/releases/latest/download'
    $baixado = Join-Path ([IO.Path]::GetTempPath()) "StickyNotions-$([Guid]::NewGuid()).exe"
    $ProgressPreference = 'SilentlyContinue' # a barra de progresso deixa o download muito lento no PowerShell 5.1

    Write-Host 'Baixando a versão mais recente (cerca de 70 MB)...'
    Invoke-WebRequest -Uri "$origem/StickyNotions.exe" -OutFile $baixado -UseBasicParsing
    $hashes = "$baixado.txt"
    Invoke-WebRequest -Uri "$origem/SHA256SUMS.txt" -OutFile $hashes -UseBasicParsing
    $linha = Get-Content -LiteralPath $hashes | Where-Object { $_ -match '\sStickyNotions\.exe$' }
    Remove-Item -LiteralPath $hashes
    if (-not $linha -or ($linha -split '\s+')[0] -ne (Get-FileHash -LiteralPath $baixado -Algorithm SHA256).Hash) {
        Remove-Item -LiteralPath $baixado
        throw 'O arquivo baixado está incompleto ou foi alterado. Tente de novo.'
    }

    $Executavel = $baixado
}
elseif (-not (Test-Path -LiteralPath $Executavel)) {
    throw "Arquivo não encontrado: $Executavel"
}

$destino = Join-Path $env:LOCALAPPDATA 'Programs\StickyNotions'
$programa = Join-Path $destino 'StickyNotions.exe'

$emExecucao = Get-Process -Name 'StickyNotions' -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $programa }
if ($emExecucao) {
    Write-Host 'Fechando a versão em execução...'
    Start-Sleep -Seconds 1 # tempo para o salvamento automático terminar
    $emExecucao | Stop-Process
    $emExecucao | Wait-Process -Timeout 10
}

New-Item -ItemType Directory -Path $destino -Force | Out-Null
Invoke-ComNovasTentativas { Copy-Item -LiteralPath $Executavel -Destination $programa -Force }
Unblock-File -LiteralPath $programa
if ($baixado) {
    Remove-Item -LiteralPath $baixado
}

$atalho = (New-Object -ComObject WScript.Shell).CreateShortcut(
    (Join-Path ([Environment]::GetFolderPath('Programs')) 'Sticky Notions.lnk'))
$atalho.TargetPath = $programa
$atalho.WorkingDirectory = $destino
$atalho.Description = 'Post-its virtuais com os atalhos do Notion'
$atalho.Save()

Write-Host "Sticky Notions instalado em $destino" -ForegroundColor Green
if (-not $NaoAbrir) {
    Start-Process -FilePath $programa
}

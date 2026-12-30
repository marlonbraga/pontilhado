<#
.SYNOPSIS
    Instala o Sticky Notions para o usuário atual, sem precisar de administrador.
.DESCRIPTION
    Copia StickyNotions.exe para %LOCALAPPDATA%\Programs\StickyNotions e cria um atalho no menu Iniciar.
    Rodar de novo atualiza a versão instalada. As notas não são alteradas.
    Se o Pontilhado, o nome antigo deste programa, estiver instalado, ele é substituído. As notas dele são
    trazidas pelo próprio aplicativo, na primeira abertura.

    Códigos de saída: 0, instalado; 1, falha; 3, a nova versão ainda não foi publicada e nada foi alterado.
.PARAMETER Executavel
    Caminho do StickyNotions.exe. Por padrão, procura ao lado deste script e em artifacts\publish;
    se não encontrar, baixa a versão mais recente do GitHub.
.PARAMETER Origem
    Endereço de onde baixar o programa e o SHA256SUMS.txt.
.PARAMETER NaoAbrir
    Não abre o aplicativo ao terminar.
#>
[CmdletBinding()]
param(
    [string] $Executavel,
    [string] $Origem = 'https://github.com/marlonbraga/sticky-notions/releases/latest/download',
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

function Stop-Programa([string] $Caminho) {
    $emExecucao = Get-Process -Name ([IO.Path]::GetFileNameWithoutExtension($Caminho)) -ErrorAction SilentlyContinue |
        Where-Object { $_.Path -eq $Caminho }
    if ($emExecucao) {
        Write-Host 'Fechando a versão em execução...'
        Start-Sleep -Seconds 1 # tempo para o salvamento automático terminar
        $emExecucao | Stop-Process
        $emExecucao | Wait-Process -Timeout 10
    }
}

# Passa a inicialização com o Windows para o novo nome, sem reativar o que foi desativado no Gerenciador de Tarefas.
function Move-Inicializacao([string] $Programa) {
    $iniciar = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'
    $aprovados = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run'
    if (-not (Get-ItemProperty -Path $iniciar -Name 'Pontilhado' -ErrorAction SilentlyContinue)) { return }

    if (-not (Get-ItemProperty -Path $iniciar -Name 'StickyNotions' -ErrorAction SilentlyContinue)) {
        $estado = Get-ItemProperty -Path $aprovados -Name 'Pontilhado' -ErrorAction SilentlyContinue
        if ($estado) {
            New-ItemProperty -Path $aprovados -Name 'StickyNotions' -PropertyType Binary -Value ([byte[]] $estado.Pontilhado) -Force | Out-Null
        }
        New-ItemProperty -Path $iniciar -Name 'StickyNotions' -PropertyType String -Value "`"$Programa`" --inicializacao" -Force | Out-Null
    }
    Remove-ItemProperty -Path $iniciar -Name 'Pontilhado'
    Remove-ItemProperty -Path $aprovados -Name 'Pontilhado' -ErrorAction SilentlyContinue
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
    $baixado = Join-Path ([IO.Path]::GetTempPath()) "StickyNotions-$([Guid]::NewGuid()).exe"
    $ProgressPreference = 'SilentlyContinue' # a barra de progresso deixa o download muito lento no PowerShell 5.1

    # A lista vem primeiro: se ela existe e não traz o programa, a versão com o novo nome ainda não saiu.
    $hashes = "$baixado.txt"
    try {
        Invoke-WebRequest -Uri "$Origem/SHA256SUMS.txt" -OutFile $hashes -UseBasicParsing
    }
    catch {
        throw "Não foi possível baixar de $Origem. Nada foi alterado. $($_.Exception.Message)"
    }
    $linha = Get-Content -LiteralPath $hashes | Where-Object { $_ -match '\sStickyNotions\.exe$' }
    Remove-Item -LiteralPath $hashes
    if (-not $linha) {
        Write-Host 'A nova versão ainda não foi publicada. Nada foi alterado; tente de novo mais tarde.' -ForegroundColor Yellow
        exit 3
    }

    Write-Host 'Baixando a versão mais recente (cerca de 70 MB)...'
    Invoke-WebRequest -Uri "$Origem/StickyNotions.exe" -OutFile $baixado -UseBasicParsing
    if (($linha -split '\s+')[0] -ne (Get-FileHash -LiteralPath $baixado -Algorithm SHA256).Hash) {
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
$menuIniciar = [Environment]::GetFolderPath('Programs')

Stop-Programa $programa
New-Item -ItemType Directory -Path $destino -Force | Out-Null
$novo = "$programa.novo"
Copy-Item -LiteralPath $Executavel -Destination $novo -Force
Invoke-ComNovasTentativas { Move-Item -LiteralPath $novo -Destination $programa -Force }
if ((Get-FileHash -LiteralPath $programa -Algorithm SHA256).Hash -ne (Get-FileHash -LiteralPath $Executavel -Algorithm SHA256).Hash) {
    throw 'O programa instalado não confere com o original. Tente de novo.'
}
Unblock-File -LiteralPath $programa
if ($baixado) {
    Remove-Item -LiteralPath $baixado
}

$atalho = (New-Object -ComObject WScript.Shell).CreateShortcut((Join-Path $menuIniciar 'Sticky Notions.lnk'))
$atalho.TargetPath = $programa
$atalho.WorkingDirectory = $destino
$atalho.Description = 'Post-its virtuais com os atalhos do Notion'
$atalho.Save()

# O Pontilhado só é removido aqui, com o programa novo já instalado e conferido.
$destinoAntigo = Join-Path $env:LOCALAPPDATA 'Programs\Pontilhado'
try {
    Stop-Programa (Join-Path $destinoAntigo 'Pontilhado.exe')
    Move-Inicializacao $programa
    foreach ($caminho in @((Join-Path $menuIniciar 'Pontilhado.lnk'), $destinoAntigo)) {
        if (Test-Path -LiteralPath $caminho) {
            Invoke-ComNovasTentativas { Remove-Item -LiteralPath $caminho -Recurse -Force }
        }
    }
}
catch {
    Write-Warning "O Sticky Notions foi instalado, mas o Pontilhado não pôde ser removido por completo. Rode este script de novo. $($_.Exception.Message)"
}

Write-Host "Sticky Notions instalado em $destino" -ForegroundColor Green
if (-not $NaoAbrir) {
    Start-Process -FilePath $programa
}

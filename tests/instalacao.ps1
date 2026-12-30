<#
.SYNOPSIS
    Prova a instalação, a troca do Pontilhado e a remoção com programas de verdade.
.DESCRIPTION
    Mexe na instalação, nas notas e no registro do usuário atual. Por isso só roda no GitHub Actions.
.PARAMETER Cenario
    Um cenário por passo do ci.yml. O nome do passo começa com os critérios que ele prova.
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)]
    [ValidateSet('Troca', 'FalhaNaInstalacao', 'Inicializacao', 'NaoPublicada', 'Download', 'AbrirAntigo', 'FalhaNaMigracao', 'Remocao', 'Pacote')]
    [string] $Cenario
)

$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'
if ($env:GITHUB_ACTIONS -ne 'true') {
    throw 'Este teste altera a instalação e as notas de quem o executa. Ele só roda no GitHub Actions.'
}

$raiz = Split-Path -Parent $PSScriptRoot
$instalador = Join-Path $raiz 'scripts\instalar.ps1'
$menuIniciar = [Environment]::GetFolderPath('Programs')
$iniciar = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'
$aprovados = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run'
$versaoAntiga = 'https://github.com/marlonbraga/pontilhado/releases/download/v1.0.0' # o endereço antigo é redirecionado

$novo = @{
    Pasta = "$env:LOCALAPPDATA\Programs\StickyNotions"
    Programa = "$env:LOCALAPPDATA\Programs\StickyNotions\StickyNotions.exe"
    Atalho = "$menuIniciar\Sticky Notions.lnk"
    Dados = "$env:APPDATA\StickyNotions"
    Processo = 'StickyNotions'
}
$antigo = @{
    Pasta = "$env:LOCALAPPDATA\Programs\Pontilhado"
    Programa = "$env:LOCALAPPDATA\Programs\Pontilhado\Pontilhado.exe"
    Atalho = "$menuIniciar\Pontilhado.lnk"
    Dados = "$env:APPDATA\Pontilhado"
    Processo = 'Pontilhado'
}

function Assert-Verdade([bool] $Condicao, [string] $Mensagem) {
    if (-not $Condicao) { throw "Falhou: $Mensagem" }
    Write-Host "ok: $Mensagem"
}

function Clear-Tudo {
    $abertos = Get-Process -Name $novo.Processo, $antigo.Processo -ErrorAction SilentlyContinue
    if ($abertos) {
        $abertos | Stop-Process -Force
        $abertos | Wait-Process -Timeout 10
        Start-Sleep -Seconds 1
    }
    foreach ($versao in $novo, $antigo) {
        foreach ($caminho in $versao.Pasta, $versao.Atalho, $versao.Dados) {
            if (Test-Path -LiteralPath $caminho) { Remove-Item -LiteralPath $caminho -Recurse -Force }
        }
        foreach ($chave in $iniciar, $aprovados) {
            Remove-ItemProperty -Path $chave -Name $versao.Processo -ErrorAction SilentlyContinue
        }
    }
}

# Roda um script em outro processo, como no README, e devolve o código de saída e o texto.
function Invoke-Script([string] $Caminho, [string[]] $Argumentos = @()) {
    $ErrorActionPreference = 'Continue' # no PowerShell 5.1, texto na saída de erro interromperia este script
    $texto = & powershell -NoProfile -ExecutionPolicy Bypass -File $Caminho @Argumentos 2>&1 | Out-String
    $codigo = $LASTEXITCODE
    Write-Host $texto
    [pscustomobject] @{ Codigo = $codigo; Texto = $texto -replace '\s+', ' ' }
}

# O pacote oficial da v1.0.0, com o programa e o instalador originais.
function Get-PacoteAntigo {
    $pasta = Join-Path $env:RUNNER_TEMP 'v1.0.0'
    if (-not (Test-Path $pasta)) {
        $zip = "$pasta.zip"
        Invoke-WebRequest -Uri "$versaoAntiga/Pontilhado-1.0.0-win-x64.zip" -OutFile $zip -UseBasicParsing
        if ((Get-FileHash $zip -Algorithm SHA256).Hash -ne '3e697848614bec46fc287ea3bf1c8426da842ac59a445a70c957aba1f10412ae') {
            throw 'O pacote da v1.0.0 não confere com o SHA-256 conhecido.'
        }
        Expand-Archive -Path $zip -DestinationPath $pasta
    }
    $pasta
}

function Install-Antigo([switch] $Abrir) {
    $argumentos = if ($Abrir) { @() } else { @('-NaoAbrir') }
    $resultado = Invoke-Script (Join-Path (Get-PacoteAntigo) 'instalar.ps1') $argumentos
    Assert-Verdade ($resultado.Codigo -eq 0 -and (Test-Path $antigo.Programa) -and (Test-Path $antigo.Atalho)) 'a v1.0.0 foi instalada'
}

# Uma cópia do instalador sem executável por perto, para obrigar o download.
function Copy-Instalador {
    $copia = Join-Path $env:RUNNER_TEMP 'instalar-sticky-notions.ps1'
    Copy-Item $instalador $copia -Force
    $copia
}

function Get-Notas($Versao) {
    @(Get-ChildItem "$($Versao.Dados)\notas\*.json" -ErrorAction SilentlyContinue | ForEach-Object Name | Sort-Object)
}

function Wait-Ate([scriptblock] $Condicao, [int] $Segundos = 30) {
    $limite = (Get-Date).AddSeconds($Segundos)
    while (-not (& $Condicao)) {
        if ((Get-Date) -gt $limite) { return $false }
        Start-Sleep -Milliseconds 500
    }
    $true
}

function Assert-NovoAberto {
    Assert-Verdade (Wait-Ate { Get-Process -Name $novo.Processo -ErrorAction SilentlyContinue }) 'o Sticky Notions está aberto'
    Start-Sleep -Seconds 5
    Assert-Verdade ((Get-Process -Name $novo.Processo).Responding) 'o Sticky Notions está respondendo'
}

function Get-Valor([string] $Chave, [string] $Nome) {
    $item = Get-ItemProperty -Path $Chave -Name $Nome -ErrorAction SilentlyContinue
    if ($item) { $item.$Nome }
}

# Um perfil novo do Windows pode ainda não ter a chave.
function Set-Valor([string] $Chave, [string] $Nome, $Valor, [string] $Tipo) {
    if (-not (Test-Path $Chave)) { New-Item -Path $Chave -Force | Out-Null }
    New-ItemProperty -Path $Chave -Name $Nome -PropertyType $Tipo -Value $Valor -Force | Out-Null
}

function Test-JanelaAberta([string] $Titulo) {
    Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes
    $condicao = New-Object Windows.Automation.PropertyCondition ([Windows.Automation.AutomationElement]::NameProperty), $Titulo
    $null -ne [Windows.Automation.AutomationElement]::RootElement.FindFirst([Windows.Automation.TreeScope]::Children, $condicao)
}

function Test-Troca {
    Install-Antigo -Abrir
    Assert-Verdade (Wait-Ate { (Get-Notas $antigo).Count -gt 0 }) 'a v1.0.0 gravou uma nota'
    $notas = Get-Notas $antigo

    $resultado = Invoke-Script $instalador

    Assert-Verdade ($resultado.Codigo -eq 0) 'a instalação terminou sem erro'
    Assert-NovoAberto
    Assert-Verdade ((Test-Path $novo.Programa) -and (Test-Path $novo.Atalho)) 'o programa e o atalho novos existem'
    Assert-Verdade (-not (Test-Path $antigo.Pasta) -and -not (Test-Path $antigo.Atalho)) 'o programa e o atalho antigos foram removidos'
    Assert-Verdade (-not (Get-Process -Name $antigo.Processo -ErrorAction SilentlyContinue)) 'o Pontilhado foi fechado'
    Assert-Verdade ("$(Get-Notas $novo)" -eq "$notas") 'as mesmas notas estão na pasta nova'
    Assert-Verdade (-not (Test-Path "$($antigo.Dados)*")) 'a pasta de notas antiga foi apagada'
}

function Test-FalhaNaInstalacao {
    Install-Antigo
    $inexistente = Invoke-Script $instalador @('-Executavel', 'C:\nao-existe.exe')
    Assert-Verdade ($inexistente.Codigo -ne 0) 'executável inexistente é um erro'
    Set-Content -LiteralPath $novo.Pasta -Value 'um arquivo no lugar da pasta'
    $bloqueada = Invoke-Script $instalador
    Assert-Verdade ($bloqueada.Codigo -ne 0) 'pasta de destino bloqueada é um erro'
    Assert-Verdade ((Test-Path $antigo.Programa) -and (Test-Path $antigo.Atalho)) 'o Pontilhado continua instalado'
}

function Test-Inicializacao {
    $desativado = [byte[]] (3, 0, 0, 0, 1, 2, 3, 4, 5, 6, 7, 8)
    foreach ($caso in 'ligada', 'desligada', 'desativada') {
        Write-Host "--- inicialização $caso"
        Clear-Tudo
        Install-Antigo
        if ($caso -ne 'desligada') {
            Set-Valor $iniciar 'Pontilhado' "`"$($antigo.Programa)`" --inicializacao" 'String'
        }
        if ($caso -eq 'desativada') {
            Set-Valor $aprovados 'Pontilhado' $desativado 'Binary'
        }

        $resultado = Invoke-Script $instalador @('-NaoAbrir')

        Assert-Verdade ($resultado.Codigo -eq 0) 'a instalação terminou sem erro'
        $esperado = if ($caso -eq 'desligada') { $null } else { "`"$($novo.Programa)`" --inicializacao" }
        Assert-Verdade ((Get-Valor $iniciar 'StickyNotions') -eq $esperado) 'a inicialização nova é a esperada'
        Assert-Verdade ($null -eq (Get-Valor $iniciar 'Pontilhado')) 'a inicialização antiga não existe'
        if ($caso -eq 'desativada') {
            Assert-Verdade ("$(Get-Valor $aprovados 'StickyNotions')" -eq "$desativado") 'continua desativada no Gerenciador de Tarefas'
        }
    }
}

function Test-NaoPublicada {
    Install-Antigo
    $resultado = Invoke-Script (Copy-Instalador) @('-Origem', $versaoAntiga)
    Assert-Verdade ($resultado.Codigo -eq 3) 'uma release sem StickyNotions.exe dá código 3'
    Assert-Verdade ($resultado.Texto -like '*foi publicada*') 'o aviso explica o motivo'
    $errado = Invoke-Script (Copy-Instalador) @('-Origem', 'https://github.com/marlonbraga/nao-existe/releases/latest/download')
    Assert-Verdade ($errado.Codigo -eq 1) 'um endereço errado é erro, não versão pendente'
    Assert-Verdade ((Test-Path $antigo.Programa) -and (Test-Path $antigo.Atalho) -and -not (Test-Path $novo.Pasta)) 'nada foi alterado'
}

function Test-Download {
    # Até o repositório ser renomeado, o endereço padrão do instalador ainda não existe.
    $origem = "https://github.com/$env:GITHUB_REPOSITORY/releases/latest/download"
    $argumentos = if ($env:GITHUB_REPOSITORY -eq 'marlonbraga/sticky-notions') { @() } else { @('-Origem', $origem) }
    $lista = Join-Path $env:RUNNER_TEMP 'lista.txt'
    Invoke-WebRequest -Uri "$origem/SHA256SUMS.txt" -OutFile $lista -UseBasicParsing
    $publicada = [bool] (Select-String -Path $lista -Pattern '\sStickyNotions\.exe$' -Quiet)

    $resultado = Invoke-Script (Copy-Instalador) $argumentos

    if ($publicada) {
        Assert-Verdade ($resultado.Codigo -eq 0) 'a versão publicada foi instalada'
        Assert-NovoAberto
    }
    else {
        Assert-Verdade ($resultado.Codigo -eq 3) 'a versão nova ainda não foi publicada'
        Assert-Verdade (-not (Test-Path $novo.Pasta) -and -not (Test-Path $novo.Atalho)) 'nada foi alterado'
    }
}

function Test-AbrirAntigo {
    Assert-Verdade ((Invoke-Script $instalador).Codigo -eq 0) 'o Sticky Notions foi instalado'
    Assert-NovoAberto
    Assert-Verdade (-not (Test-JanelaAberta 'Sticky Notions')) 'o gerenciador está fechado'

    $processo = Start-Process (Join-Path (Get-PacoteAntigo) 'Pontilhado.exe') -PassThru

    Assert-Verdade ($processo.WaitForExit(30000)) 'o Pontilhado encerrou sozinho'
    Assert-Verdade (Wait-Ate { Test-JanelaAberta 'Sticky Notions' }) 'o gerenciador do Sticky Notions apareceu'
    Assert-Verdade (-not (Test-Path $antigo.Dados)) 'o Pontilhado não criou arquivos'
}

function Test-FalhaNaMigracao {
    $nota = "$($antigo.Dados)\notas\11111111-1111-1111-1111-111111111111.json"
    New-Item -ItemType Directory -Path (Split-Path $nota) -Force | Out-Null
    Set-Content -LiteralPath $nota -Value 'conteúdo'
    $trava = [IO.File]::Open($nota, 'Open', 'ReadWrite', 'None')
    try {
        Assert-Verdade ((Invoke-Script $instalador).Codigo -eq 0) 'o Sticky Notions foi instalado'
        Assert-Verdade (Wait-Ate { Test-JanelaAberta 'Sticky Notions' }) 'o aviso apareceu'
        Assert-Verdade ((Get-Notas $novo).Count -eq 0) 'o app não criou nem mostrou notas'
    }
    finally {
        $trava.Dispose()
    }
    Assert-Verdade ((Get-Notas $antigo).Count -eq 1) 'a nota antiga continua no lugar'
}

function Test-Remocao {
    $desinstalador = Join-Path $raiz 'scripts\desinstalar.ps1'
    $pastas = $novo.Dados, $antigo.Dados, "$($antigo.Dados).migrado-abc"

    Install-Antigo
    Set-Valor $iniciar 'Pontilhado' 'antigo' 'String'
    Assert-Verdade ((Invoke-Script $instalador @('-NaoAbrir')).Codigo -eq 0) 'o Sticky Notions foi instalado'
    Install-Antigo # os dois instalados
    Set-Valor $iniciar 'Pontilhado' 'antigo' 'String'
    foreach ($pasta in $pastas) {
        New-Item -ItemType Directory -Path "$pasta\notas" -Force | Out-Null
        Set-Content -LiteralPath "$pasta\notas\a.json" -Value 'nota'
    }

    Assert-Verdade ((Invoke-Script $desinstalador).Codigo -eq 0) 'a remoção terminou sem erro'
    foreach ($versao in $novo, $antigo) {
        Assert-Verdade (-not (Test-Path $versao.Pasta) -and -not (Test-Path $versao.Atalho)) "o programa e o atalho saíram: $($versao.Processo)"
        Assert-Verdade ($null -eq (Get-Valor $iniciar $versao.Processo)) "a inicialização saiu: $($versao.Processo)"
    }
    foreach ($pasta in $pastas) { Assert-Verdade (Test-Path "$pasta\notas\a.json") "as notas ficaram em $pasta" }

    Assert-Verdade ((Invoke-Script $desinstalador @('-ApagarNotas')).Codigo -eq 0) 'a remoção com -ApagarNotas terminou sem erro'
    foreach ($pasta in $pastas) { Assert-Verdade (-not (Test-Path $pasta)) "as notas foram apagadas de $pasta" }
}

function Test-Pacote {
    Assert-Verdade ((Invoke-Script (Join-Path $raiz 'scripts\empacotar.ps1') @('-Versao', '9.8.7')).Codigo -eq 0) 'o pacote foi gerado'
    $saida = Join-Path $raiz 'artifacts\release'
    $zip = 'StickyNotions-9.8.7-win-x64.zip'
    $nomes = @(Get-ChildItem $saida | ForEach-Object Name | Sort-Object)
    Assert-Verdade ("$nomes" -eq "SHA256SUMS.txt StickyNotions.exe $zip") "os arquivos são os esperados: $nomes"
    Assert-Verdade ((Get-Item "$saida\StickyNotions.exe").VersionInfo.FileVersion -like '9.8.7*') 'o executável tem a versão da tag'

    $linhas = Get-Content "$saida\SHA256SUMS.txt"
    foreach ($arquivo in 'StickyNotions.exe', $zip) {
        $esperada = "$((Get-FileHash "$saida\$arquivo" -Algorithm SHA256).Hash.ToLower())  $arquivo"
        Assert-Verdade ($linhas -contains $esperada) "o hash confere: $arquivo"
    }

    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $aberto = [IO.Compression.ZipFile]::OpenRead("$saida\$zip")
    try { $dentro = @($aberto.Entries | ForEach-Object FullName) } finally { $aberto.Dispose() }
    foreach ($arquivo in 'StickyNotions.exe', 'instalar.ps1', 'desinstalar.ps1') {
        Assert-Verdade ($dentro -contains $arquivo) "o zip contém $arquivo"
    }
}

Clear-Tudo
try {
    & "Test-$Cenario"
}
finally {
    Clear-Tudo
}

# Sem isto, o passo do CI termina com o código do último instalador, que em alguns cenários falha de propósito.
exit 0

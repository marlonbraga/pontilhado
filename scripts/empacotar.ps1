<#
.SYNOPSIS
    Gera em artifacts\release os arquivos de uma release: o executável, o zip com os scripts e o SHA256SUMS.txt.
.PARAMETER Versao
    Versão no formato 1.2.3, sem o "v" da tag.
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)]
    [string] $Versao
)

$ErrorActionPreference = 'Stop'

$raiz = Split-Path -Parent $PSScriptRoot
$conteudo = Join-Path $raiz 'artifacts\pacote'
$saida = Join-Path $raiz 'artifacts\release'
foreach ($pasta in $conteudo, $saida) {
    if (Test-Path -LiteralPath $pasta) { Remove-Item -LiteralPath $pasta -Recurse -Force }
    New-Item -ItemType Directory -Path $pasta | Out-Null
}

dotnet publish (Join-Path $raiz 'src\StickyNotions.Desktop') --configuration Release --output $conteudo "-p:Version=$Versao"
if ($LASTEXITCODE -ne 0) {
    throw 'A publicação falhou.'
}

Copy-Item (Join-Path $PSScriptRoot 'instalar.ps1'), (Join-Path $PSScriptRoot 'desinstalar.ps1') $conteudo
Compress-Archive -Path (Join-Path $conteudo '*') -DestinationPath (Join-Path $saida "StickyNotions-$Versao-win-x64.zip")
Copy-Item (Join-Path $conteudo 'StickyNotions.exe') $saida
$hashes = Get-ChildItem -LiteralPath $saida |
    ForEach-Object { "$((Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash.ToLower())  $($_.Name)" }
Set-Content -LiteralPath (Join-Path $saida 'SHA256SUMS.txt') -Value $hashes

Write-Host "Pronto: $saida" -ForegroundColor Green

<#
.SYNOPSIS
    Gera artifacts\publish\StickyNotions.exe, um executável único que não precisa de .NET instalado.
#>
[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'

$raiz = Split-Path -Parent $PSScriptRoot
$saida = Join-Path $raiz 'artifacts\publish'
dotnet publish (Join-Path $raiz 'src\StickyNotions.Desktop') --configuration Release --output $saida
if ($LASTEXITCODE -ne 0) {
    throw 'A publicação falhou.'
}

Write-Host "Pronto: $(Join-Path $saida 'StickyNotions.exe')" -ForegroundColor Green

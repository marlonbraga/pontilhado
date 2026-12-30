# F13-renomear proofs

**HEAD**: 4348aaa
**Tree**: clean
**Shell**: C:/Program Files/Git\bin\bash.exe -o pipefail
**Result**: 32 pass, 0 fail

| Check | Proof | Result |
| --- | --- | --- |
| C1 | `diff <(git grep -hoE '\*\*F(0[1-9]/1[0-2])-[0-9]+\*\*' 5048f6c -- .specs/features / sort) <(git grep -hoE '\*\` | pass |
| C2 | `test "$(gh repo view marlonbraga/sticky-notions --json name --jq .name)" = sticky-notions && gh project list -` | pass |
| F13-01 | `run desktop` | pass |
| F13-02 | `run infra` | pass |
| F13-03 | `run infra` | pass |
| F13-04 | `check C1` | pass |
| F13-05 | `run infra` | pass |
| F13-06 | `run infra` | pass |
| F13-07 | `run infra` | pass |
| F13-08 | `run infra` | pass |
| F13-09 | `run infra` | pass |
| F13-10 | `run desktop` | pass |
| F13-11 | `run infra` | pass |
| F13-12 | `run infra` | pass |
| F13-13 | `run infra` | pass |
| F13-25 | `run desktop` | pass |
| F13-26 | `run infra` | pass |
| F13-14 | `run ci` | pass |
| F13-15 | `run ci` | pass |
| F13-16 | `run ci` | pass |
| F13-23 | `run desktop` | pass |
| F13-17 | `run ci` | pass |
| F13-27 | `run ci` | pass |
| F13-18 | `run ci` | pass |
| F13-19 | `run ci` | pass |
| F13-24 | `run infra` | pass |
| F13-20 | `check C2` | pass |
| F13-21 | `run infra` | pass |
| F13-22 | `run infra` | pass |
| Build | `dotnet format --verify-no-changes` | pass |
| Build | `dotnet build --configuration Release` | pass |
| Build | `dotnet test --configuration Release --no-build` | pass |

## Output

`Run infra` - exit 0

```
  from C:\dev\pontilhado-F13\tests\StickyNotions.Infrastructure.Tests\bin\Debug\net10.0\StickyNotions.Infrastructure.Tests.dll (net10.0|x64)
passed F13-05 sem pasta antiga, nada é criado (3ms)
  from C:\dev\pontilhado-F13\tests\StickyNotions.Infrastructure.Tests\bin\Debug\net10.0\StickyNotions.Infrastructure.Tests.dll (net10.0|x64)
passed F13-06 apaga a pasta antiga depois de entregar conteúdo idêntico (49ms)
  from C:\dev\pontilhado-F13\tests\StickyNotions.Infrastructure.Tests\bin\Debug\net10.0\StickyNotions.Infrastructure.Tests.dll (net10.0|x64)
passed F13-05 move notas e todos os outros arquivos para a pasta nova (82ms)
  from C:\dev\pontilhado-F13\tests\StickyNotions.Infrastructure.Tests\bin\Debug\net10.0\StickyNotions.Infrastructure.Tests.dll (net10.0|x64)
C:\dev\pontilhado-F13\tests\StickyNotions.Infrastructure.Tests\bin\Debug\net10.0\StickyNotions.Infrastructure.Tests.dll (net10.0|x64) passed (4s 305ms)

Test run summary: Passed!
  total: 33
  failed: 0
  succeeded: 33
  skipped: 0
  duration: 6s 448ms
```

`Run desktop` - exit 0

```
  from C:\dev\pontilhado-F13\tests\StickyNotions.Desktop.Tests\bin\Debug\net10.0-windows\win-x64\StickyNotions.Desktop.Tests.dll (net10.0|x64)
passed F13-01 os avisos usam o nome Sticky Notions no título (0ms)
  from C:\dev\pontilhado-F13\tests\StickyNotions.Desktop.Tests\bin\Debug\net10.0-windows\win-x64\StickyNotions.Desktop.Tests.dll (net10.0|x64)
passed F13-01 o gerenciador mostra o nome Sticky Notions (749ms)
  from C:\dev\pontilhado-F13\tests\StickyNotions.Desktop.Tests\bin\Debug\net10.0-windows\win-x64\StickyNotions.Desktop.Tests.dll (net10.0|x64)
passed F13-01 a bandeja mostra o nome Sticky Notions (291ms)
  from C:\dev\pontilhado-F13\tests\StickyNotions.Desktop.Tests\bin\Debug\net10.0-windows\win-x64\StickyNotions.Desktop.Tests.dll (net10.0|x64)
C:\dev\pontilhado-F13\tests\StickyNotions.Desktop.Tests\bin\Debug\net10.0-windows\win-x64\StickyNotions.Desktop.Tests.dll (net10.0|x64) passed (3s 949ms)

Test run summary: Passed!
  total: 13
  failed: 0
  succeeded: 13
  skipped: 0
  duration: 5s 897ms
```

`Run ci` - exit 0

```
Publicar executável
Testar instalação, atualização e remoção
F13-14 F13-05 F13-01 o instalador troca a v1.0.0 pelo Sticky Notions e as notas acompanham
F13-15 se a instalação falha, o Pontilhado continua instalado
F13-16 a instalação transfere a inicialização com o Windows
F13-18 sem a nova versão publicada, o instalador avisa e não altera nada
F13-19 F11-06 instalação com download, como no README
F13-25 abrir o Pontilhado mostra o gerenciador do Sticky Notions
F13-07 se a migração falha, o app avisa e não abre sem as notas
F13-17 F13-27 a remoção alcança o Pontilhado e só apaga as notas quando pedido
F13-24 o pacote da release traz o executável, o zip com os scripts e os hashes
Run actions/upload-artifact@v6
Post Run actions/setup-dotnet@v5
Post Run actions/checkout@v6
Complete job
```

`diff <(git grep -hoE '\*\*F(0[1-9]/1[0-2])-[0-9]+\*\*' 5048f6c -- .specs/features / sort) <(git grep -hoE '\*\` - exit 0

```
(no output)
```

`test "$(gh repo view marlonbraga/sticky-notions --json name --jq .name)" = sticky-notions && gh project list -` - exit 0

```
Sticky Notions
```

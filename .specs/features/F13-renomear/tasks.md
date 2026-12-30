# Renomear para Sticky Notions Tasks

**Approved**: 2026-12-30 - user: "sim, aceito as três recomendações e aprovo tudo"
**Slice gate**: `dotnet test --project tests/StickyNotions.Infrastructure.Tests --output Detailed; dotnet test --project tests/StickyNotions.Desktop.Tests --output Detailed`
**Run infra**: `dotnet test --project tests/StickyNotions.Infrastructure.Tests --output Detailed --filter-display-name "F13-*"`
**Run desktop**: `dotnet test --project tests/StickyNotions.Desktop.Tests --output Detailed --filter-display-name "F13-*"`
**Run ci**: `gh run view $(gh run list --commit $(git rev-parse HEAD) --workflow ci.yml --status success --limit 1 --json databaseId --jq '.[0].databaseId') --json jobs --jq '.jobs[].steps[] | select(.conclusion=="success") | .name'`
**Build**: `dotnet format --verify-no-changes; dotnet build --configuration Release; dotnet test --configuration Release --no-build`

`Run ci` lê os nomes dos passos aprovados no CI para o commit atual. Exige o `gh` autenticado e a branch enviada ao GitHub. Os cenários de instalação não rodam na máquina de quem desenvolve, porque mexem na instalação e nas notas reais.

## Slices

- [x] **S1** O app compila, abre e se apresenta com o nome novo - F13-01..04
  Primeiro atualiza F01 a F12 com o nome novo; depois `git mv` e a troca nos arquivos, inclusive scripts e workflows.
  Gate also runs: `dotnet test --configuration Release`
- [x] **S2** As notas passam para a pasta nova - F13-05, F13-06, F13-11..13
- [x] **S3** A migração resiste a falhas, interrupções e conflitos - F13-07..09
- [x] **S4** O app convive com o Pontilhado e assume a inicialização - F13-10, F13-23, F13-25, F13-26
- [x] **S5** O instalador troca o programa - F13-14..16, F13-18, F13-19
  Where: `scripts/instalar.ps1`, `tests/instalacao.ps1`, `.github/workflows/ci.yml`
- [x] **S6** Remoção, release e README - F13-17, F13-21, F13-22, F13-24, F13-27
  Where: `scripts/desinstalar.ps1`, `scripts/empacotar.ps1`, `.github/workflows/`, `README.md`
- [x] **S7** Repositório e Project renomeados, com autorização de Marlon na hora - F13-20
  Depois de renomear, o CI roda de novo com o endereço padrão.

## Plano de testes

O nome de cada teste ou passo do CI começa com o ID. Cada linha descreve o cenário; o resultado esperado está no critério.

| Critério | Tipo | Cenário |
| --- | --- | --- |
| F13-01 | Desktop | Título do gerenciador, texto da bandeja e título dos avisos; o atalho é conferido no CI com F13-14 |
| F13-02 | Arquitetura | Nomes dos assemblies e dos projetos da solução; nome do executável no CI |
| F13-03 | Arquitetura | Varredura do repositório contra `nome-antigo.txt`; amostras com nome não permitido e com quantidade diferente falham |
| F13-04 | Comando (C1) | Lista de IDs de F01 a F12 antes e depois |
| F13-05 | Infrastructure | Pasta antiga com notas, `erros.log`, `.corrompido` e subpasta; pasta nova ausente e pasta nova já com notas |
| F13-06 | Infrastructure | Conteúdo idêntico e pasta antiga apagada; aposentada que restou é apagada na abertura seguinte |
| F13-07 | Infrastructure e Desktop | Arquivo de origem bloqueado e destino impossível de criar: exceção com o motivo, pasta antiga intacta; o app não carrega notas |
| F13-08 | Infrastructure | Cada linha da tabela de retomada; entrega feita pela metade; nota editada ou excluída no Pontilhado depois de uma tentativa que falhou |
| F13-09 | Infrastructure | Mesmo arquivo igual, mesmo arquivo diferente, nota ilegível e nota de versão mais nova; retomar não duplica o conflito |
| F13-10 | Desktop | Sinal antigo ocupado, com nome de teste: repetir até liberar e cancelar; nada é movido enquanto ocupado |
| F13-11, F13-12, F13-13 | Infrastructure | `DataDirectory.Resolve` com cada combinação das variáveis, inclusive vazias |
| F13-14 | CI | v1.0.0 instalada, aberta e com notas; roda o novo instalador; confere programa, atalho, notas e remoção do antigo |
| F13-15 | CI | Executável de origem inválido e pasta de destino bloqueada; o Pontilhado continua instalado |
| F13-16 | CI | Inicialização ligada, desligada e desativada no Gerenciador de Tarefas |
| F13-17 | CI | `-ApagarNotas` com as duas pastas e uma aposentada; sem o parâmetro, tudo fica |
| F13-18 | CI | `-Origem` na v1.0.0: código 3, mensagem e nada alterado; origem inexistente: código 1 |
| F13-19 | CI | Download da última release com os dois resultados aceitos no design |
| F13-20 | Comando (C2) | Repositório e Project respondem pelo nome novo |
| F13-21, F13-22 | Arquitetura | Endereços e aviso presentes em `README.md` e `scripts/instalar.ps1` |
| F13-23 | Desktop | Chave de teste com o valor antigo ligado, ausente e desativado |
| F13-24 | CI | `empacotar.ps1` gera o executável, o zip com os scripts e hashes corretos; `release.yml` usa o título "Sticky Notions" |
| F13-25 | Desktop e CI | Segundo sinal com nome de teste abre o gerenciador; no CI, a v1.0.0 real encerra sem criar arquivos |
| F13-26 | Desktop | Sinal ocupado e mesma pasta, por cada variável |
| F13-27 | CI | v1.0.0 instalada e o novo `desinstalar.ps1`; as notas ficam |

## Checks

**C1** - Os IDs de F01 a F12 são os mesmos de antes da troca (F13-04)
Proof: `diff <(git grep -hoE '\*\*F(0[1-9]|1[0-2])-[0-9]+\*\*' 5048f6c -- .specs/features | sort) <(git grep -hoE '\*\*F(0[1-9]|1[0-2])-[0-9]+\*\*' HEAD -- .specs/features | sort)`

**C2** - O repositório e o Project têm o nome novo (F13-20)
Proof: `test "$(gh repo view marlonbraga/sticky-notions --json name --jq .name)" = sticky-notions && gh project list --owner marlonbraga --format json --jq '.projects[].title' | grep -x 'Sticky Notions'`

## Handoff

**Settled mid-build:** F13-20, renomear o repositório e o Project: "pode renomear o repositório e o Project quando o CI passar" (Marlon, 2026-12-30)
**Dispatched:** Verifier em e63dc1f, 2026-12-30; concluído, PASS
**Walked:** none

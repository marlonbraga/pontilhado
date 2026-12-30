# Rastreabilidade entre critérios e testes Tasks

**Approved**: 2026-12-30 - user: "Eu aprovo"
**Slice gate**: `dotnet test --configuration Release`
**Run all**: `dotnet test --configuration Release --output Detailed`
**Build**: `dotnet format --verify-no-changes; dotnet build --configuration Release; dotnet test --configuration Release --no-build`

Só começa depois que a F13 estiver na `main`. Os caminhos usam os nomes de hoje (ver "Ordem em relação à F13" em [design.md](design.md)).

## Slices

- [ ] **S1** Ler critérios, citações e marcas e mostrar o relatório do repositório real - F12-02, F12-03, F12-08, F12-10
  Onde: `tests/StickyNotions.Traceability.Tests/`, `.specs/VERIFICACAO.md`, `StickyNotions.slnx`
  Critério sem verificação aparece no relatório, mas ainda não reprova; isso muda em S6.
- [ ] **S2** Isolar os testes dos dados reais e manter ativo o teste de um defeito conhecido - F12-07, F12-09
  Onde: `tests/Shared/`, `tests/Directory.Build.props`, `tests/app-completo.ps1` (só a recusa fora do CI)
- [ ] **S3** Conferir e provar os critérios do editor: F05, F06 e F07 - F12-05, F12-06, F12-11
  Onde: `tests/StickyNotions.Domain.Tests`, `tests/StickyNotions.Desktop.Tests`, `Editor/BlockEditor.cs`, `auditoria.md`
- [ ] **S4** Conferir e provar os critérios de notas, janelas, gerenciador e arquivos: F01 a F04, F08 e F09 - F12-05, F12-06, F12-11
  Onde: os quatro projetos de teste e `auditoria.md`
- [ ] **S5** Conferir e provar os critérios de bandeja, instalação e renomeação: F10, F11 e F13 - F12-05, F12-06, F12-11
  Onde: `Shell/TrayIcon.cs`, `Shell/StartupRegistration.cs`, `Shell/ExitSequence.cs`, `tests/app-completo.ps1`, `ci.yml`, `release.yml`, `auditoria.md`
  Os cenários do app completo só rodam no CI, depois do push.
- [ ] **S6** Fazer o CI reprovar critério sem verificação e escrever o roteiro manual do PR - F12-01, F12-04
  Onde: `RepositoryTraceabilityTests`, `.specs/README.md`, descrição do PR

## Plano de testes

| Critério | Tipo | Cenário |
| --- | --- | --- |
| F12-01 | unidade | Critério sem citação nem marca vira problema com o ID; com teste ignorado, comentado ou passo condicional, também |
| F12-01 | repositório real | Nenhum critério sem verificação; nenhuma especificação lida é falha |
| F12-02 | unidade | ID inexistente em teste, passo e marca: problema com ID, arquivo e linha |
| F12-02 | repositório real | Nenhum ID inexistente |
| F12-03 | unidade | `manual` com motivo passa; sem motivo, falha |
| F12-04 | manual, com C2 | O PR tem os passos e o resultado esperado de cada critério manual |
| F12-05 | repositório real | Nenhum critério de F01 a F11 e F13 sem prova ou marca |
| F12-06, F12-11 | manual, com C1 | Cada linha de `auditoria.md` diz o que o teste executa e o que confere |
| F12-07 | unidade | Falha esperada passa; sucesso inesperado falha e cita o card; outra exceção sobe; marca sem o teste do mesmo card é problema |
| F12-08 | unidade | Relatório com os três totais, o motivo de cada manual, o card de cada bloqueado e, à parte, os verificados só na Release; escrito também quando há problemas |
| F12-09 | integração, em cada projeto | A pasta de dados do teste fica fora de `%APPDATA%` |
| F12-09 | integração | `app-completo.ps1` termina com erro sem `GITHUB_ACTIONS` e não abre o app |
| F12-10 | unidade | `#12` passa; vazio e texto sem número falham |
| Arquitetura | unidade | `StickyNotions.Traceability.Tests` não referencia projetos do app; nenhum assembly do app referencia `System.Net.*` (F09-09) |

A prova prevista para cada um dos 42 critérios sem citação está em [design.md](design.md), "Como cada critério sem citação será verificado".

## Defeitos encontrados

Cada defeito exige um card antes do bloqueio. Sem acesso ao GitHub nesta máquina, o agente entrega título e texto prontos, Marlon cria o card e informa o número.

## Checks

**C1** - A conferência cobre todos os critérios de F01 a F11 e F13 (F12-06, F12-11)
Proof: `for id in $(grep -rhoE '^[0-9]+\. \*\*F(0[1-9]|1[013])-[0-9]{2}' .specs/features | grep -oE 'F[0-9]{2}-[0-9]{2}'); do grep -q "^| $id |" .specs/features/F12-rastreabilidade/auditoria.md || { echo "falta $id"; exit 1; }; done`

**C2** - O PR traz o roteiro de cada critério manual (F12-04)
Proof: `body=$(curl -sfL "https://api.github.com/repos/marlonbraga/sticky-notions/pulls?state=open&head=marlonbraga:$(git branch --show-current)") && for id in $(grep -oE '^\| F[0-9]{2}-[0-9]{2} \| manual' .specs/VERIFICACAO.md | grep -oE 'F[0-9]{2}-[0-9]{2}'); do echo "$body" | grep -q "$id" || { echo "falta $id"; exit 1; }; done`

## Handoff

**Settled mid-build:** none
**Dispatched:** none
**Walked:** none

# Renomear para Sticky Notions Specification

**Approved**: 2026-12-30 - user: "sim, aceito as três recomendações e aprovo tudo"

> Card [#3](https://github.com/marlonbraga/pontilhado/issues/3).

## Problem Statement

O produto passa a se chamar "Sticky Notions", e o nome "Pontilhado" está no app, no código, na instalação, no CI, na documentação e no GitHub.
O nome também identifica a pasta das notas, o programa instalado e a inicialização com o Windows. Sem uma migração, quem já usa a v1.0.0 abriria o novo app sem as próprias notas e ficaria com dois programas instalados.

**Restrições de negócio**: o risco de usar um nome que remete à marca Notion foi aceito no card. O README informa que o app não é oficial nem afiliado à Notion.

**Restrições técnicas**: a v1.0.0 já foi publicada e não contém `StickyNotions.exe`. Renomear o repositório e o GitHub Project depende de acesso autenticado ao GitHub.

## Goals

- [ ] O nome antigo só aparece nas exceções listadas em F13-03.
- [ ] Quem usa a v1.0.0 passa para o Sticky Notions com todas as notas e um só programa instalado.
- [ ] Os comandos de instalação do README funcionam depois da release.

## Out of Scope

| Feature | Reason |
| --- | --- |
| Manter o link direto para `Pontilhado.exe` da última release | Q9: a quebra foi aceita |
| Integração do app com o Notion | O card trata do nome; o app não acessa a rede (F09-09) |
| Mudar o ícone ou o visual | O card trata do nome; o papel continua pontilhado |

O que está fora do escopo do produto inteiro fica em [`.specs/README.md`](../../README.md).

## Must never

Proposto pelo agente e confirmado por Marlon (Q13).

| # | Must never | Criterion |
| --- | --- | --- |
| N1 | Perder ou sobrescrever notas na migração | F13-06, F13-07, F13-08, F13-09 |
| N2 | Remover o programa antigo antes de o novo estar instalado | F13-15 |

## External behavior

| Behavior relied on | Verified by | Evidence |
| --- | --- | --- |
| Depois de renomear o repositório, o GitHub redireciona os links e as operações do `git`, desde que o nome antigo não seja reutilizado | doc | https://docs.github.com/en/repositories/creating-and-managing-repositories/renaming-a-repository |
| `raw.githubusercontent.com` continua entregando arquivos pelo endereço antigo de um repositório que mudou de endereço | sandbox | 2026-12-30: `raw.githubusercontent.com/zeit/next.js/canary/package.json` respondeu 200; o repositório hoje é `vercel/next.js` |
| Baixar da última release um arquivo que ela não contém responde 404 | sandbox | 2026-12-30: `releases/latest/download/StickyNotions.exe` respondeu 404 e `Pontilhado.exe` respondeu 200 |

## Assumptions & Open Questions

| Assumption / decision | Chosen default | Rationale | Confirmed? |
| --- | --- | --- | --- |

**Open questions:** none - all resolved or logged above.

## Answers

- Q1 "Sticky Notions" nos textos e `StickyNotions` nos nomes técnicos?: "OK" - criteria F13-01, F13-02
- Q2 copiar as notas e manter a pasta antiga, ou mover?: "Mova e apague a pasta antiga" - criteria F13-05, F13-06
- Q3 se a migração falhar, avisar, não abrir com a lista vazia e tentar na próxima abertura?: "OK" - criteria F13-07, F13-08
- Q4 `-ApagarNotas` apaga também a pasta antiga?: "OK" - criteria F13-17
- Q5 o instalador fecha e remove o Pontilhado e mantém "Iniciar com o Windows"?: "OK" - criteria F13-14, F13-15, F13-16
- Q6 pedir para fechar o Pontilhado antes de migrar as notas?: "OK" - criteria F13-10
- Q7 `STICKYNOTIONS_DADOS`, com `PONTILHADO_DADOS` ainda aceita?: "OK" - criteria F13-11, F13-12
- Q8 entre o merge e a release, o instalador avisa e não altera nada, e o CI aceita só esse caso?: "OK" - criteria F13-18, F13-19
- Q9 aceitar que o link antigo do `Pontilhado.exe` quebre?: "aceitamos" - Out of Scope
- Q10 Marlon renomeia o repositório e o Project logo antes do merge?: "você não consegue fazer isso por mim?" - criteria F13-20, F13-21; o agente renomeia, com o `gh` instalado e autenticado por Marlon
- Q11 trocar o nome nas especificações F01 a F12, mantendo IDs, citações, a v1.0.0 e "pontilhado" como descrição do papel?: "OK" - criteria F13-03, F13-04
- Q12 desenvolver a F13 antes da F12?: "OK" - criteria F13-04; ordem a registrar no `tasks.md`
- Q13 "Must never" a) perder notas, b) remover o antigo antes do novo, c) o README sugerir vínculo com a Notion: "a) ok. b) ok. c) pode sugerir integração" - criteria F13-06, F13-15, F13-22; o item c saiu da lista, e o aviso pedido no card continua
- Q14 se as duas pastas têm notas, não mover, manter as duas e avisar onde estão as antigas?: "Sim.", substituída em 2026-12-30 por "mova tudo." - criteria F13-05, F13-09
- Q15 o novo app assume "Iniciar com o Windows" de quem usa sem instalar?: "Sim." - criteria F13-23
- Q16 abrir o Pontilhado com o Sticky Notions aberto mostra o gerenciador do Sticky Notions (critério novo)?: "D3) A." - criteria F13-25
- Q17 com os dois apps na mesma pasta de notas, pedir para fechar o Pontilhado antes de abrir?: "sim, aceito as três recomendações e aprovo tudo" - criteria F13-26
- Q18 o novo desinstalador remove também o Pontilhado instalado e mantém as notas?: "sim, aceito as três recomendações e aprovo tudo" - criteria F13-27

## User Stories

### P1: O produto tem um só nome ⭐ MVP

**User Story**: Como tech lead, quero o nome "Sticky Notions" em todo lugar, para que produto, código e documentação falem da mesma coisa.

**Acceptance Criteria**:

1. **F13-01** O app SHALL mostrar o nome "Sticky Notions" no gerenciador, na bandeja, nos avisos e no atalho do menu Iniciar.
2. **F13-02** A solução, os projetos, as pastas de código, os namespaces e o executável SHALL usar o nome `StickyNotions`.
3. **F13-03** O repositório SHALL conter o nome "Pontilhado" somente na migração e seus testes, nesta especificação, em citações de Marlon, em referências à v1.0.0 e na palavra "pontilhado" que descreve o papel.
4. **F13-04** WHEN as especificações F01 a F12 recebem o nome novo THEN seus IDs SHALL permanecer os mesmos.

**Independent Test**: procurar "pontilhado" no repositório; só aparecem as exceções de F13-03.

### P1: As notas acompanham o usuário ⭐ MVP

**User Story**: Como usuário do Pontilhado, quero abrir o Sticky Notions e encontrar todas as minhas notas.

**Acceptance Criteria**:

1. **F13-05** WHEN o app abre e há dados em `%APPDATA%\Pontilhado` THEN o app SHALL mover todos os arquivos para `%APPDATA%\StickyNotions` antes de mostrar os post-its.
2. **F13-06** WHEN todos os arquivos movidos estão na pasta nova com conteúdo idêntico ao original THEN o app SHALL apagar a pasta antiga, e SHALL NOT apagar nenhum original antes disso.
3. **F13-07** IF a migração falha THEN o app SHALL avisar o motivo e encerrar sem mostrar uma lista vazia, com todas as notas preservadas.
4. **F13-08** IF a migração anterior falhou ou foi interrompida THEN o app SHALL concluí-la na próxima abertura, sem notas faltando nem duplicadas.
5. **F13-09** IF as duas pastas têm notas THEN o app SHALL juntar todas na pasta nova; IF um mesmo arquivo existe nas duas com conteúdo diferente THEN o app SHALL manter as duas versões como post-its separados, sem sobrescrever nenhuma.
6. **F13-10** IF o Pontilhado está aberto quando há notas a migrar THEN o app SHALL pedir ao usuário que o feche e SHALL NOT mover nenhum arquivo enquanto ele estiver aberto.
7. **F13-11** WHERE `STICKYNOTIONS_DADOS` está definida o app SHALL usar essa pasta, mesmo que `PONTILHADO_DADOS` também esteja definida.
8. **F13-12** WHERE só `PONTILHADO_DADOS` está definida o app SHALL usar essa pasta.
9. **F13-13** WHERE uma das duas variáveis está definida o app SHALL NOT migrar nem apagar `%APPDATA%\Pontilhado`.
10. **F13-25** WHEN o usuário abre o Pontilhado e o Sticky Notions já está aberto THEN o Sticky Notions SHALL mostrar o gerenciador, e o Pontilhado SHALL encerrar sem criar arquivos.
11. **F13-26** IF o Pontilhado está aberto e os dois apps usam a mesma pasta de notas THEN o app SHALL pedir ao usuário que o feche e SHALL NOT abrir as notas enquanto ele estiver aberto.

**Independent Test**: abrir o app com notas só na pasta antiga; todas aparecem e a pasta antiga some. Repetir com uma falha no meio; nenhuma nota se perde.

### P1: O novo programa substitui o antigo ⭐ MVP

**User Story**: Como usuário do Pontilhado, quero rodar os comandos de instalação e ficar só com o Sticky Notions.

**Acceptance Criteria**:

1. **F13-14** WHEN o usuário roda `scripts/instalar.ps1` com o Pontilhado instalado THEN o script SHALL fechar o Pontilhado, instalar em `%LOCALAPPDATA%\Programs\StickyNotions` e remover o programa e o atalho antigos.
2. **F13-15** IF a instalação do Sticky Notions falha THEN o script SHALL manter o programa e o atalho do Pontilhado.
3. **F13-16** WHERE o Pontilhado iniciava com o Windows a instalação SHALL deixar o Sticky Notions iniciando com o Windows e remover a inicialização antiga.
4. **F13-23** WHEN o app é aberto sem instalação e existe a inicialização do Pontilhado THEN o app SHALL substituí-la pela sua.
5. **F13-17** WHEN o usuário roda `scripts/desinstalar.ps1 -ApagarNotas` THEN o script SHALL apagar as notas de `%APPDATA%\StickyNotions` e de `%APPDATA%\Pontilhado`.
6. **F13-27** WHEN o usuário roda `scripts/desinstalar.ps1` e o Pontilhado está instalado THEN o script SHALL remover também o programa, o atalho e a inicialização dele.

**Independent Test**: no CI, instalar a v1.0.0, rodar o novo instalador e conferir programa, atalho, inicialização e notas.

### P1: Publicação e GitHub ⭐ MVP

**User Story**: Como tech lead, quero que o repositório, a release e o README usem o nome novo sem deixar os usuários sem instalador.

**Acceptance Criteria**:

1. **F13-18** IF a última release não contém `StickyNotions.exe` THEN o instalador SHALL avisar que a nova versão ainda não foi publicada e encerrar sem alterar o que está instalado.
2. **F13-19** WHEN o CI testa a instalação com download THEN ele SHALL aceitar a falha somente no caso de F13-18.
3. **F13-24** WHEN uma tag `v*` é criada THEN o workflow SHALL gerar a release "Sticky Notions" com `StickyNotions.exe`, o zip com os scripts e o SHA-256.
4. **F13-20** WHEN o PR está pronto para o merge e Marlon autoriza THEN o repositório SHALL ser renomeado para `sticky-notions` e o GitHub Project para "Sticky Notions", antes do merge.
5. **F13-21** Os links do README e de `scripts/instalar.ps1` SHALL apontar para `marlonbraga/sticky-notions`.
6. **F13-22** O README SHALL informar que o Sticky Notions não é um produto oficial da Notion nem é afiliado a ela.

**Independent Test**: depois da release, rodar os comandos do README em um Windows sem o app e em outro com a v1.0.0.

## Sources

- Card [#3](https://github.com/marlonbraga/pontilhado/issues/3) - lista o que renomear, pede a migração, registra o risco aceito da marca e pede o aviso no README

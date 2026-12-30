# Renomear para Sticky Notions Design

**Spec**: `.specs/features/F13-renomear/spec.md`
**Status**: Approved
**Reviewed**: review.md

## Visão funcional

O nome muda em todo o repositório, sem mudar o que o app faz. O trabalho de verdade é a passagem de quem usa a v1.0.0: o instalador troca o programa, e o app, na primeira abertura, traz as notas. Quem usa o executável sem instalar passa pelo mesmo caminho dentro do app.

## Atributos de qualidade

| Atributo | Meta |
| --- | --- |
| Integridade | Em qualquer ponto de interrupção, cada nota existe inteira em pelo menos uma das pastas |
| Retomada | Rodar de novo a migração ou o instalador termina o que faltou, sem duplicar |
| Testabilidade | A migração é testada com pastas temporárias; nenhum teste local toca as notas, a instalação ou a inicialização reais |
| Manutenção | O nome antigo fica isolado em poucos arquivos e pode ser retirado de uma vez no futuro |

## C4

### Nível 1: contexto

```mermaid
C4Context
  title Sticky Notions: contexto
  Person(user, "Usuário", "Pode já usar o Pontilhado 1.0.0")
  System(app, "Sticky Notions", "Post-its no Windows")
  System_Ext(old, "Pontilhado 1.0.0", "Versão anterior, ainda no computador")
  System_Ext(github, "GitHub", "Repositório e releases")
  Rel(user, app, "Escreve post-its")
  Rel(app, old, "Assume as notas e a inicialização")
  Rel(user, github, "Baixa o instalador")
```

### Nível 2: contêineres

```mermaid
C4Container
  title Sticky Notions: contêineres
  Person(user, "Usuário", "")
  System_Boundary(pc, "Computador do usuário") {
    Container(scripts, "instalar.ps1 e desinstalar.ps1", "PowerShell 5.1", "Trocam e removem o programa")
    Container(exe, "StickyNotions.exe", "WPF, .NET 10", "O aplicativo")
    ContainerDb(data, "Pasta de dados nova", "JSON", "APPDATA/StickyNotions")
    ContainerDb(olddata, "Pasta de dados antiga", "JSON", "APPDATA/Pontilhado")
    Container(oldexe, "Pontilhado.exe", "WPF", "Versão 1.0.0")
  }
  System_Ext(release, "Release do GitHub", "Executável e SHA-256")
  Rel(user, scripts, "Roda")
  Rel(scripts, release, "Baixa e confere")
  Rel(scripts, exe, "Instala e abre")
  Rel(scripts, oldexe, "Fecha e remove")
  Rel(exe, olddata, "Move as notas")
  Rel(exe, data, "Lê e grava")
```

### Nível 3: componentes da passagem

```mermaid
C4Component
  title StickyNotions.exe: componentes da passagem
  Container_Boundary(desktop, "StickyNotions.Desktop") {
    Component(app, "App", "WPF", "Ordem de abertura")
    Component(takeover, "LegacyTakeover", "C#", "Espera o Pontilhado fechar e aciona a migração")
    Component(instance, "SingleInstance", "C#", "Sinal de instância única")
    Component(startup, "StartupRegistration", "C#", "Iniciar com o Windows")
  }
  Container_Boundary(infra, "StickyNotions.Infrastructure") {
    Component(dir, "DataDirectory", "C# puro", "Decide as pastas")
    Component(migration, "LegacyDataMigration", "C#", "Copia, confere e apaga")
    Component(store, "JsonNoteStore", "C#", "Lê e grava post-its")
  }
  Rel(app, takeover, "1. Assume")
  Rel(takeover, dir, "Consulta")
  Rel(takeover, instance, "Segura o sinal antigo")
  Rel(takeover, migration, "Executa")
  Rel(takeover, startup, "Transfere")
  Rel(app, store, "2. Carrega")
```

## Architecture Overview

```mermaid
flowchart TD
    A[App abre] --> B{Já há um Sticky Notions aberto?}
    B -- sim --> B1[Avisa a instância aberta e encerra]
    B -- não --> C{Sinal do Pontilhado está livre?}
    C -- sim --> D[Segura o sinal até encerrar]
    C -- não --> E{Há migração a fazer ou a pasta é a mesma?}
    E -- não --> K[Mantém o handle do sinal]
    K --> I
    E -- sim --> F[Pede para fechar o Pontilhado]
    F -- tentar de novo --> C
    F -- cancelar --> X[Encerra sem abrir as notas]
    D --> G{Há migração a fazer?}
    G -- sim --> H[Copia, confere, renomeia e apaga]
    H -- falhou --> X2[Avisa o motivo e encerra]
    H -- concluída --> L[Apaga pastas aposentadas]
    G -- não --> L
    L --> I[Transfere a inicialização]
    I --> J[Carrega e mostra os post-its]
```

## Decisões de Marlon

| # | Pergunta | Resposta |
| --- | --- | --- |
| D1 | Como mover as notas | "A": copiar, conferir e só então apagar |
| D2 | Como saber se o Pontilhado está aberto | "A": pelo sinal de instância única |
| D3 | Abrir o Pontilhado com o Sticky Notions aberto | "A": mostra o gerenciador do Sticky Notions (F13-25) |
| D4 | Teste da troca de programa | "A": v1.0.0 real, com SHA-256 fixo |
| D5 | Garantia de F13-03 | "A": teste permanente com lista de exceções |
| D6 | Modelo de ameaças pedido em `docs/agentes/refinement.md` | Dispensado neste card: "sim, aceito as três recomendações e aprovo tudo" |

Decisões do projeto: [AD-007](../../STATE.md) e [AD-008](../../STATE.md). AD-005 e AD-006 estão reservadas para a F12, ainda fora desta branch. AD-001 a AD-004 continuam válidas.

## Nomes

| Onde | De | Para |
| --- | --- | --- |
| Solução, projetos, pastas, namespaces, assemblies | `Pontilhado.*` | `StickyNotions.*` |
| Executável (`AssemblyName` do Desktop) e URIs `pack://` | `Pontilhado` | `StickyNotions` |
| Ícone | `Assets/pontilhado.ico` | `Assets/sticky-notions.ico`, mesma imagem |
| `Product`, títulos, bandeja, avisos, atalho | `Pontilhado` | `Sticky Notions` |
| Sinal de instância única e valor da chave `Run` | `Pontilhado` | `StickyNotions` |
| Pasta do programa e pasta de dados | `Pontilhado` | `StickyNotions` |
| Zip da release | `Pontilhado-<versão>-win-x64.zip` | `StickyNotions-<versão>-win-x64.zip` |

A troca é feita com `git mv`, em um commit sem mudança de comportamento além do nome.

## Code Reuse Analysis

| Component | Location | How to Use |
| --- | --- | --- |
| `SingleInstance(string name)` | `src/Pontilhado.Desktop/Shell/SingleInstance.cs` | Já aceita outro nome; uma segunda instância segura o sinal antigo |
| `NoteStoreException` | `src/Pontilhado.Application/NoteStoreException.cs` | Falha da migração, com a mensagem para o usuário |
| `NoteFile` | `src/Pontilhado.Infrastructure/NoteFile.cs` | Formato e versão, para dar outro ID a uma nota em conflito |
| `ArchitectureTests` | `tests/Pontilhado.Infrastructure.Tests/ArchitectureTests.cs` | Recebe os nomes novos e o teste do nome antigo |
| `Invoke-ComNovasTentativas` | `scripts/instalar.ps1`, `scripts/desinstalar.ps1` | Remoção de arquivos que o Windows ainda segura |

### Integration Points

| System | Integration Method |
| --- | --- |
| Pontilhado 1.0.0 | Evento `Local\Pontilhado`: quem o encontra criado avisa e encerra (`App.xaml.cs`, `OnStartup`) |
| Chave `Run` do usuário | Valor `Pontilhado` lido e removido; valor `StickyNotions` criado |
| GitHub Releases | `releases/latest/download/` do repositório novo |

## Components

### DataDirectory

- **Purpose**: decidir a pasta em uso e se há migração.
- **Location**: `src/StickyNotions.Infrastructure/DataDirectory.cs`; os nomes antigos ficam em `LegacyNames.cs`, no mesmo projeto.
- **Interfaces**: `Resolve(Func<string, string?> variable, string appData): DataLocations`, em que `DataLocations(Root, Notes, LegacyRoot, SharesFolderWithLegacy)`; `LegacyRoot` é nulo quando não se deve migrar. `Current` aplica `Resolve` ao ambiente real.
- **Regra**: `STICKYNOTIONS_DADOS`, depois `PONTILHADO_DADOS`, depois `%APPDATA%\StickyNotions`. Variável vazia conta como não definida. Com qualquer uma definida, `LegacyRoot` é nulo. `SharesFolderWithLegacy` compara a pasta em uso com a que o Pontilhado usaria (`PONTILHADO_DADOS` ou `%APPDATA%\Pontilhado`), por caminho completo, sem diferenciar maiúsculas e sem a barra final.

### LegacyDataMigration

- **Purpose**: mover a pasta antiga para a nova sem perder nada (AD-007).
- **Location**: `src/StickyNotions.Infrastructure/LegacyDataMigration.cs`
- **Interfaces**: construtor `(string legacyRoot, string root)`; `IsPending: bool`; `Run(): void`, que lança `NoteStoreException`; `CleanUp(): void`, que não lança.
- **Pastas de trabalho**, com o mesmo `<guid>` em cada tentativa: a preparação `%APPDATA%\StickyNotions\.migracao-<guid>` e a aposentada `%APPDATA%\Pontilhado.migrado-<guid>`.
- **Ordem de `Run`**:
  1. Copiar todos os arquivos da pasta antiga, em qualquer nível, para uma preparação nova, descarregar no disco, reler e comparar byte a byte.
  2. Renomear a pasta antiga para a aposentada. A partir daqui a migração está confirmada, e antes disso nada mudou para quem voltar ao Pontilhado.
  3. Entregar cada arquivo da preparação no destino: se o destino não existe, mover sem sobrescrever; se é idêntico, descartar o preparado; se é diferente, usar as regras de conflito.
  4. Conferir cada destino com o original na aposentada e apagar a preparação.
  5. `CleanUp`: apagar a aposentada.
- **Retomada, pelo que há no disco**:

| Preparação | Aposentada com o mesmo guid | Ação |
| --- | --- | --- |
| existe | não existe | Tentativa não confirmada: descartar a preparação e recomeçar do passo 1 |
| existe | existe | Continuar do passo 3 |
| não existe | existe | Entrega já conferida: só `CleanUp` |

- `IsPending` é verdadeiro se a pasta antiga existe ou se há aposentada com preparação. Uma migração confirmada é terminada antes de começar outra.
- `CleanUp` só apaga aposentadas sem preparação. Se falhar, a próxima abertura tenta de novo.
- **Conflito em `notas\*.json`**: a nota antiga recebe um ID novo, calculado do SHA-256 do conteúdo dela, e é gravada como `<id novo>.json`, com só o campo `id` trocado. O ID calculado é sempre o mesmo, então uma retomada reconhece a cópia já feita.
- **Conflito em outro arquivo, ou em nota ilegível ou de versão mais nova**: o arquivo é copiado sem alteração como `<nome>.pontilhado-<8 dígitos do SHA-256><extensão>`.
- **Dependencies**: só `System.IO`, `System.Text.Json` e `System.Security.Cryptography`.

### LegacyTakeover

- **Purpose**: executar a passagem antes de qualquer nota ser carregada.
- **Location**: `src/StickyNotions.Desktop/Shell/LegacyTakeover.cs`
- **Interfaces**: construtor `(string signalName, DataLocations locations, StartupRegistration startup, Func<bool> askToClose)`; `Run(): bool`, falso quando o usuário cancela; `OnSignal(Action)`; `Dispose()`.
- **Regras**:
  - Tenta criar o sinal antigo. Se ele já existe, fecha o próprio handle antes de perguntar, porque um handle aberto manteria o sinal vivo depois que o Pontilhado saísse. Cada nova tentativa cria o sinal outra vez.
  - Só pergunta se há migração pendente ou `SharesFolderWithLegacy`. Fora desses casos, mantém o handle do sinal existente e segue: quando o Pontilhado fechar, o sinal continua vivo, e uma nova abertura dele já o encontra criado.
  - O handle fica com o app até ele encerrar, e `OnSignal` abre o gerenciador. Enquanto os dois apps estão abertos, abrir o Pontilhado outra vez mostra o gerenciador de um dos dois.
  - Com `LegacyRoot` não nulo, chama `CleanUp` em toda abertura, mesmo sem migração pendente.
- **Reuses**: `SingleInstance`.

### StartupRegistration

- **Purpose**: ligar, desligar e transferir "Iniciar com o Windows".
- **Location**: `src/StickyNotions.Desktop/Shell/StartupRegistration.cs`
- **Interfaces**: passa de classe estática a instância que recebe a chave base, para os testes usarem uma chave própria; `IsEnabled`, `SetEnabled(bool)` e `TakeOver(string legacyName)`.
- **Regra de `TakeOver`**: se o valor antigo existe, grava o novo apontando para o executável atual e só depois apaga o antigo. O Gerenciador de Tarefas guarda à parte, em `Explorer\StartupApproved\Run`, os programas que o usuário desativou; esse valor é copiado sem interpretação para o nome novo, para não reativar o que estava desativado.
- **Relação com a F12**: o design da F12 previa essa mesma mudança de estática para instância; a F13 a faz primeiro.

### App

- **Location**: `src/StickyNotions.Desktop/App.xaml.cs`
- **Mudança**: depois da própria instância única e antes de criar `JsonNoteStore`, chama `LegacyTakeover.Run()`. Falso encerra; `NoteStoreException` mostra o motivo e encerra. O diálogo tem "Repetir" e "Cancelar".

### instalar.ps1

- **Ordem**:
  1. Obter o executável: ao lado, em `artifacts\publish` ou por download.
  2. No download, baixar primeiro `SHA256SUMS.txt`. Se ele existe e não lista `StickyNotions.exe`, encerrar com "A nova versão ainda não foi publicada" e **código de saída 3**, antes de qualquer alteração. Se ele não existe, é erro de endereço ou de rede, com código 1. Depois, baixar o executável e conferir o SHA-256 como hoje.
  3. Fechar o Sticky Notions instalado, se aberto; copiar para `StickyNotions.exe.novo` e substituir o executável; criar o atalho.
  4. Conferir que o SHA-256 do programa instalado é o do arquivo de origem.
  5. Só então fechar o Pontilhado instalado, transferir a inicialização, apagar o atalho e a pasta antigos. A transferência segue a regra de `TakeOver`: gravar o valor novo, copiar o de `StartupApproved\Run` e só então apagar os antigos.
  6. Abrir o app, que migra as notas.
- **Parâmetro novo**: `-Origem`, com o endereço da release, por padrão o da última. Serve para o CI apontar para a v1.0.0, que nunca terá `StickyNotions.exe`.
- **Se o passo 5 falhar**: o novo já está instalado; o script avisa, e rodar de novo termina a remoção.

### desinstalar.ps1

- Remove programa, atalho e inicialização dos dois nomes. Sem `-ApagarNotas`, informa a pasta em que as notas ficaram. Com ele, apaga `StickyNotions`, `Pontilhado` e `Pontilhado.migrado-*` em `%APPDATA%`.

### empacotar.ps1

- **Purpose**: gerar os arquivos da release, para o CI provar F13-24 sem criar uma tag.
- **Location**: `scripts/empacotar.ps1`, com o que hoje está no passo "Gerar pacote" de `release.yml`.
- **Interfaces**: `-Versao <x.y.z>`; produz `StickyNotions.exe`, o zip e `SHA256SUMS.txt`. É chamado por `release.yml` e `ci.yml`.

### instalacao.ps1 (teste)

- **Purpose**: provar a instalação, a troca e a remoção no Windows do CI.
- **Location**: `tests/instalacao.ps1`
- **Interfaces**: `-Cenario <nome>`; cada cenário é um passo do `ci.yml` com os IDs no nome.
- **Regra**: recusa rodar se `GITHUB_ACTIONS` não for `true`, porque mexe na instalação e nas notas reais.
- **Instalação com download (F13-19)**: aceita só dois resultados: código 0 com o app aberto e respondendo, se o `SHA256SUMS.txt` da última release lista `StickyNotions.exe`; ou código 3 com nada alterado, se não lista. Enquanto o repositório tem o nome antigo, o cenário passa `-Origem` com `$env:GITHUB_REPOSITORY`; depois de renomeado, usa o endereço padrão, como no README.
- **Caso fixo de F13-18**: `-Origem` na v1.0.0 deve sempre dar código 3.
- **v1.0.0**: o zip oficial, com o programa e o instalador originais, baixado de `releases/download/v1.0.0/` no endereço antigo, que funciona antes e depois de renomear o repositório, e conferido com o SHA-256 `3e697848614bec46fc287ea3bf1c8426da842ac59a445a70c957aba1f10412ae`.

## Renomear o repositório e o Project

Feito com `gh`, com autorização de Marlon na hora, quando o PR estiver aprovado e verde. Depois: atualizar o `origin` das cópias locais, rodar o CI de novo e só então Marlon faz o merge. Se o merge não acontecer, os links antigos continuam funcionando por redirecionamento.

## Error Handling

- Erros de arquivo e de permissão na migração viram `NoteStoreException` com a pasta e o motivo. A pasta antiga não é tocada antes do passo 2 de `Run`.
- Falha ao transferir a inicialização não impede a abertura: as notas têm prioridade, e a próxima abertura tenta de novo.

## Must never

| # | Mechanism |
| --- | --- |
| N1 | `LegacyDataMigration` nunca grava sobre um destino existente, só renomeia a pasta antiga com uma cópia completa já conferida e só a apaga depois de conferir os destinos; o sinal antigo impede que o Pontilhado grave durante a migração ou na mesma pasta |
| N2 | `instalar.ps1` só toca no Pontilhado no passo 5, depois de conferir o SHA-256 do programa novo já instalado |

## Risks & Concerns

| Concern | Location (file:line) | Impact | Mitigation |
| --- | --- | --- | --- |
| Apagar as notas do usuário | `LegacyDataMigration`, passo 5 | Perda sem volta | Conferência byte a byte antes; testes para cada ponto de interrupção |
| Outro programa segura a pasta antiga, como um terminal aberto nela | `LegacyDataMigration`, passo 2 | O app não abre | A mensagem diz qual pasta liberar; nada se perde, e a próxima tentativa conclui |
| `Stop-Process` encerra o Pontilhado sem gravar o pendente | `scripts/instalar.ps1:75` | Perder o que foi digitado no último instante | Mantida a espera de 1 segundo, maior que o meio segundo de F09-02; digitar durante a instalação continua fora da garantia, como hoje |
| Todo arquivo muda de lugar | `src/`, `tests/` | Conflito com a F12 | A F12 só começa o código com a F13 na `main` |
| A especificação da F12 muda nas duas branches | `.specs/features/F12-rastreabilidade/spec.md` | Conflito de merge | A F13 troca só os dois links do card |
| Links novos não existem até renomear o repositório | `README.md`, `scripts/instalar.ps1` | Instalação do README falha | O repositório é renomeado antes do merge (F13-20) |
| Entre o merge e a release, o README não instala | `scripts/instalar.ps1` | Usuário novo sem instalador | Aviso claro de F13-18; Marlon publica logo depois |

## Testes de arquitetura

- Os três testes de `ArchitectureTests` passam a usar `StickyNotions.*`.
- Novo: o nome antigo só aparece onde é permitido (F13-03). O teste percorre os arquivos de texto e os caminhos do repositório, fora de `.git`, `bin`, `obj` e `artifacts`, sem diferenciar maiúsculas. As exceções ficam em `tests/StickyNotions.Infrastructure.Tests/nome-antigo.txt`, uma por linha: caminho, tabulação, quantidade de linhas com o nome, tabulação, motivo. Quantidade diferente da registrada também falha.
- Novo: só os assemblies `StickyNotions.*` existem na solução (F13-02).

## Tech Decisions (only non-obvious ones)

| Decision | Choice | Rationale |
| --- | --- | --- |
| Quem migra as notas | O app, não o instalador | Vale também para quem usa sem instalar, e é testável em C# |
| Quem transfere a inicialização | O instalador e o app | Com `-NaoAbrir`, o app não roda, e o valor antigo apontaria para um programa removido |
| Comparar conteúdo ou data em um conflito | Conteúdo, sem escolher vencedor | N1: nenhuma versão é descartada |

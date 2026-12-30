# pontilhado: fluxo de trabalho dos agentes

App Windows. Quadro no GitHub Projects. Marlon é o tech lead e PO, e aprova as passagens indicadas abaixo.

## Regras gerais

- Antes de agir, identifique a coluna do card e siga somente a etapa correspondente.
- Uma etapa por vez.
- Specification → Refinement e Refinement → Development exigem aprovação: mostre os entregáveis e **pare**.
- Development → Testing → Done não exigem aprovação: cumpridas as condições da etapa, mova o card e siga.
- Se travar, marque o card (Waiting, Blocked ou Impediment) e diga o que falta.
- A skill base é `tlc-spec-driven`. Onde os caminhos da skill divergirem dos deste arquivo, valem os deste arquivo.
- Especificações seguem o formato da skill, em `.specs/features/FNN-nome/` (`spec.md`, `design.md`, `tasks.md`). Leia `.specs/README.md`. A visão da arquitetura fica em `docs/arquitetura.md` e as decisões (ADRs) em `.specs/STATE.md`. Tudo é versionado.
- Para mudar um comportamento: altere primeiro a especificação, depois o teste, depois o código.
- Na `main` só se entra por PR, com o check `Compilar e testar` aprovado.
- Nenhuma fase do tlc pode ser pulada por a feature parecer pequena.
- Se faltar uma skill citada aqui, avise. Não a substitua em silêncio.
- CI é o conjunto de verificações automáticas do PR no GitHub Actions (`.github/workflows/ci.yml`: formatação, build, testes, publicação e instalação). O SonarQube ainda não faz parte dele. "CI verde" significa que todas passaram. Se não houver CI configurado, avise e não o considere verde.

Colunas: Backlog → Specification → Refinement → Development → Testing → Done → Released

## Backlog

Não trabalhe em cards desta coluna.

## Specification

Skill: `tlc-spec-driven`, fase Specify.

- Construa a especificação junto com Marlon, perguntando o que estiver ambíguo.
- Registre o contexto de negócio: problema a resolver, restrições técnicas e restrições de negócio.
- Escreva os critérios de aceite: comportamento observável, cada um com um ID, sem dizer como implementar.
- Não proponha arquitetura nem escreva código.

Entrega: `.specs/features/FNN-nome/spec.md`, no modelo da skill, com critérios `FNN-NN` em EARS, validado pelo `validate_spec.py`, e a linha correspondente em `.specs/README.md`. A linha `**Approved**` só é escrita com as palavras de Marlon.

## Refinement

Skills: `tlc-spec-driven`, fases Design e Tasks (ambas obrigatórias).

Discuta as alternativas com Marlon antes de decidir. O `design.md` deve conter:

- visão funcional;
- atributos de qualidade;
- notas de risco;
- C4 em Mermaid, no mínimo níveis 1 a 3;
- links para os ADRs (`AD-NNN` em `.specs/STATE.md`) e, se houver, para os mockups.

Defina os testes que garantem cada critério de aceite (ID do critério, tipo de teste, cenário) e registre no `tasks.md`. Defina também os testes de arquitetura, a partir dos existentes em `tests/Pontilhado.Infrastructure.Tests/ArchitectureTests.cs`.

Se um critério precisar mudar ou surgir um novo, atualize o `spec.md` e peça a aprovação de Marlon.

Apoio:

- ADRs: registre as decisões de projeto como `AD-NNN` na seção `## Decisions` de `.specs/STATE.md`, no formato da skill. Decisões que só afetam a feature ficam no `design.md`. Não apague decisão antiga: marque como `superseded by AD-NNN`. Não use `adr-setup`, para não criar um segundo registro.
- `threat-model`: criar na primeira vez; atualizar quando surgir dado, integração ou acesso novo.
- `Archify`: só para visualizar. A fonte oficial do C4 é o Mermaid do `design.md`.
- Mockups: `Impeccable` se a interface for web. Mockups do Claude Design são feitos fora do Claude Code; peça o link a Marlon.

Entrega: `design.md`, `tasks.md` com o plano de testes e as decisões em `.specs/STATE.md`. Não escreva código de produção.

## Development

Skill: `tlc-spec-driven`, fase Execute.

- Trabalhe em um git worktree próprio, com uma branch por card.
- Escreva o código e os testes planejados no Refinement, inclusive os de arquitetura.
- Cite o ID do critério nos testes e commits (ex.: `F05-12`).
- Faça commits pequenos. **Nunca** altere a `main` diretamente.
- Abra um PR. Ele precisa passar no CI.
- Não faça o merge. Marlon aprova o PR depois do teste manual.
- Se a implementação exigir mudar a spec ou uma decisão, pare e volte ao Refinement.

Apoio, só quando houver o problema: `dotnet-diag` (desempenho e diagnóstico) e `dotnet-msbuild` (build).

Entrega: PR ligado ao card. Com o CI verde, mova o card para Testing.

## Testing

Skill: `tlc-spec-driven`, fase Verify.

- Confira cada critério de aceite e relate o resultado com evidência.
- Liste o que Marlon precisa testar manualmente, passo a passo.
- Não declare aprovado o que não foi executado.

Se algo falhar, volte o card para Development e corrija. Após 3 ciclos sem sucesso, marque Blocked e avise Marlon.

Entrega: relatório de verificação no PR, com o roteiro de teste manual. Com tudo passando, mova o card para Done.

## Done

Card verificado pelo agente e com CI verde. O teste manual é critério de Marlon para aprovar o PR. O merge não é automático: o agente nunca o faz.

## Released

Só com pedido explícito de Marlon.

1. Confirme que os PRs da release foram aprovados por Marlon e receberam merge.
2. Rode o `security-audit`. Pare se houver achado grave.
3. Proponha o número da versão e as notas da release.
4. Após a aprovação, crie a release no GitHub com uma tag `v*`. O `.github/workflows/release.yml` testa e anexa o executável, o pacote e os hashes. Confira se o workflow passou.

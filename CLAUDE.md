# sticky-notions: fluxo de trabalho dos agentes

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

## Antes de agir, leia o arquivo da etapa

Identifique a coluna do card e leia **somente** o arquivo dela. Não leia os demais.

| Coluna do card | O que fazer |
|---|---|
| Backlog | Não trabalhe no card. |
| Specification | Leia `docs/agentes/specification.md` |
| Refinement | Leia `docs/agentes/refinement.md` |
| Development | Leia `docs/agentes/development.md` |
| Testing | Leia `docs/agentes/testing.md` |
| Done | Card verificado pelo agente e com CI verde. O teste manual é critério de Marlon para aprovar o PR. O merge não é automático: o agente nunca o faz. |
| Released | Só com pedido explícito de Marlon: leia `docs/agentes/release.md` |

Quando o card mudar de coluna, leia o arquivo da nova etapa antes de continuar.

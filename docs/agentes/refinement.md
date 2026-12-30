# Etapa: Refinement

Skills: `tlc-spec-driven`, fases Design e Tasks (ambas obrigatórias).

Discuta as alternativas com Marlon antes de decidir. O `design.md` deve conter:

- visão funcional;
- atributos de qualidade;
- notas de risco;
- C4 em Mermaid, no mínimo níveis 1 a 3;
- links para os ADRs (`AD-NNN` em `.specs/STATE.md`) e, se houver, para os mockups.

Defina os testes que garantem cada critério de aceite (ID do critério, tipo de teste, cenário) e registre no `tasks.md`. Defina também os testes de arquitetura, a partir dos existentes em `tests/StickyNotions.Infrastructure.Tests/ArchitectureTests.cs`.

Se um critério precisar mudar ou surgir um novo, atualize o `spec.md` e peça a aprovação de Marlon.

Apoio:

- ADRs: registre as decisões de projeto como `AD-NNN` na seção `## Decisions` de `.specs/STATE.md`, no formato da skill. Decisões que só afetam a feature ficam no `design.md`. Não apague decisão antiga: marque como `superseded by AD-NNN`. Não use `adr-setup`, para não criar um segundo registro.
- `threat-model`: criar na primeira vez; atualizar quando surgir dado, integração ou acesso novo.
- `Archify`: só para visualizar. A fonte oficial do C4 é o Mermaid do `design.md`.
- Mockups: `Impeccable` se a interface for web. Mockups do Claude Design são feitos fora do Claude Code; peça o link a Marlon.

Entrega: `design.md`, `tasks.md` com o plano de testes e as decisões em `.specs/STATE.md`. Não escreva código de produção.

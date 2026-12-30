# Etapa: Development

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

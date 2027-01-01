# Critérios sem prova automatizada

Todo critério de aceite é citado no nome de um teste ou de um passo do CI. As exceções ficam nesta tabela, lida por `tests/StickyNotions.Traceability.Tests` (AD-005).

- `manual`: não dá para automatizar. A terceira coluna traz o motivo; o passo a passo fica no PR.
- `bloqueado`: um defeito conhecido impede o critério. A terceira coluna traz o card, como `#12`, ou `#12, roteiro manual` quando nenhum teste reproduz o defeito.

| Critério | Situação | Motivo ou card |
| --- | --- | --- |

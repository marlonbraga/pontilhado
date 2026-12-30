# Rastreabilidade entre critérios e testes Specification

**Approved**: 2026-12-30 - user: "Eu aprovo"

> Primeira aprovação em 2026-12-30 ("Aprovo"). Reaprovada com as mudanças de Q15, Q17 e Q18.

> Card [#4](https://github.com/marlonbraga/sticky-notions/issues/4).

## Problem Statement

Em 2026-12-30, 42 dos 132 critérios de aceite não eram citados por nenhum teste, e ninguém havia conferido se os outros 90 são de fato provados pelos testes que os citam.
Sem isso, um comportamento especificado pode quebrar sem que o CI perceba, e nada impede que novos critérios entrem sem teste.

**Restrições de negócio**: o card trata de testes e verificação; não muda o comportamento do app. Defeitos encontrados viram cards próprios.

**Restrições técnicas**: a verificação faz parte do check `Compilar e testar`, no Windows do GitHub Actions. Parte dos critérios depende do shell do Windows (bandeja, fim da sessão, SmartScreen) e pode não ser automatizável.

## Goals

- [ ] Todos os critérios de F01 a F13 têm teste automatizado, roteiro manual justificado ou bloqueio com card aberto.
- [ ] Os 90 critérios de F01 a F11 já citados e os da F13 foram conferidos, um a um, contra o teste que os cita.
- [ ] O CI recusa critério sem verificação e citação de ID inexistente.

## Out of Scope

| Feature | Reason |
| --- | --- |
| Corrigir defeitos do app revelados pelos testes | Q6: cada defeito vira outro card |
| Medir cobertura de linhas ou adotar o SonarQube | É o card #5 |

O que está fora do escopo do produto inteiro fica em [`.specs/README.md`](../../README.md).

## Must never

Proposto pelo agente e confirmado por Marlon (Q13).

| # | Must never | Criterion |
| --- | --- | --- |
| N1 | O CI ficar verde com um critério sem verificação declarada | F12-01 |
| N2 | Um defeito conhecido ficar escondido por um teste removido ou enfraquecido | F12-07 |
| N3 | Os testes automatizados lerem ou alterarem as notas reais de quem os executa | F12-09 |

## External behavior

| Behavior relied on | Verified by | Evidence |
| --- | --- | --- |
| Um passo que termina com erro reprova o job do GitHub Actions | doc | https://docs.github.com/en/actions/how-tos/create-and-publish-actions/set-exit-codes |

## Assumptions & Open Questions

| Assumption / decision | Chosen default | Rationale | Confirmed? |
| --- | --- | --- | --- |

**Open questions:** none - all resolved or logged above.

## Answers

- Q1 escopo: "criar testes ausentes" - criteria F12-05
- Q2 o que não dá para automatizar: "Quando não der para automatizar, aceitar roteiro manual" - criteria F12-03
- Q3 prevenção: "o CI deve falhar quando não houver citação" - criteria F12-01
- Q4 formato, F12 ou exceção para tarefas técnicas: "sem exceção" - Assumptions: nenhuma; o card é a F12 e segue todas as fases (criteria F12-01 em diante)
- Q5 critério só com roteiro manual passa no CI?: "Sim." - criteria F12-03
- Q6 defeitos encontrados, corrigir aqui ou abrir outro card?: "Abra outro. O critério deve ser bloqueado." - criteria F12-07, Out of Scope
- Q7 onde fica o roteiro manual: "fica no PR" - criteria F12-04
- Q8 o CI falha com ID inexistente?: "Sim" - criteria F12-02
- Q9 marca "manual" com o motivo no repositório e passo a passo no PR?: "OK" - criteria F12-03, F12-04
- Q10 um critério bloqueado reprova o CI?: "Não reprova" - criteria F12-08, F12-10
- Q11 um passo do CI que cita o ID vale como prova?: "Sim" - criteria F12-01, F12-02, F12-05
- Q12 a prova precisa executar a ação descrita no critério?: "OK" - criteria F12-11
- Q13 "Must never" N1, N2 e N3: "a)OK, b)OK, c)OK" - criteria F12-01, F12-07, F12-09
- Q14 conferir só os 42 ou também os 90 já citados?: "confira também se os testes realmente provam o que o critério diz" - criteria F12-06
- Q15 F12-04 vale só para o PR que marca um critério como manual ou altera essa marca? (mudança posterior à aprovação): "OK" - criteria F12-04
- Q16 desenvolver a F13 antes da F12?: "f13 antes da F12 ->. ok" - Assumptions: nenhuma; é a ordem dos cards, registrada em design.md
- Q17 a F12 confere também os critérios da F13? (mudança posterior à aprovação): "ok" - criteria F12-05, F12-06
- Q18 um passo do `release.yml` vale como prova de F11-04, mostrado à parte no relatório? (mudança posterior à aprovação): "Sim, um passo do release.yml pode valer como prova desse critério." - criteria F12-01, F12-08

## User Stories

### P1: O CI garante a rastreabilidade ⭐ MVP

**User Story**: Como tech lead, quero que o CI recuse critérios sem verificação, para confiar que a especificação e os testes andam juntos.

**Acceptance Criteria**:

1. **F12-01** IF um critério de `.specs/features/` não é citado por um teste nem por um passo do `ci.yml` ou do `release.yml` e não tem marca de roteiro manual nem de bloqueio THEN o CI SHALL falhar e listar o ID.
2. **F12-02** IF um teste, um passo do CI ou uma marca cita um ID que não existe em nenhuma especificação THEN o CI SHALL falhar e mostrar o ID e o arquivo.
3. **F12-03** WHERE um critério é verificado por roteiro manual o CI SHALL aceitá-lo somente se a marca "manual" e o motivo de não ser automatizado estiverem registrados no repositório.
4. **F12-10** WHERE um critério está bloqueado o CI SHALL aceitá-lo somente se a marca tiver o número do card do defeito.
5. **F12-08** WHEN a verificação termina THEN o CI SHALL mostrar quantos critérios são automatizados, manuais e bloqueados, com o ID e o motivo de cada manual, o ID e o card de cada bloqueado e, à parte, o ID dos critérios provados somente na Release.

**Independent Test**: retirar a citação de um critério e citar um ID inexistente; o CI falha nos dois casos e mostra os IDs.

### P1: Os critérios existentes são provados

**User Story**: Como tech lead, quero que cada critério tenha uma prova real, para que uma quebra de comportamento seja percebida.

**Acceptance Criteria**:

1. **F12-05** WHERE um critério de F01 a F11 ou F13 não tem prova e pode ser automatizado o repositório SHALL conter um teste ou passo do CI que cite o ID e prove o critério.
2. **F12-06** IF um teste ou passo do CI cita um critério de F01 a F11 ou F13 e não prova o que ele diz THEN ele SHALL ser completado ou substituído até prová-lo.
3. **F12-11** O teste ou passo do CI que cita um critério SHALL executar a ação descrita nele, quando houver uma, e conferir o resultado descrito.
4. **F12-04** WHEN um PR marca um critério como manual ou altera essa marca THEN o PR SHALL conter o passo a passo e o resultado esperado, com o ID do critério.
5. **F12-07** IF um teste revela um defeito no app THEN o critério SHALL ser marcado como bloqueado com o número do card do defeito, e o teste SHALL NOT ser removido nem enfraquecido para passar.
6. **F12-09** WHILE os testes automatizados rodam eles SHALL NOT ler nem alterar as notas reais do usuário.

**Independent Test**: relatório no PR com os 132 critérios de F01 a F11 e os da F13, cada um com o teste, o roteiro ou o card do defeito.

## Sources

- Card [#4](https://github.com/marlonbraga/sticky-notions/issues/4) - só tem título; o escopo vem das respostas acima

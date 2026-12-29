# F09: Persistência local

Como usuário, quero que nada do que escrevi se perca e que tudo fique no meu computador.

## Critérios de aceite

| Id | Critério |
|---|---|
| F09-01 | Cada post-it é um arquivo JSON legível em `%APPDATA%\Pontilhado\notas\<id>.json`. Não há banco de dados. |
| F09-02 | Alterações são salvas automaticamente meio segundo depois da última mudança e, no máximo, a cada cinco segundos durante digitação contínua. |
| F09-03 | Ao sair, ou quando o Windows encerra a sessão, o que estiver pendente é salvo antes do fim. |
| F09-04 | A gravação é atômica: escreve em um arquivo temporário e só então substitui o original. Uma queda de energia não deixa um post-it pela metade. |
| F09-05 | Um arquivo corrompido não impede o aplicativo de abrir. Ele é renomeado para `.corrompido` e os demais são carregados. |
| F09-06 | Se a gravação falhar (disco cheio, sem permissão), o usuário é avisado e a gravação é tentada de novo. |
| F09-07 | O arquivo registra a versão do formato, para permitir evolução. Um arquivo de versão mais nova é ignorado e preservado intacto. |
| F09-08 | A variável de ambiente `PONTILHADO_DADOS` troca a pasta de dados (útil para testes e uso portátil). |
| F09-09 | O aplicativo não acessa a rede. |

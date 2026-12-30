# Especificações do Sticky Notions

Este diretório descreve **o que** o aplicativo faz e é a referência para aceitar ou recusar uma mudança. Segue o formato da skill `tlc-spec-driven`.
O **como** está em [`../docs/arquitetura.md`](../docs/arquitetura.md). As decisões e os motivos estão em [`STATE.md`](STATE.md).

## Como ler

- Cada funcionalidade tem uma pasta própria: `features/FNN-nome/spec.md`.
- Cada critério de aceite começa com um identificador estável, como `F05-12`, e usa a notação EARS (`WHEN`, `WHILE`, `WHERE`, `IF … THEN`, `SHALL`). Testes, commits e issues citam o ID.
- IDs nunca são renumerados nem reaproveitados. A próxima funcionalidade é a `F14`.
- Os títulos das seções ficam em inglês porque o validador da skill os exige; o conteúdo é em português.
- Antes de pedir aprovação: `python3 <pasta-da-skill>/scripts/validate_spec.py FNN-nome --root .`
- Para mudar um comportamento: altere primeiro a especificação, depois o teste, depois o código.

## Visão do produto

Post-its virtuais que flutuam sobre a tela do Windows 11, com aparência minimalista (papel creme pontilhado) e um editor
que responde aos mesmos atalhos de formatação do Notion. O aplicativo é local, independente e não exige conta, servidor, banco de dados nem Docker.

## Funcionalidades

| Id | Funcionalidade | Origem |
|---|---|---|
| [F01](features/F01-ciclo-de-vida/spec.md) | Criar, editar, esconder e excluir post-its | Pedido |
| [F02](features/F02-janela/spec.md) | Janela flutuante: arrastar, redimensionar, manter no topo | Pedido (redimensionar e topo são complementos) |
| [F03](features/F03-aparencia/spec.md) | Fundo pontilhado e cores | Pedido |
| [F04](features/F04-tags/spec.md) | Tags | Pedido |
| [F05](features/F05-escrita-notion/spec.md) | Escrita no estilo Notion: blocos, Markdown e setas | Pedido |
| [F06](features/F06-teclado-e-menu-barra/spec.md) | Atalhos de teclado e menu `/` | Pedido |
| [F07](features/F07-menu-de-formatacao/spec.md) | Menu de formatação no botão direito | Pedido |
| [F08](features/F08-gerenciador/spec.md) | Tela para gerenciar todos os post-its | Pedido |
| [F09](features/F09-persistencia/spec.md) | Persistência local em arquivos | Pedido |
| [F10](features/F10-bandeja/spec.md) | Ícone na bandeja e instância única | Complemento: sem ele não há como reabrir post-its escondidos |
| [F11](features/F11-instalacao/spec.md) | Instalação e distribuição | Pedido |
| [F12](features/F12-rastreabilidade/spec.md) | Rastreabilidade entre critérios e testes | Card #4 |
| [F13](features/F13-renomear/spec.md) | Renomear para Sticky Notions | Card #3 |

## Acompanhamento

Os testes citam o critério que cobrem (procure por `F05-12`, por exemplo).

| Funcionalidade | Código | Testes automatizados | Falta conferir em um Windows 11 real |
|---|---|---|---|
| F01 | Pronto | Sim | |
| F02 | Pronto | Sim, exceto arrastar e redimensionar | Cantos arredondados; arrastar ao topo não maximiza; monitores com escalas diferentes |
| F03 | Pronto | Sim | |
| F04 | Pronto | Sim | |
| F05 | Pronto | Sim | |
| F06 | Pronto | Sim | `Ctrl+Shift+0`; copiar e colar com outros programas |
| F07 | Pronto | Parcial | |
| F08 | Pronto | Sim | |
| F09 | Pronto | Sim, exceto o fim da sessão do Windows | Desligar o computador logo depois de digitar |
| F10 | Pronto | Não | Menu da bandeja; iniciar com o Windows |
| F11 | Pronto | O CI instala, abre e remove o app | Aviso do SmartScreen |
| F12 | Projeto aprovado; aguarda a F13 na `main` | | |
| F13 | Pronto | Sim; a instalação, só no CI | Trocar a v1.0.0 em uso e reiniciar o computador; instalar pelo README depois da release |

## Fora do escopo

- Menções com `@` (excluídas no pedido), links entre páginas (`[[`), equações, imagens, tabelas, bancos de dados e comentários.
- Cores de texto por comando (`/vermelho`). O destaque com `Ctrl+Shift+H` está incluído.
- Sincronização em nuvem e colaboração.

## Glossário

| Termo | Significado | No código |
|---|---|---|
| Post-it | Uma nota com conteúdo, cor, tags, posição e visibilidade | `Note` |
| Bloco | Um parágrafo com um tipo: texto, título, lista, tarefa… | `Block` |
| Trecho | Parte de um bloco com o mesmo estilo | `TextSpan` |
| Gerenciador | Tela que lista todos os post-its | `ManagerWindow` |

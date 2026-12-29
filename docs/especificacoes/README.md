# Especificações do Pontilhado

Este diretório descreve **o que** o aplicativo faz. Foi escrito antes do código e é a referência para aceitar ou recusar uma mudança.
O **como** está em [`../arquitetura.md`](../arquitetura.md).

## Como ler

- Cada funcionalidade tem um arquivo próprio (`F01`, `F02`, …).
- Cada critério de aceite tem um identificador estável, como `F05-12`. Testes, commits e issues podem citá-lo.
- Para mudar um comportamento: altere primeiro a especificação, depois o teste, depois o código.

## Visão do produto

Post-its virtuais que flutuam sobre a tela do Windows 11, com aparência minimalista (papel creme pontilhado) e um editor
que responde aos mesmos atalhos de formatação do Notion. O aplicativo é local, independente e não exige conta, servidor, banco de dados nem Docker.

## Funcionalidades

| Id | Funcionalidade | Origem |
|---|---|---|
| [F01](F01-ciclo-de-vida.md) | Criar, editar, esconder e excluir post-its | Pedido |
| [F02](F02-janela.md) | Janela flutuante: arrastar, redimensionar, manter no topo | Pedido (redimensionar e topo são complementos) |
| [F03](F03-aparencia.md) | Fundo pontilhado e cores | Pedido |
| [F04](F04-tags.md) | Tags | Pedido |
| [F05](F05-escrita-notion.md) | Escrita no estilo Notion: blocos, Markdown e setas | Pedido |
| [F06](F06-teclado-e-menu-barra.md) | Atalhos de teclado e menu `/` | Pedido |
| [F07](F07-menu-de-formatacao.md) | Menu de formatação no botão direito | Pedido |
| [F08](F08-gerenciador.md) | Tela para gerenciar todos os post-its | Pedido |
| [F09](F09-persistencia.md) | Persistência local em arquivos | Pedido |
| [F10](F10-bandeja.md) | Ícone na bandeja e instância única | Complemento: sem ele não há como reabrir post-its escondidos |
| [F11](F11-instalacao.md) | Instalação e distribuição | Pedido |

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

# F13-renomear verification

verified_sha: e63dc1f90d9d81ab5f71f19354455ae1ef98e5a8
**Verdict**: PASS
**Proofs**: `proofs.md` at e63dc1f90d9d81ab5f71f19354455ae1ef98e5a8
**Verifier**: independent sub-agent (author != verifier)

## Findings

None - migração morta em instantes aleatórios (25 migrações de 120 notas com 20 conflitos, 269 interrupções, 60 delas depois da confirmação, 0 notas perdidas, sobrescritas ou duplicadas); pasta antiga como junção; pasta antiga sem notas; notas gravadas pelo Pontilhado enquanto o aviso pede para fechá-lo; transferência da inicialização em C# e em PowerShell 5.1 com chave de teste.

## Notes

- F13-16 e F13-23: se restar em `StartupApproved\Run` um valor "desativado" do próprio `StickyNotions` e o Pontilhado iniciava com o Windows sem valor próprio nessa chave, a transferência grava a inicialização nova, mas o resíduo a mantém desativada (sondas em `StartupRegistration.TakeOver` e `Move-Inicializacao`: `Run=StickyNotions`, `Approved StickyNotions=3`). O resíduo existe porque `desinstalar.ps1` não limpa `StartupApproved`. Exige desativar o Sticky Notions no Gerenciador de Tarefas, desinstalá-lo, voltar ao Pontilhado e reinstalar. Correção possível: apagar o valor novo quando o antigo não existe.
- Se a pasta antiga tem `notas` vazia (o usuário excluiu todos os post-its), a pasta vazia não é levada e o app se comporta como na primeira execução, com o post-it de boas-vindas (sonda: `IsFirstRun=True`). Nenhum dado se perde.
- F13-18: uma release sem `SHA256SUMS.txt` dá código 1 e mensagem de download, não o aviso de versão não publicada. Isso ocorre por alguns minutos se a Release for criada pela página do GitHub, antes de o workflow anexar os arquivos. Nada é alterado, e o design aprovado define esse código. Só leitura do código.
- F13-24: se a Release for criada pela página do GitHub, o workflow só anexa os arquivos e o título fica o que a pessoa digitou. Só leitura do código.
- Se `%APPDATA%\Pontilhado` é uma junção, as notas são copiadas e só o atalho da pasta é apagado; os originais ficam no destino da junção.
- Os cenários de instalação e remoção não foram executados aqui, por segurança; foram lidos no código, e os passos do CI em `e63dc1f` passaram.
- O endereço antigo do repositório redireciona, e `raw.githubusercontent.com` responde 200 para `instalar.ps1` no endereço antigo e no novo.

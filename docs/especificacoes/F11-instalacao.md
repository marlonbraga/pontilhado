# F11: Instalação e distribuição

Como usuário, quero instalar sem precisar de .NET, Docker ou permissão de administrador.

## Critérios de aceite

| Id | Critério |
|---|---|
| F11-01 | O aplicativo é distribuído como um único `Pontilhado.exe` (x64) que já contém o runtime do .NET. |
| F11-02 | `scripts/instalar.ps1` instala em `%LOCALAPPDATA%\Programs\Pontilhado` e cria um atalho no menu Iniciar. |
| F11-06 | Sem um executável por perto, o instalador baixa a versão mais recente e confere o SHA-256 antes de instalar. |
| F11-03 | `scripts/desinstalar.ps1` remove o programa, o atalho e a inicialização automática. As notas só são apagadas com o parâmetro `-ApagarNotas`. |
| F11-04 | Cada tag `v*` no GitHub gera uma Release com o executável, os scripts e o hash SHA-256. |
| F11-05 | Todo push e pull request compila a solução sem avisos e roda os testes em Windows. |

# Etapa: Released

Só com pedido explícito de Marlon.

1. Confirme que os PRs da release foram aprovados por Marlon e receberam merge.
2. Rode o `security-audit`. Pare se houver achado grave.
3. Proponha o número da versão e as notas da release.
4. Após a aprovação, crie a release no GitHub com uma tag `v*`. O `.github/workflows/release.yml` testa e anexa o executável, o pacote e os hashes. Confira se o workflow passou.

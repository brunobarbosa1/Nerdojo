---
name: new-adr
description: Registra uma decisão de arquitetura como ADR no formato do projeto e atualiza o índice. Use quando uma decisão técnica for tomada ou quando algo precisar desviar de um ADR existente, antes de implementar.
argument-hint: <titulo da decisao>
---

# Novo ADR

Caminhos relativos a `Backend/`.

1. Leia `docs/adr/README.md` e os ADRs relacionados ao tema. Se a decisão contradiz um ADR **Aceito**, o novo ADR o substitui: no antigo, mude só o Status para `Substituído por [ADR-NNNN](...)`.
2. Próximo número = maior existente + 1. Arquivo `docs/adr/NNNN-titulo-em-kebab-case.md`, conteúdo em português, a partir de `docs/adr/template.md`.
3. Preencha com honestidade: contexto real, pelo menos duas opções com prós/contras, decisão afirmativa e consequências (inclusive as ruins).
4. Status `Proposto` se o usuário ainda não aprovou; `Aceito` só com aprovação explícita. **Pergunte** antes de marcar como aceito.
5. Adicione a linha no índice `docs/adr/README.md`.
6. Consequências práticas no mesmo trabalho: atualize `docs/conventions/*`, as skills afetadas em `.claude/skills/*`, `CLAUDE.md` (se mudar uma regra inegociável) e os testes de arquitetura em `src/BuildingBlocks/Testing/Architecture` ou `src/Tests/ArchTests`.

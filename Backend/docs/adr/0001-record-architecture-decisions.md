# 0001. Registrar decisões de arquitetura

Origem: ADR 1 do repositório original. **Mantida.**

## Status

Aceito

## Contexto

O projeto usa uma arquitetura com muitas decisões não óbvias (módulos, CQRS, outbox, regras de estilo). Pessoas e agentes de IA precisam saber **o que** foi decidido e **por quê** antes de mudar algo.

## Decisão

Todas as decisões de arquitetura ficam em `docs/adr/` como Architecture Decision Records no formato de Michael Nygard (Status, Contexto, Decisão, Consequências), usando `docs/adr/template.md`.

## Consequências

- Decisões antigas e novas ficam no mesmo log; ADRs aceitos não são reescritos, são substituídos.
- O `CLAUDE.md` aponta para este log; a skill `/new-adr` cria ADRs no formato certo.
- Toda mudança em teste de arquitetura ou convenção vem acompanhada de um ADR.

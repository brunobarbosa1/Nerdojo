# Kanban de Estudos (monorepo)

Kanban pessoal de estudos para várias pessoas: colunas fixas Quero aprender, Estudando e Dominei, cards com tags de tecnologia e drag and drop.

| Pasta | O que é | Instruções |
|---|---|---|
| `Backend/` | API .NET 10, monólito modular com DDD e CQRS, PostgreSQL (`Service.Kanban.Study`) | [`Backend/CLAUDE.md`](Backend/CLAUDE.md) |
| `Frontend/` | React + Vite + TypeScript (`kanban-study`) | `Frontend/CLAUDE.md` (criado na fase F1) |

**Plano e decisões:** [`PLANO-KANBAN-ESTUDOS.md`](PLANO-KANBAN-ESTUDOS.md). É a fonte da verdade; não reabra decisões que já estão lá.

## Regras do monorepo

- Os comandos .NET rodam **dentro de `Backend/`** (`cd Backend && dotnet build`). Os caminhos citados em `Backend/CLAUDE.md`, nos ADRs e nos skills de `.claude/` são relativos a `Backend/`.
- Os comandos do front rodam dentro de `Frontend/`.
- `.claude/` e `.github/` ficam na raiz. O hook de verificação já entra em `Backend/` sozinho.
- `docker compose up -d` na raiz sobe o PostgreSQL (e, a partir da fase B5, a API).
- O front nunca tem regra de negócio: ele chama a API, e o backend decide.

# Kanban de Estudos (monorepo)

Kanban pessoal de estudos para várias pessoas: colunas fixas Quero aprender, Estudando e Dominei, cartões com tags de assunto (para qualquer área de estudo, não só programação) e drag and drop.

| Pasta | O que é | Instruções |
|---|---|---|
| `Backend/` | API .NET 10, monólito modular com DDD e CQRS, PostgreSQL (`Service.Kanban.Study`) | [`Backend/CLAUDE.md`](Backend/CLAUDE.md) |
| `Frontend/` | React + Vite + TypeScript (`kanban-study`) | [`Frontend/CLAUDE.md`](Frontend/CLAUDE.md) |

**Plano e decisões:** [`PLANO-KANBAN-ESTUDOS.md`](PLANO-KANBAN-ESTUDOS.md). É a fonte da verdade; não reabra decisões que já estão lá.

## Regras do monorepo

- Os comandos .NET rodam **dentro de `Backend/`** (`cd Backend && dotnet build`). Os caminhos citados em `Backend/CLAUDE.md`, nos ADRs e nos skills de `.claude/` são relativos a `Backend/`.
- Os comandos do front rodam dentro de `Frontend/`.
- `.claude/` e `.github/` ficam na raiz. O hook de verificação já entra em `Backend/` sozinho.
- `docker compose up -d --build` na raiz sobe o PostgreSQL e a API (precisa do `.env`, criado a partir do `.env.example`). O `docker-compose.override.yml` é só do ambiente local; produção usa só o `docker-compose.yml`, com o Nginx na frente (ADRs 0040 e 0042). Mudou a composição, o Nginx ou um Dockerfile: rode `./deploy/ensaio.sh`, que sobe tudo em modo produção num projeto à parte.
- **O repositório é público.** Nunca versione senhas, chaves, domínios, IPs ou qualquer detalhe de produção, nem em documentação ou exemplo. Valores reais só no `.env`, que é ignorado.
- O front nunca tem regra de negócio: ele chama a API, e o backend decide.
- Linguagem: domínio em português (módulos, entidades, atributos, regras, eventos, rotas, tabelas), sem acento nos identificadores; conceitos de arquitetura em inglês (`Command`, `Query`, `Handler`, `DomainEvent`, `Rule`, `Repository`, `Controller`, `ValueObject`...). Ex.: `CriarCartaoCommand`, `CartaoMovidoDomainEvent`. Detalhes na seção 4 do plano.
- Sem comentários no código (C#, SQL, TypeScript). Nomes claros no lugar; decisões vão para os ADRs.
- Testes: só de segurança (seção 4 do plano, "Testes de segurança") e de arquitetura. Nada de unitários ou integração de funcionalidade (única exceção: `PosicaoTests`, ADR 0039); o front não tem testes.
- Ao fim de toda fase, rode o agente `security-reviewer` sobre o diff e corrija os bloqueantes antes de pedir aprovação.

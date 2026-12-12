# Service.Kanban.Study

Backend do Kanban de Estudos: monólito modular em **.NET 10**, com **DDD tático**, **CQRS** e **PostgreSQL**, gerado a partir do template `mmddd` 1.1.0 (baseado em [kgrzybek/modular-monolith-with-ddd](https://github.com/kgrzybek/modular-monolith-with-ddd)) e podado para o que o projeto usa (ADR 0034).

Módulos: **Contas** (global: cadastro, login, sessão) e **Quadro** (por conta: cartões, colunas, tags). O plano e as decisões estão em `../PLANO-KANBAN-ESTUDOS.md`.

## Primeiros passos

Pré-requisitos: .NET 10 SDK e Docker. Os comandos `dotnet` rodam nesta pasta; o `docker compose` roda na raiz do monorepo.

```bash
(cd .. && docker compose up -d)            # PostgreSQL em localhost:5432 (db: app, usuário/senha: postgres)
dotnet user-secrets set "Authentication:Jwt:SigningKey" "$(openssl rand -base64 48)" --project src/API/Service.Kanban.Study.API   # uma vez: chave do JWT (ADR 0036)
dotnet build -c Release                    # zero avisos é o critério de pronto
dotnet test                                # testes de arquitetura e de segurança (os de segurança usam Testcontainers/Docker)
dotnet run --project src/API/Service.Kanban.Study.API     # aplica as migrações (Development) e sobe em http://localhost:5080
```

OpenAPI: `GET /openapi/v1.json`. Saúde: `GET /health`. Contas: `POST /api/v1/contas/cadastro`, `POST /api/v1/contas/login`, `POST /api/v1/contas/logout` e `GET /api/v1/contas/atual`, com a sessão num cookie httpOnly. Os endpoints do Quadro chegam nas fases B2 a B4.

```bash
curl -i -c cookies.txt -H 'Content-Type: application/json' -d '{"nome":"Ana","email":"ana@exemplo.com","senha":"uma-senha-boa"}' http://localhost:5080/api/v1/contas/cadastro
curl -i -b cookies.txt http://localhost:5080/api/v1/contas/atual
```

## Com o Claude Code

Abra o monorepo no Claude Code e peça o que precisa ("crie o agregado Tag no módulo Quadro"): os skills de `../.claude/skills` seguem as convenções. Veja `CLAUDE.md`.

## Documentação

- `docs/adr/`: todas as decisões de arquitetura (comece pelo `README.md`)
- `docs/conventions/`: o estilo exato de cada camada
- `docs/architecture/overview.md`: diagramas
- `docs/domain/`: linguagem ubíqua e módulos

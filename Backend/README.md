# Service.Kanban.Study

Monólito modular em **.NET 10** com **DDD tático**, **CQRS**, **outbox/inbox** e **PostgreSQL**, gerado a partir do template `mmddd` (baseado em [kgrzybek/modular-monolith-with-ddd](https://github.com/kgrzybek/modular-monolith-with-ddd)).

## Primeiros passos

Pré-requisitos: .NET 10 SDK, Docker.

```bash
docker compose up -d                       # PostgreSQL em localhost:5432 (db: app, user/senha: postgres)
dotnet build
dotnet test                                # integração usa Testcontainers (Docker)

# token de desenvolvimento com permissões (sub precisa ser um Guid)
dotnet user-jwts create --project src/API/Service.Kanban.Study.API \
  --name 6f1c6c2e-0d4b-4b8e-9a0e-2a1f0c2b9d11 \
  --claim permission=Catalog.CreateProduct --claim permission=Catalog.GetProducts \
  --claim permission=Catalog.ChangeProductPrice --claim permission=Catalog.DiscontinueProduct

dotnet run --project src/API/Service.Kanban.Study.API     # aplica migrações e sobe em http://localhost:5080
```

```bash
curl -X POST http://localhost:5080/api/catalog/products \
  -H "Authorization: Bearer <token>" -H "Content-Type: application/json" \
  -d '{"sku":"KB-001","name":"Keyboard","priceAmount":199.9,"priceCurrency":"BRL"}'
```

OpenAPI: `GET /openapi/v1.json`. Saúde: `GET /health`.

## Com o Claude Code

Abra a pasta no Claude Code e rode **`/kickoff`**: ele conduz a descoberta do domínio, cria os módulos e remove o módulo de exemplo `Catalog`. Daí em diante, peça o que precisa ("crie o agregado Invoice no módulo Billing") e as skills fazem o resto. Veja `CLAUDE.md`.

## Documentação

- `docs/adr/` — todas as decisões de arquitetura (comece pelo `README.md`)
- `docs/conventions/` — estilo exato de cada camada
- `docs/architecture/overview.md` — diagramas
- `docs/domain/` — linguagem ubíqua, mapa de contextos e módulos do projeto

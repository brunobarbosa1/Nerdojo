# Visão geral da arquitetura

## Contêineres (C4 nível 2)

```mermaid
flowchart LR
    client[Cliente HTTP / SPA] -->|JWT| api
    idp[Provedor OIDC<br/>Keycloak / Entra / user-jwts] -.emite token.-> client
    subgraph host[Processo único: Service.Kanban.Study.API]
        api[API<br/>Controllers, permissões]
        bus[(InMemoryEventsBus)]
        api --> m1[Módulo Catalog]
        api --> m2[Módulo ...]
        m1 <-->|integration events| bus
        m2 <-->|integration events| bus
    end
    m1 --> db[(PostgreSQL<br/>schema catalog)]
    m2 --> db2[(PostgreSQL<br/>schema ...)]
```

## Dentro de um módulo (C4 nível 3)

```mermaid
flowchart TB
    subgraph Module[Módulo]
        facade[I{Module}Module<br/>Application/Contracts]
        subgraph Write[Escrita]
            pipeline[CommandProcessingPipeline<br/>log → validação → handler → UoW]
            handler[CommandHandler]
            agg[Aggregate<br/>Domain]
            repo[Repository<br/>EF Core]
        end
        subgraph Read[Leitura]
            qh[QueryHandler<br/>Dapper + SQL]
            views[(views v_*)]
        end
        subgraph Async[Processamento assíncrono]
            outbox[(outbox_messages)]
            inbox[(inbox_messages)]
            internal[(internal_commands)]
            processors[Processors<br/>PeriodicTimer]
        end
    end
    facade --> pipeline --> handler --> agg
    handler --> repo
    facade --> qh --> views
    pipeline -->|eventos de domínio| outbox
    processors --> outbox
    processors --> inbox
    processors --> internal
    internal -->|executa| pipeline
```

## Fluxo de um comando que integra módulos

```mermaid
sequenceDiagram
    participant API
    participant Pipeline as Pipeline (Catalog)
    participant Product as Product (agregado)
    participant DB as PostgreSQL (catalog)
    participant Outbox as OutboxProcessor
    participant Bus as EventsBus
    participant Inbox as Inbox (outro módulo)

    API->>Pipeline: CreateProductCommand
    Pipeline->>Pipeline: validators
    Pipeline->>Product: Product.Create(...) → CheckRule → ProductCreatedDomainEvent
    Pipeline->>DB: UoW: products + outbox_messages (1 transação)
    Pipeline-->>API: productId
    Outbox->>DB: lê ProductCreatedNotification
    Outbox->>Bus: ProductCreatedIntegrationEvent
    Outbox->>DB: internal_commands (SendProductCreatedEmail)
    Bus->>Inbox: grava inbox_messages (idempotente)
    Note over Inbox: depois: IntegrationEventHandler → internal command → pipeline do outro módulo
```

## Mapa de dependências entre projetos

```
API ──► Modules.{M}.Application (contratos, comandos, consultas)
API ──► Modules.{M}.Infrastructure (só Configuration/Modules)
Modules.{M}.Infrastructure ──► Modules.{M}.Application ──► Modules.{M}.Domain ──► BuildingBlocks.Domain
Modules.{M}.Application ──► Modules.{Outro}.IntegrationEvents   (único acoplamento entre módulos)
Modules.{M}.Infrastructure ──► BuildingBlocks.Infrastructure ──► BuildingBlocks.Application
```

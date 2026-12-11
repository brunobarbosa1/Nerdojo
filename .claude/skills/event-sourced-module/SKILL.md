---
name: event-sourced-module
description: Implementa persistência por event sourcing (Marten sobre PostgreSQL) em um módulo, seguindo o ADR 0028. Use somente depois de um ADR do projeto aprovar event sourcing para aquele módulo.
argument-hint: <Module>
---

# Módulo com event sourcing (Marten)

Pré-requisito: ADR do projeto aprovado justificando event sourcing **neste** módulo (ADR 0028). Se não existir, rode `/new-adr` e pare até o usuário aprovar.

## Diferenças em relação ao módulo padrão

| Aspecto | Módulo padrão | Módulo event sourced |
|---|---|---|
| Base do agregado | `Entity` + EF Core | `EventSourcedAggregateRoot` (criar em `BuildingBlocks.Domain`) |
| Persistência | `DbContext` + repositório | `IAggregateStore` sobre Marten (`IDocumentSession.Events`) |
| Leitura | views SQL | projeções Marten → tabelas de leitura no schema do módulo; consultas continuam Dapper |
| Outbox | unit of work do EF | mesmo outbox, gravado na **mesma transação** do Marten (`session.Connection`/`session.Transaction` via Dapper ou documento Marten) |

## Passos

1. Pacote `Marten` em `Directory.Packages.props` (registre a versão), referência só no Infrastructure do módulo.
2. `BuildingBlocks.Domain/EventSourcing/EventSourcedAggregateRoot.cs` (se ainda não existir):
   - `Guid Id { get; protected set; }`, `int Version { get; private set; }`;
   - `protected abstract void Apply(IDomainEvent domainEvent)` — despacha para métodos `private void When(XDomainEvent e)` via `switch` de padrões (sem `dynamic`);
   - `protected void Raise(IDomainEvent e) { Apply(e); AddDomainEvent(e); }`;
   - `public void Load(IEnumerable<IDomainEvent> history)` incrementa `Version`;
   - mesmo `CheckRule` estático.
   Regras do domínio (sealed, regras → evento, linguagem ubíqua) continuam valendo; o estado muda **só** dentro dos `When`.
3. Eventos: `sealed record` com **primitivos** (são persistidos para sempre). Nunca renomeie/remova campo: crie `...V2DomainEvent` e um upcaster.
4. `Infrastructure/AggregateStore/MartenAggregateStore.cs`: `LoadAsync<T>(Guid id)` com `AggregateStreamAsync` ou `FetchStreamAsync` + `Load`; `AppendChanges(aggregate)`; `SaveAsync` com controle de concorrência otimista pela `Version`.
5. Configuração Marten no `{Module}Startup`: `DatabaseSchemaName = "{module}"`, eventos registrados, projeções (`SingleStreamProjection` inline para o read model principal; async daemon só se necessário).
6. Pipeline: o `IUnitOfWork` do módulo precisa de uma implementação Marten (salvar sessão + outbox na mesma transação). Faça isso como implementação alternativa registrada só neste módulo, sem alterar os outros.
7. Testes: unitários com `Raise`/eventos como hoje; integração com Testcontainers (Marten cria o schema dele; os scripts SQL do módulo criam outbox/inbox/internal commands e as tabelas de leitura se não forem do Marten).
8. Testes de arquitetura: adicione exceções **somente** via ADR (ex.: entidades event sourced não têm construtor privado sem parâmetros do EF).
9. `/verify`.

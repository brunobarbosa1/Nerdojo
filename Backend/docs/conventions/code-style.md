# Convenções: estilo de código e nomes

## Geral

- File-scoped namespaces; usings fora do namespace, `System` primeiro.
- Visibilidade mínima: `private` → `internal` → `public` só na borda (contratos, comandos, consultas, DTOs, eventos, tipos de domínio usados por Application).
- Classes `sealed` por padrão. Herança só a partir dos BuildingBlocks.
- Campos privados `_camelCase`; constantes e `static readonly` em PascalCase.
- Sempre chaves em `if`/`foreach`. Sem `#region`.
- `CancellationToken cancellationToken` como último parâmetro em todo método assíncrono público, repassado até o fim.
- Comentários explicam **por quê**, não o quê. Código e identificadores em inglês; documentação do projeto em português.
- Ordem dos membros: constantes, campos estáticos, campos, construtores, propriedades, métodos públicos, métodos privados.

## Sufixos obrigatórios (✅ verificados)

| Tipo | Sufixo | Exemplo |
|---|---|---|
| Evento de domínio | `DomainEvent` | `ProductCreatedDomainEvent` |
| Regra | `Rule` | `ProductSkuMustBeUniqueRule` |
| Id tipado | `Id` | `ProductId` |
| Comando | `Command` | `CreateProductCommand` |
| Consulta | `Query` | `GetProductDetailsQuery` |
| Handlers | `CommandHandler`, `QueryHandler`, `NotificationHandler`, `DomainEventHandler`, `IntegrationEventHandler` | |
| Validator | `Validator` | `CreateProductCommandValidator` |
| Notificação | `Notification` | `ProductCreatedNotification` |
| Integration event | `IntegrationEvent` | `ProductCreatedIntegrationEvent` |
| Repositório | `I{Aggregate}Repository` | `IProductRepository` |
| Configuração EF | `EntityTypeConfiguration` | `ProductEntityTypeConfiguration` |
| DTO | `Dto` | `ProductDetailsDto` |
| Controller | `{Aggregate}sController` | `ProductsController` |
| Request HTTP | `Request` | `CreateProductRequest` |

## Linguagem ubíqua

Nomes de agregados, métodos, eventos e regras vêm de `docs/domain/glossary.md`. Se o termo não está lá, adicione-o (com definição) antes de usá-lo no código.

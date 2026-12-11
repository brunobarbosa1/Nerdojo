# Convenções: camada de aplicação

Referência viva: `src/Modules/Catalog/Application`.

## Pastas: uma por caso de uso

```
Application/
  AssemblyReference.cs
  Contracts/I{Module}Module.cs                  fachada (público)
  {Aggregate}s/
    {UseCase}/                                  ex.: CreateProduct/
      {UseCase}Command.cs                       público
      {UseCase}CommandHandler.cs                internal sealed
      {UseCase}CommandValidator.cs              internal sealed
    Get{Something}/
      Get{Something}Query.cs                    público
      Get{Something}QueryHandler.cs             internal sealed
      {Something}Dto.cs                         público
    {Fact}/                                     ex.: ProductCreated/ (efeitos de um evento)
      {Fact}Notification.cs                     internal sealed record
      {Fact}NotificationHandler.cs              internal sealed
    {InternalUseCase}/                          ex.: SendProductCreatedEmail/
      {InternalUseCase}Command.cs               internal sealed record : InternalCommandBase
      {InternalUseCase}CommandHandler.cs
    {DomainServiceImplementation}.cs            ex.: SkuUniquenessChecker (internal sealed)
  IntegrationEventHandlers/                     reações a eventos de outros módulos
    {Event}IntegrationEventHandler.cs
```

## Comando e handler

```csharp
public sealed record CreateProductCommand(string Sku, string Name, decimal PriceAmount, string PriceCurrency)
    : CommandBase<Guid>;

internal sealed class CreateProductCommandHandler(
    IProductRepository productRepository,
    ISkuUniquenessChecker skuUniquenessChecker) : ICommandHandler<CreateProductCommand, Guid>
{
    public async Task<Guid> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        var product = Product.Create(Sku.Of(command.Sku), command.Name, Money.Of(...), skuUniquenessChecker);
        await productRepository.AddAsync(product, cancellationToken);
        return product.Id.Value;
    }
}
```

O handler **só orquestra**: converte primitivos em tipos de domínio, carrega o agregado, chama **um** método, adiciona se for novo. Proibido no handler:

- `if` com regra de negócio (vai para o agregado como `Rule`);
- `SaveChanges`, transações, log de entrada/saída, validação de formato (o pipeline faz);
- alterar mais de um agregado (use evento + internal command);
- chamar outro módulo (use integration event).

Primary constructors em handlers e serviços: nunca reatribua os parâmetros.

## Validator

Valida **formato** (obrigatório, tamanho, faixa). Invariantes de negócio continuam no domínio.

```csharp
internal sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(command => command.Sku).NotEmpty().WithMessage("SKU is required.");
    }
}
```

## Consulta

```csharp
public sealed record GetProductDetailsQuery(Guid ProductId) : IQuery<ProductDetailsDto?>;

internal sealed class GetProductDetailsQueryHandler(ISqlConnectionFactory sqlConnectionFactory)
    : IQueryHandler<GetProductDetailsQuery, ProductDetailsDto?>
{
    public async Task<ProductDetailsDto?> Handle(GetProductDetailsQuery query, CancellationToken cancellationToken)
    {
        const string sql = $"""
            SELECT product.id AS "{nameof(ProductDetailsDto.Id)}",
                   ...
            FROM catalog.v_products AS product
            WHERE product.id = @ProductId
            """;
        var connection = sqlConnectionFactory.GetOpenConnection();   // não dê Dispose
        return await connection.QuerySingleOrDefaultAsync<ProductDetailsDto>(
            new CommandDefinition(sql, new { query.ProductId }, cancellationToken: cancellationToken));
    }
}
```

- Sempre `FROM {schema}.v_*` (views), nunca tabelas diretamente.
- Alias com `nameof` entre aspas duplas. Parâmetros Dapper, nunca concatenação.
- Retorno nulo para "não encontrado" (a API transforma em 404). Listas: `IReadOnlyList<T>`.
- DTO: `public sealed class` com `init`; strings `required`.

## Efeitos de eventos (notificações)

```csharp
internal sealed record ProductCreatedNotification(ProductCreatedDomainEvent DomainEvent, Guid Id)
    : DomainNotificationBase<ProductCreatedDomainEvent>(DomainEvent, Id);
```

Criar a notificação é o que faz o evento ir para o outbox. Handlers de notificação podem:

- publicar integration event (`IEventsBus.Publish`) usando `notification.Id` como id do evento;
- agendar internal command (`ICommandsScheduler.EnqueueAsync`).

E nada mais. Um handler por responsabilidade (ex.: `ProductCreatedNotificationHandler` publica; `ProductCreatedEmailNotificationHandler` agenda o e-mail).

## Internal command

```csharp
internal sealed record SendProductCreatedEmailCommand(Guid Id, Guid ProductId, string Sku, string Name)
    : InternalCommandBase(Id);
```

Carrega todos os dados que o handler precisa (não há usuário logado no background). Agende com `Guid.NewGuid()` como id. O handler passa pelo mesmo pipeline (validação, unit of work).

## Reagir a evento de outro módulo

1. Referencie o projeto `IntegrationEvents` do outro módulo em `Application`.
2. Adicione o tipo em `SubscribedIntegrationEvents` do `{Module}Startup`.
3. Handler:

```csharp
internal sealed class OrderPlacedIntegrationEventHandler(ICommandsScheduler commandsScheduler)
    : IIntegrationEventHandler<OrderPlacedIntegrationEvent>
{
    public Task Handle(OrderPlacedIntegrationEvent integrationEvent, CancellationToken cancellationToken) =>
        commandsScheduler.EnqueueAsync(new ReserveStockCommand(Guid.NewGuid(), integrationEvent.OrderId), cancellationToken);
}
```

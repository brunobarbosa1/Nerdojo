# Convenções: modelo de domínio

Referência viva: `src/Modules/Catalog/Domain`. Regras com ✅ são verificadas por testes de arquitetura.

## Pastas

```
Domain/
  AssemblyReference.cs
  {Aggregate}s/                 ex.: Products/
    {Aggregate}.cs              aggregate root
    {Aggregate}Id.cs            id tipado
    {Child}.cs, {Child}Id.cs    entidades filhas
    {ValueObject}.cs            VOs específicos do agregado
    I{Aggregate}Repository.cs
    I{Something}Checker.cs      serviços de domínio (interfaces)
    Events/{Fact}DomainEvent.cs
    Rules/{Invariant}Rule.cs
  SharedKernel/                 VOs usados por vários agregados do módulo (ex.: Money)
```

## Aggregate root

```csharp
public sealed class Product : Entity, IAggregateRoot              // ✅ sealed
{
    private readonly List<PriceChange> _priceChanges = [];          // coleções: readonly
    private Sku _sku;                                               // estado: campos privados _camelCase
    private Money _price;
    private ProductStatus _status;

    private Product()                                               // ✅ ctor privado sem parâmetros (EF Core)
    {
        // Only for EF Core.
    }

    private Product(Sku sku, string name, Money price)             // ✅ só construtores privados
    {
        Id = new ProductId(Guid.NewGuid());
        // ...atribui estado...
        AddDomainEvent(new ProductCreatedDomainEvent(Id, ...));     // evento no fim
    }

    public ProductId Id { get; private set; }                       // ✅ setters só privados

    public static Product Create(Sku sku, string name, Money price, ISkuUniquenessChecker checker)
    {
        CheckRule(new ProductNameCannotBeEmptyRule(name));          // 1. regras
        CheckRule(new ProductSkuMustBeUniqueRule(checker, sku));
        return new Product(sku, name.Trim(), price);                // 2. estado + 3. evento
    }

    public void ChangePrice(Money newPrice)                         // comportamento, nome do negócio
    {
        CheckRule(new DiscontinuedProductCannotBeChangedRule(_status));
        // muda estado
        AddDomainEvent(new ProductPriceChangedDomainEvent(Id, ...));
    }
}
```

Regras:

- Fábricas estáticas com nome da linguagem ubíqua (`Create`, `Register`, `ProposeNew`, `Buy`), nunca `new` fora da classe.
- Métodos públicos = comandos do agregado. Sequência fixa: **regras → mudança de estado → evento**.
- Nada de propriedades públicas de estado além do `Id`. Quem precisa ler estado usa o read model (SQL). Se um handler precisar de uma informação do agregado para decidir algo, essa decisão provavelmente pertence ao agregado.
- Referência a outro agregado **somente por id tipado** ✅. Nunca navegação.
- Nenhuma dependência de infraestrutura ✅. Datas via `SystemClock.Now`.
- Perguntas que o agregado não responde sozinho (unicidade, contagens) → interface de serviço de domínio passada como parâmetro do método.

## Entidade filha

```csharp
public sealed class PriceChange : Entity                            // ✅ sem membros públicos
{
    private PriceChange() { }
    private PriceChange(Money oldPrice, Money newPrice) { ... }
    internal PriceChangeId Id { get; private set; }
    internal static PriceChange Create(Money oldPrice, Money newPrice) => new(oldPrice, newPrice);
}
```

Só o agregado cria e altera filhas. Eventos podem ser levantados na filha (são coletados pelo unit of work).

## Value object

```csharp
public sealed record Money : ValueObject                             // ✅ sealed, imutável
{
    private Money(decimal amount, string currency)                  // ✅ ctor privado com params = propriedades
    {
        Amount = amount;
        Currency = currency;
    }

    public decimal Amount { get; }
    public string Currency { get; }

    public static Money Of(decimal amount, string currency)         // fábrica valida regras
    {
        CheckRule(new MoneyAmountCannotBeNegativeRule(amount));
        return new Money(decimal.Round(amount, 2), currency.ToUpperInvariant());
    }
}
```

Enumerações de negócio (status) são VOs com `Value` string e instâncias estáticas `internal` (ver `ProductStatus`).

## Id tipado

```csharp
public sealed record ProductId : TypedIdValueBase                    // ✅ sealed, termina em Id
{
    public ProductId(Guid value)
        : base(value)
    {
    }
}
```

Conversão para `uuid` é automática no EF (`ModuleDbContext`).

## Evento de domínio

```csharp
public sealed record ProductCreatedDomainEvent(                     // ✅ sealed, imutável, sufixo DomainEvent
    ProductId ProductId, string Sku, string Name, decimal PriceAmount, string PriceCurrency) : DomainEventBase;
```

Nome no passado, fato de negócio. Pode conter ids tipados; prefira primitivos para o resto.

## Regra de negócio

```csharp
public sealed class ProductSkuMustBeUniqueRule : IBusinessRule      // ✅ sealed, sufixo Rule
{
    private readonly ISkuUniquenessChecker _checker;
    private readonly Sku _sku;

    internal ProductSkuMustBeUniqueRule(ISkuUniquenessChecker checker, Sku sku)  // ✅ ctor não público
    {
        _checker = checker;
        _sku = sku;
    }

    public string Message => $"A product with SKU '{_sku.Value}' already exists.";
    public bool IsBroken() => !_checker.IsUnique(_sku);
}
```

Nome = a invariante em afirmação positiva ("...Must...", "...Cannot..."). Uma regra, um motivo.

## Repositório

```csharp
public interface IProductRepository                                 // ✅ interface, só para aggregate root
{
    Task AddAsync(Product product, CancellationToken cancellationToken);
    Task<Product> GetByIdAsync(ProductId productId, CancellationToken cancellationToken); // lança NotFoundException
}
```

Sem `Update`, `Delete`, `SaveChanges`, `IQueryable` ou métodos de consulta para tela.

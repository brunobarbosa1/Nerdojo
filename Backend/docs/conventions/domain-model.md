# Convenções: modelo de domínio

Referência viva: `src/Modules/{Contas,Quadro}/Domain`. Nomes seguem o ADR 0035: negócio em português, sufixos de padrão em inglês, sem comentários no código. Regras marcadas com ✅ são verificadas por testes de arquitetura.

## Pastas

```
Domain/
  AssemblyReference.cs
  {Agregado}s/                  ex.: Tags/, Cartoes/
    {Agregado}.cs               aggregate root
    {Agregado}Id.cs             id tipado
    {Filha}.cs, {Filha}Id.cs    entidades filhas
    {ValueObject}.cs            VOs do agregado, ex.: Cor, Posicao
    I{Agregado}Repository.cs
    I{Servico}.cs               serviços de domínio (interfaces), ex.: IVerificadorDeNomeDeTag
    Events/{Fato}DomainEvent.cs
    Rules/{Invariante}Rule.cs
  SharedKernel/                 VOs usados por vários agregados do módulo
```

## Aggregate root

```csharp
public sealed class Tag : Entity, IAggregateRoot
{
    private string _nome;
    private Cor _cor;

    private Tag()
    {
    }

    private Tag(string nome, Cor cor)
    {
        Id = new TagId(Guid.NewGuid());
        _nome = nome;
        _cor = cor;
        AddDomainEvent(new TagCriadaDomainEvent(Id));
    }

    public TagId Id { get; private set; }

    public static Tag Criar(string nome, Cor cor, int quantidadeDeTagsNoQuadro, IVerificadorDeNomeDeTag verificador)
    {
        var nomeSemEspacos = nome?.Trim() ?? string.Empty;

        CheckRule(new NomeDaTagDeveTerEntre1E30CaracteresRule(nomeSemEspacos));
        CheckRule(new NomeDaTagDeveSerUnicoNoQuadroRule(verificador, nomeSemEspacos, excetoTag: null));
        CheckRule(new QuadroPodeTerNoMaximo100TagsRule(quantidadeDeTagsNoQuadro));

        return new Tag(nomeSemEspacos, cor);
    }

    public void Renomear(string novoNome, IVerificadorDeNomeDeTag verificador)
    {
        var nomeSemEspacos = novoNome?.Trim() ?? string.Empty;
        if (nomeSemEspacos == _nome)
        {
            return;
        }

        CheckRule(new NomeDaTagDeveTerEntre1E30CaracteresRule(nomeSemEspacos));
        CheckRule(new NomeDaTagDeveSerUnicoNoQuadroRule(verificador, nomeSemEspacos, Id));

        _nome = nomeSemEspacos;
        AddDomainEvent(new TagRenomeadaDomainEvent(Id, _nome));
    }
}
```

- ✅ `sealed`.
- ✅ Construtor privado sem parâmetros, só para o EF Core, e nenhum construtor que não seja privado.
- ✅ Setters só privados. Estado em campos privados `_camelCase`; coleções `readonly`.
- Fábricas estáticas com nome da linguagem ubíqua (`Criar`, `Cadastrar`), nunca `new` fora da classe.
- Métodos públicos são os comandos do agregado, verbos no infinitivo (`Renomear`, `MoverPara`, `Excluir`). Sequência fixa: **regras → mudança de estado → evento**.
- Nada de propriedades públicas de estado além do `Id`. Quem precisa ler estado usa o read model (SQL). Se um handler precisa de uma informação do agregado para decidir algo, essa decisão provavelmente pertence ao agregado.
- ✅ Referência a outro agregado **somente por id tipado**. Nunca navegação.
- ✅ Nenhuma dependência de infraestrutura. Datas via `SystemClock.Now`.
- Perguntas que o agregado não responde sozinho (unicidade, contagens) viram interface de serviço de domínio, passada como parâmetro do método.
- Cotas por conta (ADR 0037): o handler conta pelo repositório (`ContarAsync`) e passa a quantidade para a fábrica, que aplica a regra (`QuadroPodeTerNoMaximo100TagsRule`, `QuadroPodeTerNoMaximo1000CartoesRule`).
- Quando o método precisa do estado de **outra instância do mesmo agregado** (o último cartão da coluna, os vizinhos ao mover), receba a instância e leia o campo privado dela (`ultimoCartaoDaColuna?._posicao`). Não exponha o estado numa propriedade pública.
- Coleção de ids de outro agregado: `private readonly List<TagId> _tagIds = [];`, alterada só pelos métodos do agregado.
- O agregado não conhece o tenant (ADR 0033).

## Entidade filha

```csharp
public sealed class Filha : Entity
{
    private string _valor;

    private Filha()
    {
    }

    private Filha(string valor)
    {
        Id = new FilhaId(Guid.NewGuid());
        _valor = valor;
    }

    internal FilhaId Id { get; private set; }

    internal static Filha Criar(string valor) => new(valor);
}
```

- ✅ Sem membros públicos.
- Só o agregado cria e altera filhas. Eventos podem ser levantados na filha: o unit of work coleta de todas as entidades rastreadas.

## Value object

```csharp
public sealed record Cor : ValueObject
{
    private Cor(string valor)
    {
        Valor = valor;
    }

    public string Valor { get; }

    public static Cor Criar(string valor)
    {
        CheckRule(new CorDeveSerDaPaletaRule(valor));
        return new Cor(valor);
    }
}
```

- ✅ `sealed record`, imutável.
- ✅ Só construtores privados, com parâmetros que casam com as propriedades públicas (o EF Core usa esse construtor).
- A fábrica estática valida as regras.
- Enumerações de negócio com comportamento ou validação são VOs com `Valor` string e instâncias estáticas.
- Lista fixa sem comportamento (as colunas do quadro): `enum` simples (`Coluna`), gravado como texto. O validator confere o nome exato, porque `Enum.Parse` aceita número e lista separada por vírgula, e o agregado confere `Enum.IsDefined` como segunda proteção (`ColunaDeveExistirNoQuadroRule`).
- O domínio não usa pacotes de terceiros. Um algoritmo de que o VO precisa fica dentro dele (`Posicao`, ADR 0039).

## Id tipado

```csharp
public sealed record TagId : TypedIdValueBase
{
    public TagId(Guid value)
        : base(value)
    {
    }
}
```

- ✅ `sealed`, nome termina em `Id`. A conversão para `uuid` é automática no EF (`ModuleDbContext`).

## Evento de domínio

```csharp
public sealed record TagExcluidaDomainEvent(TagId TagId) : DomainEventBase;
```

- ✅ `sealed`, imutável, sufixo `DomainEvent`.
- Nome no particípio passado, fato de negócio (`CartaoMovido`, `TagExcluida`). Pode conter ids tipados; prefira primitivos para o resto.
- Quem reage é um `IDomainEventHandler<T>` na mesma transação (ADR 0021, 0034).

## Regra de negócio

```csharp
public sealed class NomeDaTagDeveSerUnicoNoQuadroRule : IBusinessRule
{
    private readonly IVerificadorDeNomeDeTag _verificador;
    private readonly string _nome;
    private readonly TagId? _excetoTag;

    internal NomeDaTagDeveSerUnicoNoQuadroRule(IVerificadorDeNomeDeTag verificador, string nome, TagId? excetoTag)
    {
        _verificador = verificador;
        _nome = nome;
        _excetoTag = excetoTag;
    }

    public string Message => $"Já existe uma tag chamada '{_nome}' neste quadro.";

    public bool IsBroken() => _verificador.EstaEmUso(_nome, _excetoTag);
}
```

- ✅ `sealed`, sufixo `Rule`, construtor não público.
- Nome = a invariante em afirmação (`...DeveSer...`, `...NaoPodeSer...`). Uma regra, um motivo. Mensagem em português, pronta para o usuário.

## Repositório

```csharp
public interface ITagRepository
{
    Task AdicionarAsync(Tag tag, CancellationToken cancellationToken);

    Task<Tag> ObterPorIdAsync(TagId tagId, CancellationToken cancellationToken);

    void Remover(Tag tag);
}
```

- ✅ Interface, só para aggregate root, nome `I{Agregado}Repository`.
- `ObterPorIdAsync` lança `NotFoundException` quando não acha (a API devolve 404, inclusive para id de outra conta).
- Referência a outros agregados vinda do cliente (as tags de um cartão): o repositório do agregado referenciado tem `ObterPorIdsAsync`, que lança `NotFoundException` no primeiro id que não existe na conta. O handler passa para o agregado os ids dos objetos **carregados**, nunca os ids crus do command.
- `Remover` só para um agregado que tem método de exclusão: o handler chama `tag.Excluir()` (regras e `TagExcluidaDomainEvent`) e depois `tagRepository.Remover(tag)`. A remoção vai ao banco no `SaveChanges` do unit of work, junto com os efeitos do evento (decisão do usuário em 2026-12-11).
- Sem `Update` genérico, `SaveChanges`, `IQueryable` ou métodos de consulta para tela.

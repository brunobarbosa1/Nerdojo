# Convenções: camada de aplicação

Referência viva: `src/Modules/{Contas,Quadro}/Application`. Nomes seguem o ADR 0035, e o código não tem comentários.

## Pastas: uma por caso de uso

```
Application/
  AssemblyReference.cs
  Contracts/I{Modulo}Module.cs                 fachada (público)
  {Agregado}s/                                 ex.: Tags/
    {CasoDeUso}/                               ex.: CriarTag/
      {CasoDeUso}Command.cs                    público
      {CasoDeUso}CommandHandler.cs             internal sealed
      {CasoDeUso}CommandValidator.cs           internal sealed
    Obter{Algo}/                               ex.: ObterTags/
      Obter{Algo}Query.cs                      público
      Obter{Algo}QueryHandler.cs               internal sealed
      {Algo}Dto.cs                             público
    {Fato}/                                    ex.: TagExcluida/ (efeito de um evento, mesma transação)
      {Fato}DomainEventHandler.cs              internal sealed
    {ImplementacaoDeServicoDeDominio}.cs       ex.: VerificadorDeNomeDeTag (internal sealed)
```

## Comando e handler

```csharp
public sealed record CriarTagCommand(string Nome, string Cor) : CommandBase<Guid>;

internal sealed class CriarTagCommandHandler(
    ITagRepository tagRepository,
    IVerificadorDeNomeDeTag verificador) : ICommandHandler<CriarTagCommand, Guid>
{
    public async Task<Guid> Handle(CriarTagCommand command, CancellationToken cancellationToken)
    {
        var quantidadeDeTagsNoQuadro = await tagRepository.ContarAsync(cancellationToken);
        var tag = Tag.Criar(command.Nome, Cor.Criar(command.Cor), quantidadeDeTagsNoQuadro, verificador);

        await tagRepository.AdicionarAsync(tag, cancellationToken);
        return tag.Id.Value;
    }
}
```

O handler **só orquestra**: converte primitivos em tipos de domínio, carrega o agregado, chama um ou mais métodos **do mesmo agregado** e adiciona o agregado se for novo. Proibido no handler:

- `if` com regra de negócio (vai para o agregado como `Rule`);
- `SaveChanges`, transações, travas, log de entrada e saída, validação de formato (o pipeline faz). Em módulo por tenant, o pipeline abre a transação e pega a trava da conta antes do handler, então os commands de uma mesma conta rodam um por vez (ADR 0038): o handler pode ler e depois gravar (cota, unicidade, última posição) sem se preocupar com outro command da mesma conta;
- alterar mais de um agregado. Se a mudança em um agregado precisa refletir em outro, o primeiro emite um evento de domínio e um `IDomainEventHandler` faz o resto na mesma transação (ADR 0021, 0034);
- chamar outro módulo. Módulos não se conhecem (ADR 0034).
- Comandos, queries e requests nunca recebem `tenantId` (ADR 0033).

O pipeline registra como `Warning`, sem stack trace, o command recusado por validação, regra de negócio, índice único ou id não encontrado (respostas 400, 409 e 404, que um cliente consegue provocar à vontade). Qualquer outra exceção é `Error` com stack trace.

Primary constructors em handlers e serviços: nunca reatribua os parâmetros.

## Validator

Valida **formato** (obrigatório, tamanho, faixa), com os mesmos limites do domínio e das colunas. Invariantes de negócio continuam no domínio. Mensagens em português.

Valores de uma lista fixa (a paleta de `Cor`) também são conferidos no validator, para responder 400; a regra de domínio continua como segunda proteção.

Todo texto livre que vai para o banco ou para uma mensagem de regra usa `WithoutControlCharacters()` (`BuildingBlocks.Application.Validation`): o PostgreSQL recusa NUL (seria 500), e uma quebra de linha numa mensagem de regra forja uma linha de log. Texto de várias linhas que nunca entra em mensagem de regra nem em log (a descrição do cartão) usa `WithoutControlCharactersExceptLineBreaksAndTabs()`.

Listas vindas do cliente têm tamanho máximo e proibição de repetidos no validator (as tags do cartão): assim a requisição é recusada com 400 antes de qualquer consulta ao banco.

A resposta traz os erros de todos os campos de uma vez, um por campo: `RuleLevelCascadeMode = CascadeMode.Stop` no começo do construtor e **um único** `RuleFor` por campo, com tudo encadeado. Dois `RuleFor` para o mesmo campo devolvem dois erros. Não use `ClassLevelCascadeMode`, que esconderia os erros dos outros campos.

Regras de formato usadas por mais de um command do mesmo agregado ficam numa classe estática `internal` na pasta do agregado (`Cartoes/CamposDeCartaoValidation`), com os limites lidos das constantes das regras de domínio. Com mais de um validator encadeado, ponha `WithMessage` depois de **cada** um: ele vale só para o validator imediatamente anterior.

```csharp
internal sealed class CriarTagCommandValidator : AbstractValidator<CriarTagCommand>
{
    public CriarTagCommandValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(command => command.Nome)
            .NotEmpty().WithMessage("O nome da tag deve ter entre 1 e 30 caracteres.")
            .MaximumLength(30).WithMessage("O nome da tag deve ter entre 1 e 30 caracteres.")
            .WithoutControlCharacters().WithMessage("O nome da tag não pode ter quebras de linha nem caracteres de controle.");
    }
}
```

## Consulta

Use `GetOpenConnectionAsync`: a espera por uma conexão do pool não pode prender thread (ADR 0040). `GetOpenConnection` é só para os verificadores chamados pelo domínio, que são síncronos.

```csharp
public sealed record ObterTagsQuery : IQuery<IReadOnlyList<TagDto>>;

internal sealed class ObterTagsQueryHandler(ISqlConnectionFactory sqlConnectionFactory)
    : IQueryHandler<ObterTagsQuery, IReadOnlyList<TagDto>>
{
    public async Task<IReadOnlyList<TagDto>> Handle(ObterTagsQuery query, CancellationToken cancellationToken)
    {
        const string sql = $"""
            SELECT tag.id AS "{nameof(TagDto.Id)}",
                   tag.nome AS "{nameof(TagDto.Nome)}",
                   tag.cor AS "{nameof(TagDto.Cor)}"
            FROM quadro.v_tags AS tag
            ORDER BY tag.nome
            """;
        var connection = await sqlConnectionFactory.GetOpenConnectionAsync(cancellationToken);
        var tags = await connection.QueryAsync<TagDto>(new CommandDefinition(sql, cancellationToken: cancellationToken));
        return tags.ToList();
    }
}
```

- Sempre `FROM {schema}.v_*` (views), nunca tabelas diretamente: é a view que filtra por tenant.
- Alias com `nameof` entre aspas duplas. Parâmetros Dapper, nunca concatenação nem interpolação de entrada.
- A conexão é do escopo da requisição: não dê `Dispose` nela.
- Retorno nulo para "não encontrado" (a API transforma em 404). Listas: `IReadOnlyList<T>`.
- DTO: `public sealed class` com `init`; strings `required`.

## Efeito de um evento de domínio

```csharp
internal sealed class TagExcluidaDomainEventHandler(ICartaoRepository cartaoRepository)
    : IDomainEventHandler<TagExcluidaDomainEvent>
{
    public async Task Handle(TagExcluidaDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        foreach (var cartao in await cartaoRepository.ObterComTagAsync(domainEvent.TagId, cancellationToken))
        {
            cartao.RemoverTag(domainEvent.TagId);
        }
    }
}
```

- Roda dentro do unit of work do comando que levantou o evento, antes do `SaveChanges`: ou tudo é gravado, ou nada.
- Nome: `{Fato}DomainEventHandler`, `internal sealed`.
- Só consistência dentro do módulo. Efeitos fora da transação (e-mail, outro sistema) exigem reintroduzir o outbox (ADR 0034, "Como reintroduzir").

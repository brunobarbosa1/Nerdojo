# Convenções: estilo de código e nomes

Veja o ADR 0035.

## Linguagem

- **Inglês, por ser vocabulário de arquitetura:** camadas e pastas técnicas (`Domain`, `Application`, `Infrastructure`, `Tests`), building blocks (`Entity`, `ValueObject`, `TypedIdValueBase`, `IAggregateRoot`, `IBusinessRule`) e sufixos de padrão (`Command`, `CommandHandler`, `CommandValidator`, `Query`, `QueryHandler`, `Dto`, `DomainEvent`, `DomainEventHandler`, `Rule`, `Repository`, `EntityTypeConfiguration`, `Controller`, `Request`, `Module`, `Startup`, `CompositionRoot`, `Context`, `Permissions`). Nomes do .NET e das bibliotecas ficam como são.
- **Português, por ser a linguagem do negócio:** módulos, agregados e entidades, propriedades, métodos de domínio, enums e seus valores, regras, eventos, mensagens de erro, testes de segurança, rotas da API, schemas, tabelas, colunas e views, e os tipos de domínio do front.
- Identificadores **sem acento e sem cedilha**: `Cartao`, `Descricao`, `Posicao`, `cartoes`, `descricao`.
- Padrão **nome em português + sufixo em inglês**: `CriarCartaoCommand`, `CriarCartaoCommandHandler`, `ObterQuadroQuery`, `CartaoDto`, `CartaoMovidoDomainEvent`, `TituloDoCartaoDeveTerEntre1E100CaracteresRule`, `ICartaoRepository`, `CartoesController`, `CartaoId`.
- Métodos de domínio são verbos no infinitivo: `cartao.MoverPara(...)`, `cartao.Editar(...)`, `tag.Renomear(...)`.
- `tenant_id` continua em inglês (conceito de infraestrutura, ADR 0033).
- A documentação do projeto é em português.

## Sem comentários

- Nenhum comentário em `.cs`, `.sql`, `.sh` (fora o shebang), `.props`, `.csproj` e, no front, `.ts`/`.tsx`: sem `//`, `/* */`, `///` e `--`.
- Se um trecho precisa de explicação, mude o nome ou extraia um método. Se a explicação é uma decisão, ela vai para um ADR.
- Podem ter comentários os arquivos de configuração: `.editorconfig`, `.yml`, `docker-compose.yml`, `.gitignore` e `stylecop.json`.
- ✅ A guarda `SourceFiles_HaveNoComments` falha com `arquivo:linha` de cada comentário em `.cs` e `.sql` de `Backend/src`.

## Geral

- File-scoped namespaces; usings fora do namespace, `System` primeiro.
- Visibilidade mínima: `private` → `internal` → `public` só na borda (contratos, comandos, consultas, DTOs, eventos, tipos de domínio usados por Application).
- Classes `sealed` por padrão. Herança só a partir dos BuildingBlocks.
- Campos privados `_camelCase`; constantes e `static readonly` em PascalCase.
- Sempre chaves em `if`/`foreach`. Sem `#region`.
- `CancellationToken cancellationToken` como último parâmetro em todo método assíncrono público, repassado até o fim.
- Ordem dos membros: constantes, campos estáticos, campos, construtores, propriedades, métodos públicos, métodos privados.

## Sufixos obrigatórios (✅ verificados)

| Tipo | Sufixo | Exemplo |
|---|---|---|
| Evento de domínio | `DomainEvent` | `CartaoMovidoDomainEvent` |
| Regra | `Rule` | `TituloDoCartaoDeveTerEntre1E100CaracteresRule` |
| Id tipado | `Id` | `CartaoId` |
| Comando | `Command` | `CriarCartaoCommand` |
| Consulta | `Query` | `ObterQuadroQuery` |
| Handlers | `CommandHandler`, `QueryHandler`, `DomainEventHandler` | `TagExcluidaDomainEventHandler` |
| Validator | `Validator` | `CriarCartaoCommandValidator` |
| Repositório | `I{Agregado}Repository` | `ICartaoRepository` |
| Configuração EF | `EntityTypeConfiguration` | `CartaoEntityTypeConfiguration` |
| DTO | `Dto` | `CartaoDto` |
| Linha lida pelo Dapper, interna à query | `Row` | `CartaoDoQuadroRow` |
| Controller | `{Recurso}Controller`, recurso no plural | `CartoesController` |
| Request HTTP | `Request` | `CriarCartaoRequest` |

## Linguagem ubíqua

Nomes de agregados, métodos, eventos e regras vêm de `docs/domain/glossary.md`. Se o termo não está lá, adicione-o (com definição) antes de usá-lo no código.

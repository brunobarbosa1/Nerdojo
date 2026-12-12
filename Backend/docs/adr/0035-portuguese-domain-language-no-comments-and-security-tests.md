# 0035. Linguagem do domínio em português, código sem comentários e só testes de segurança e de arquitetura

Data: 2026-12-11

Origem: plano do Kanban de Estudos, seção 4 ("Linguagem e estilo do código" e "Testes de segurança"). **Nova.**

## Status

Aceito (ajustado por ADR 0039, que abre uma exceção para o teste da `Posicao`). Substitui [0027](0027-testing-strategy.md).

## Contexto

- O negócio é discutido em português (quadro, cartão, coluna, tag), mas o template nasce em inglês. Traduzir o negócio para o código em inglês afasta o código da linguagem ubíqua.
- Ao mesmo tempo, o vocabulário de arquitetura (`Command`, `Repository`, `DomainEvent`...) é o mesmo dos ADRs, dos skills e da literatura, e traduzi-lo atrapalharia.
- Comentários envelhecem sem que o compilador perceba. Neste projeto, o porquê das decisões já mora nos ADRs.
- É um projeto pessoal de estudo. O maior risco não é uma regra de negócio errada, que aparece na hora em que se usa o quadro, e sim uma falha de segurança: uma conta ver ou alterar o quadro de outra, sessão mal protegida, abuso no login.

## Opções consideradas

1. **Tudo em inglês, com comentários e a pirâmide de testes do template.** Prós: segue o template. Contras: o código se afasta da linguagem do negócio, e o esforço de teste vai para onde o risco é menor.
2. **Tudo em português.** Contras: sufixos de padrão e building blocks deixam de casar com a literatura, os ADRs e os testes de arquitetura.
3. **Domínio em português e arquitetura em inglês, sem comentários, e testes só onde o risco é alto (segurança) ou onde o padrão precisa ser garantido (arquitetura).** Escolhida.

## Decisão

### Linguagem

- **Inglês, por ser vocabulário de arquitetura:** as camadas e pastas técnicas (`Domain`, `Application`, `Infrastructure`, `Tests`), os building blocks (`Entity`, `ValueObject`, `TypedIdValueBase`, `IAggregateRoot`, `IBusinessRule`) e os sufixos de padrão (`Command`, `CommandHandler`, `CommandValidator`, `Query`, `QueryHandler`, `Dto`, `DomainEvent`, `DomainEventHandler`, `Rule`, `Repository`, `EntityTypeConfiguration`, `Controller`, `Request`, `Module`, `Startup`, `CompositionRoot`, `Context`, `Permissions`). Nomes do .NET e das bibliotecas ficam como são.
- **Português, por ser a linguagem do negócio:** módulos, agregados e entidades, propriedades, métodos de domínio, enums e seus valores, regras, eventos, mensagens de erro, testes de segurança, rotas da API, schemas, tabelas, colunas e views, e os tipos de domínio do front.
- Identificadores sem acento e sem cedilha: `Cartao`, `Descricao`, `Posicao`, `cartoes`.
- **Nome em português + sufixo em inglês:** `CriarCartaoCommand`, `CriarCartaoCommandHandler`, `ObterQuadroQuery`, `CartaoDto`, `CartaoMovidoDomainEvent`, `TituloDoCartaoNaoPodeSerVazioRule`, `ICartaoRepository`, `CartoesController`, `CartaoId`.
- Métodos de domínio são verbos no infinitivo: `cartao.MoverPara(...)`, `cartao.Editar(...)`, `tag.Renomear(...)`.
- `tenant_id` continua em inglês, porque é conceito de infraestrutura (ADR 0033).
- Migrations têm nome em português, porque descrevem schema e tabelas do domínio: `0001_criar_schema.sql`, `0002_criar_tabela_tags.sql`.

### Código sem comentários

- Nenhum comentário em nada que é compilado ou executado: `.cs`, `.sql`, `.sh` (fora o shebang), `.props`, `.csproj` e, no front, `.ts`/`.tsx`. Isso inclui `//`, `/* */`, `///` e `--`.
- Podem ter comentários os arquivos de configuração: `.editorconfig`, `.yml`, `docker-compose.yml`, `.gitignore` e `stylecop.json`.
- Quando um trecho precisa de explicação, troque o nome ou extraia um método. Se a explicação for uma decisão, ela vai para um ADR.
- Documentação XML não é exigida: `GenerateDocumentationFile=false`, e as regras `DocumentationRules` e `SA0001` do StyleCop estão desligadas no `.editorconfig` (ADR 0030).
- **Guarda automática:** `SourceFiles_HaveNoComments`, em `src/Tests/ArchTests/SourceComments`, percorre os `.cs` e `.sql` de `Backend/src` (sem `bin`/`obj`) e falha listando `arquivo:linha` de cada comentário.
  - C#: Roslyn (`Microsoft.CodeAnalysis.CSharp`, versão fixa em `Directory.Packages.props`, referenciado só no projeto ArchTests). Procura trivia de comentário de linha, de bloco e de documentação.
  - SQL: um scanner que ignora strings (`'...'` com `''`), identificadores entre aspas (`"..."`) e corpos dollar-quoted (`$tag$...$tag$`), e entende comentários de bloco aninhados, como no PostgreSQL. O scanner tem testes próprios.
  - O hook `.sh` e os `.props`/`.csproj` não têm guarda automática; o `/ddd-review` confere.

### Testes: só de segurança e de arquitetura

| Tipo | Onde | O que garante |
|---|---|---|
| Arquitetura | `Modules/{M}/Tests/ArchTests` (herda `ModuleArchitectureTestsBase`) e `src/Tests/ArchTests` | Camadas, estilo de classes, fronteiras entre módulos e código sem comentários. A partir da B1, também `[HasPermission]` ou `[AllowAnonymous]` em toda action (hoje garantido na inicialização pelo `EndpointsPermissionGuard`) |
| Segurança | `Modules/{M}/Tests/IntegrationTests/Seguranca/` | A lista da seção 4 do plano ("Testes de segurança"): isolamento entre contas, sessão e cookie, autenticação, rate limit e headers de proxy |

- Não há testes unitários nem testes de integração de funcionalidade. Os módulos não têm projeto `UnitTests`. O front não tem testes.
- Os testes de segurança rodam contra PostgreSQL real (Testcontainers), pela fachada do módulo ou pela API. Não há mocks.
- Da infraestrutura de testes do template ficam só `PostgresTestDatabase`, `TenantScopedFacade`, `TenantIsolationAssertions` e `ExecutionContextMock`. Saíram `DomainTestBase`, `DomainEventsTestHelper`, `BusinessRuleAssertions`, `EventsBusMock`, `Probing/` e o NSubstitute.
- Nomes: os testes de segurança seguem `Metodo_Cenario_ResultadoEsperado` em português (`ObterQuadro_DeOutraConta_NaoRetornaCartoes`). Os testes de arquitetura validam regras de arquitetura e mantêm os nomes em inglês da base do template.
- Ao fim de cada fase, o agente `security-reviewer` revisa o diff e aponta os testes de segurança que faltam.
- Frameworks: NUnit 4 (`Assert.That`), NetArchTest e Testcontainers.

## Consequências

- O código fala a língua do negócio, e os padrões continuam reconhecíveis pelo sufixo.
- Sem comentários desatualizados. Em troca, nomes ruins não têm onde se esconder, e um nome longo e explícito é preferível a um curto com comentário.
- **Regras de negócio não têm teste automatizado.** Uma regressão em, por exemplo, o cálculo de posição ou o limite de 10 tags só aparece no uso, no roteiro curl de cada fase ou no `/ddd-review`. Esse risco é aceito para este projeto.
- A atenção dos testes vai para o que mais custaria errar: isolamento entre contas e sessão.
- Os skills que geram código usam exemplos em português e não geram testes unitários.

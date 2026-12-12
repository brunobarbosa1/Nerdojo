# Kanban de Estudos: plano e prompts

Plano para criar o projeto a partir do template `mmddd` (1.1.0) e guiar o Claude Code.

- **Pasta do monorepo:** `~/dev/projects/kanban-study`
- **Backend (solução e class libraries):** `Service.Kanban.Study`
- **Frontend (pacote npm):** `kanban-study`

## 1. Decisões tomadas

| Tema | Decisão |
|---|---|
| Dados | Backend .NET 10 + PostgreSQL. O navegador só exibe |
| Repositório | Monorepo: `Backend/` (gerado pelo template) e `Frontend/` |
| Usuários | Várias pessoas, cada uma com o próprio quadro: `--multitenant`, um usuário = um tenant |
| Login | E-mail e senha próprios, cadastro aberto. ASP.NET Core Identity no módulo Contas |
| E-mail | Confirmação do e-mail antes do primeiro login, "esqueci a senha" e troca de senha (B6, ADR 0041). As respostas nunca revelam se um e-mail tem conta |
| Sessão | JWT do template, entregue num **cookie httpOnly** (`SameSite=Strict`, `Secure` fora de dev). Front e API no mesmo domínio, sem CORS e sem token no JavaScript |
| Colunas | Fixas: Quero aprender, Estudando, Dominei (`QueroAprender`, `Estudando`, `Dominei`). A coluna é um atributo do cartão |
| Movimento | Livre, em qualquer direção (pode voltar e pular) |
| Ordem | Reordenar dentro da coluna e entre colunas, com a posição salva no backend |
| Cartão | Título, descrição e tags. Criar, editar, excluir (com confirmação) |
| Tags | Livres, criadas na hora, com cor. Renomear, mudar cor e excluir; excluir remove a tag dos cartões, com aviso da quantidade |
| Filtro | Quadro filtrável por tag |
| Front | React + Vite + TypeScript, dnd-kit, shadcn/ui + Tailwind, TanStack Query |
| Testes | **Só de segurança** (lista na seção 4, "Testes de segurança") + os **testes de arquitetura**, que garantem o padrão do código e alimentam o hook. Nada de unitários ou integração de funcionalidade (única exceção: o teste da `Posicao`, ADR 0039). Front sem testes |
| Segurança | Agente separado `security-reviewer` (`.claude/agents/`) revisa o diff ao fim de **toda** fase; bloqueantes são corrigidos antes de pedir aprovação |
| Deploy | Local com docker compose; VPS depois, com Nginx servindo o front e fazendo proxy de /api para a API, no mesmo domínio (TLS no Nginx) |
| Execução | Backend primeiro, por fases, com o agente narrando o que faz. A estrutura é aprovada antes de criar o projeto. Depois, o front |
| Template | Mantém só o que o projeto usa, mas preserva o padrão arquitetural. O que sair fica registrado num ADR que explica como reintroduzir |
| Idioma do código | Domínio em **português** (módulos, entidades, atributos, regras, eventos, rotas, tabelas e colunas). Conceitos de arquitetura em **inglês** (`Command`, `Query`, `Handler`, `DomainEvent`, `Rule`, `Repository`, `Controller`, `Entity`, `ValueObject`...). Detalhes na seção 4 |
| Comentários | **Nenhum comentário no código** (C#, SQL, TypeScript): nomes claros no lugar. A explicação do porquê fica nos ADRs e nas docs |

## 2. Estrutura do monorepo

```
kanban-study/
├── CLAUDE.md                  ← índice: aponta para Backend/CLAUDE.md e Frontend/CLAUDE.md
├── .claude/                   ← skills e agentes do backend, movidos para a raiz; hook entra em Backend/
├── .github/workflows/ci.yml   ← dois jobs: backend (working-directory: Backend) e frontend
├── docker-compose.yml         ← postgres (+ api e nginx na fase de deploy)
├── Backend/
│   ├── Service.Kanban.Study.slnx  global.json  Directory.*.props  .editorconfig
│   ├── CLAUDE.md  docs/adr  docs/conventions  docs/domain
│   └── src/
│       ├── API/Service.Kanban.Study.API/                 ← controllers de Contas e Quadro
│       ├── BuildingBlocks/{Domain,Application,Infrastructure,Testing}
│       ├── Modules/Contas/{Domain,Application,Infrastructure,Tests}   ← global
│       ├── Modules/Quadro/{Domain,Application,Infrastructure,Tests}   ← tenant-scoped
│       └── Tests/ArchTests
└── Frontend/                  ← Vite + React (fase de front)
```

## 3. O que sai do template (poda)

Não existe comunicação assíncrona entre módulos: criar conta não precisa avisar o quadro, porque o quadro de um tenant novo simplesmente começa vazio.

**Sai:**
- O módulo Catalog de exemplo, inteiro, com os controllers e as docs dele.
- Os projetos `IntegrationEvents` dos módulos.
- `InMemoryEventsBus`, outbox, inbox, internal commands (`ICommandsScheduler`, `InternalCommandBase`), notificações de domínio que vão para o outbox, e o processamento em background (`ModuleBackgroundProcessing`, a parte de processamento do `ModulesHostedService`, `ProcessingLock`, `PendingMessages`).
- O envio de e-mail (`IEmailSender` e `LoggingEmailSender`). Voltou na B6 com outra forma (ADR 0041).
- O skill `event-sourced-module` e o ADR 0028.
- O skill `new-integration-event`.
- O template `mmddd-module`: o skill `new-module` passa a copiar o esqueleto do Quadro.

**Fica:**
- Módulos com fachada, Clean Architecture na escrita e CQRS (EF Core na escrita, Dapper + views na leitura).
- O pipeline de comandos próprio (validação, handler, unidade de trabalho).
- **Eventos de domínio com handlers síncronos dentro do módulo**, na mesma transação. Exemplo: `TagExcluidaDomainEvent` remove a tag dos cartões.
- Regras de negócio (`IBusinessRule`), ids tipados e value objects.
- Migrations SQL embutidas, schema por módulo, multi-tenant (ADR 0033), JWT + permissões e ProblemDetails.
- Testes de arquitetura (ajustados à poda), StyleCop e analyzers, CI e a camada `.claude`.
- Da infraestrutura de testes do template, só o necessário para os testes de segurança: `PostgresTestDatabase`, `TenantScopedFacade` e `TenantIsolationAssertions`. Saem os helpers de testes de domínio e de integração funcional que não forem usados.

**Documentação:** o ADR 0034 ("Sem mensageria assíncrona") substitui o 0014, 0015, 0020 e 0024 e ajusta o 0021. Ele diz o que saiu e como reintroduzir a partir do template mmddd 1.1.0, para quando o projeto crescer.

## 4. Modelo de domínio

### Linguagem e estilo do código

**Inglês, por ser vocabulário de arquitetura:** os nomes das camadas e pastas técnicas (`Domain`, `Application`, `Infrastructure`, `Tests`), os building blocks (`Entity`, `ValueObject`, `TypedIdValueBase`, `IAggregateRoot`, `IBusinessRule`) e os sufixos de padrão (`Command`, `CommandHandler`, `CommandValidator`, `Query`, `QueryHandler`, `Dto`, `DomainEvent`, `DomainEventHandler`, `Rule`, `Repository`, `EntityTypeConfiguration`, `Controller`, `Request`, `Module`, `Startup`, `CompositionRoot`, `Context`, `Permissions`). Os nomes do .NET e das bibliotecas também ficam como são.

**Português, por ser a linguagem do negócio:** o nome dos módulos, dos agregados e entidades, das propriedades, dos métodos de domínio, dos enums e seus valores, das regras, dos eventos, das mensagens de erro, dos testes, das rotas da API, dos schemas, tabelas, colunas e views do banco, e dos tipos de domínio do front.

**Regras práticas:**
- Identificadores sem acento e sem cedilha: `Cartao`, `Descricao`, `Posicao`, `cartoes`, `descricao`.
- O padrão é **nome em português + sufixo em inglês**: `CriarCartaoCommand`, `CriarCartaoCommandHandler`, `ObterQuadroQuery`, `CartaoDto`, `CartaoMovidoDomainEvent`, `TituloDoCartaoNaoPodeSerVazioRule`, `ICartaoRepository`, `CartoesController`, `CartaoId`.
- Métodos de domínio são verbos no infinitivo: `cartao.MoverPara(...)`, `cartao.Editar(...)`, `tag.Renomear(...)`.
- Testes: `Metodo_Cenario_ResultadoEsperado` em português (`ObterQuadro_DeOutraConta_NaoRetornaCartoes`).
- `tenant_id` continua em inglês, porque é conceito de infraestrutura (ADR 0033).
- **Nenhum comentário** no código: sem `//`, `/* */`, `///` e `--` em SQL. Se um trecho precisa de explicação, mude o nome ou extraia um método. Decisões ficam nos ADRs.

### Testes de segurança

São os únicos testes de comportamento do projeto (com os de arquitetura e o `PosicaoTests`, exceção aprovada no ADR 0039). Ficam em `Tests/IntegrationTests/Seguranca/` de cada módulo e em `Tests/ArchTests`. Cada fase acrescenta os da sua parte.

| Onde | Teste |
|---|---|
| API (B1) | Toda rota sem cookie → 401; cookie com JWT adulterado, expirado ou de outra chave → 401 |
| API (B1) | Cookie de sessão com `HttpOnly` e `SameSite=Strict`; fora de Development, nome `__Host-access_token`, `Secure` e `Path=/`, sem `Domain`; o token nunca aparece no corpo da resposta |
| API (B2) | Corpo acima de 64 KB → 413 em qualquer rota |
| Contas (B1) | Login com e-mail inexistente e com senha errada → mesma resposta (status e mensagem) |
| Contas (B1) | 11ª tentativa de login no mesmo minuto e 6º cadastro na mesma hora, do mesmo IP → 429 |
| Contas (B1) | A senha não é gravada em texto em nenhuma tabela |
| Contas (ADR 0043) | Hash da senha com o custo mínimo; hash antigo é refeito no login sem derrubar sessões e sem restaurar uma senha trocada ao mesmo tempo |
| Contas (ADR 0043) | Chaves dos links cifradas no banco; chave em claro é ignorada; a API não sobe fora de Development sem um certificado válido |
| Quadro (B2-B4) | Outra conta não lê, não edita, não move e não exclui cartões e tags (→ 404); tag de outra conta num cartão → 404; vizinho de outra conta ao mover → 404 |
| Quadro (B2) | Toda view filtra por tenant (`TenantIsolationAssertions`); chamada sem tenant → `TenantNotResolvedException` |
| Quadro (B2-B4) | `tenantId` enviado no corpo ou na query é ignorado |
| API (B5) | Rajada de leituras de uma conta → zero 500 para outra conta |
| API (B5) | `X-Forwarded-For` só é aceito vindo do proxy; de outra origem, o rate limit usa o IP da conexão |
| Contas (B6) | Cadastro, reenviar e esqueci a senha → mesma resposta (corpo e status), exista o e-mail ou não |
| Contas (B6) | Login antes de confirmar o e-mail → mesma resposta do login inválido |
| Contas (B6) | Link de confirmação ou de redefinição reutilizado, vencido ou de outra conta → 400; link sempre com `App:UrlPublica`, mesmo com header `Host` forjado |
| API (B6) | Sessão anterior a um logout, uma troca ou uma redefinição de senha → 401 |
| Contas (B6) | Envios recusados pelo SMTP não atrasam o e-mail de outra pessoa; SMTP travado não muda a resposta |
| Contas (B6) | Limite de envios por hora na API inteira, com parte reservada para redefinir a senha; a resposta não muda |
| Contas (B6) | Logs dos fluxos de conta sem e-mail, senha ou token |
| Contas (B6) | 4º pedido de link na mesma hora para o mesmo e-mail, de IPs diferentes → 429 |
| ArchTests | Toda action tem `[HasPermission]` ou `[AllowAnonymous]`; nenhum comentário no código; regras de arquitetura do template |

### Contas (módulo global, schema `contas`)

- **`Conta`** (raiz): `ContaId` (é o **tenant id** do usuário), `Nome` (2 a 80), `Email` (único, normalizado em minúsculas) e `CriadaEm`.
- A credencial (hash de senha) fica no ASP.NET Core Identity, na infraestrutura do módulo, no schema `contas`. O domínio não conhece senha.
- **Regras:**
  - `SenhaDeveTerEntre8E128CaracteresRule`: senha de 8 a 128 caracteres.
  - `EmailNaoPodeEstarEmUsoRule`: o e-mail não pode estar em uso.
  - Login inválido devolve sempre a mesma mensagem ("E-mail ou senha inválidos"), sem dizer se o e-mail existe nem se falta confirmá-lo.
- **Sessão revogável (B6):** sair, trocar e redefinir a senha encerram as sessões existentes (ADR 0036).
- **Token:** claims `sub`, `tenant_id` (= `ContaId`) e `permission=Quadro.Gerenciar`. Validade de 12 horas. Vai no cookie `access_token` em Development e `__Host-access_token` fora dele (o prefixo impede que um subdomínio sobrescreva o cookie), e o JwtBearer lê o cookie (`OnMessageReceived`).
- **Limite de corpo:** 64 KB em todas as rotas (Kestrel), no lugar dos 30 MB padrão.
- **Rate limit:** login, 10 por minuto por IP; cadastro, 5 por hora por IP; os da B6 estão no ADR 0041.

### Quadro (módulo tenant-scoped, schema `quadro`)

- **`Cartao`** (raiz): `CartaoId`, `Titulo` (1 a 100), `Descricao` (até 2000, opcional), `Coluna` (enum `QueroAprender`, `Estudando`, `Dominei`), `Posicao` e `TagIds` (no máximo 10, sem repetição).
  - `Posicao` é um value object de **fractional indexing** (texto ordenável). Mover calcula uma posição entre os vizinhos, então só o cartão movido é gravado. Se o espaço entre duas posições acabar, a coluna é rebalanceada.
  - Métodos: `Criar` (entra no fim de "Quero aprender", ou na coluna escolhida), `Editar`, `MoverPara(coluna, antes?, depois?)` e `RemoverTag`.
  - Eventos: `CartaoCriadoDomainEvent`, `CartaoMovidoDomainEvent` (coluna de origem e de destino) e `CartaoExcluidoDomainEvent`. Por ora ninguém escuta, mas eles dão histórico e servem de ponto de expansão.
- **`Tag`** (raiz): `TagId`, `Nome` (1 a 30, **único no quadro, ignorando maiúsculas e minúsculas**) e `Cor` (value object com uma paleta fixa de 8 cores).
  - Métodos: `Renomear`, `AlterarCor` e `Excluir`. A exclusão emite `TagExcluidaDomainEvent`, e um handler no mesmo módulo e na mesma transação remove a tag de todos os cartões.
- **Regras:** um cartão só recebe tags do próprio quadro (o filtro de tenant garante isso); uma tag inexistente devolve 404.

### API

Todas as rotas exigem `Quadro.Gerenciar`, exceto as de acesso (cadastro, login, confirmar e-mail, reenviar confirmação, esqueci e redefinir a senha), que são anônimas.

| Método | Rota | Ação |
|---|---|---|
| POST | `/api/v1/contas/cadastro` | Cadastro: 202 sempre igual e um link por e-mail |
| POST | `/api/v1/contas/confirmar-email` | `{ conta, token, senha }` |
| POST | `/api/v1/contas/reenviar-confirmacao` | `{ email }`: 202 sempre igual |
| POST | `/api/v1/contas/esqueci-a-senha` | `{ email }`: 202 sempre igual |
| POST | `/api/v1/contas/redefinir-senha` | `{ conta, token, novaSenha }` |
| POST | `/api/v1/contas/trocar-senha` | `{ senhaAtual, novaSenha }`, logado |
| POST | `/api/v1/contas/login` | Login (define o cookie) |
| POST | `/api/v1/contas/logout` | Apaga o cookie e encerra as sessões da conta |
| GET | `/api/v1/contas/atual` | Conta logada |
| GET | `/api/v1/quadro?tagIds=...` | As 3 colunas com os cartões em ordem e as tags de cada cartão |
| POST | `/api/v1/cartoes` | Criar cartão (titulo, descricao, tagIds, coluna opcional) |
| PUT | `/api/v1/cartoes/{id}` | Editar título, descrição e tags |
| POST | `/api/v1/cartoes/{id}/mover` | `{ coluna, antesDeCartaoId?, depoisDeCartaoId? }` |
| DELETE | `/api/v1/cartoes/{id}` | Excluir cartão |
| GET | `/api/v1/tags` | Tags com a quantidade de cartões em cada uma (usada no aviso de exclusão) |
| POST | `/api/v1/tags` | Criar tag (nome, cor) |
| PUT | `/api/v1/tags/{id}` | Renomear ou mudar a cor |
| DELETE | `/api/v1/tags/{id}` | Excluir (remove dos cartões) |

## 5. Como começar (no Mac)

Já está pronto em `~/dev/projects`:

- `mmddd-template/`: o template completo (1.1.0).
- `kanban-study/`: o monorepo, com `Backend/` gerado do template (`Service.Kanban.Study`, variante multi-tenant), `.claude/` e `.github/` na raiz (hook e CI já apontando para `Backend/`), `docker-compose.yml` na raiz, `CLAUDE.md` índice e `Frontend/` vazio.

```bash
# 1. Registra o template no dotnet (uma vez)
cd ~/dev/projects/mmddd-template && dotnet new install .

# 2. Confere o backend gerado antes de começar
cd ~/dev/projects/kanban-study
git init && git add . && git commit -m "chore: scaffold from mmddd template 1.1.0"
docker compose up -d
cd Backend && dotnet build -c Release && dotnet test && cd ..

# 3. Abre o Claude Code na raiz do monorepo
claude
```

Depois cole os prompts abaixo, **um por vez**, e só passe ao próximo quando a fase anterior estiver aprovada.

## 6. Prompts do backend

### Prompt 0: contexto (cole primeiro, uma vez)

```
Você vai construir comigo o "Kanban de Estudos", um monorepo com Backend .NET e Frontend React.
O plano completo, com todas as decisões já tomadas, está em PLANO-KANBAN-ESTUDOS.md, na raiz
desta pasta. Leia o arquivo inteiro antes de qualquer coisa. Ele é a fonte da verdade: não
reabra decisões que já estão lá. Se algo não estiver coberto, pergunte.

Forma de trabalho:
- Backend primeiro, por fases (B0 a B6). O front só começa depois que eu aprovar o backend.
- Trabalhe em loop dentro da fase: antes de cada passo, diga em uma linha o que vai fazer;
  depois, o resultado. Ao terminar a fase, rode build + testes, chame o agente
  security-reviewer sobre o diff da fase, corrija os bloqueantes que ele apontar, e só então
  mostre um resumo (arquivos, endpoints, testes, achados de segurança) e PARE, esperando meu ok.
- Testes: só os de segurança da seção 4 ("Testes de segurança") e os de arquitetura. Não crie
  testes unitários ou de integração de funcionalidade.
- Nunca enfraqueça um teste de arquitetura para passar no build. Se uma regra atrapalhar,
  explique e proponha um ADR.
- Commits pequenos e frequentes, com mensagens no padrão conventional commits.

Confirme que leu o plano, resumindo em 5 linhas o que vamos construir, e aguarde o prompt da fase B0.
```

### Prompt B0: poda do template

```
Fase B0: poda do template. O monorepo já foi gerado (seções 2 e 5 do plano): Backend/ veio do
template mmddd 1.1.0 com --multitenant, .claude/ e .github/ já estão na raiz, e o hook e o CI
já apontam para Backend/. Ainda existe o módulo Catalog de exemplo e toda a mensageria.

1. Antes de mudar qualquer coisa, mostre: a árvore atual de Backend/src, a árvore final
   pretendida (com Contas e Quadro vazios) e a lista exata do que sai e do que fica (seção 3).
   Aguarde meu ok.
2. Depois do ok, faça a poda uma parte por vez, compilando a cada uma: Catalog → projetos
   IntegrationEvents → e-mail → mensageria assíncrona (outbox, inbox, internal commands,
   event bus, background) → notificações de domínio. Os eventos de domínio continuam,
   despachados para IDomainEventHandler síncronos na mesma transação.
3. Remova todos os comentários do código que fica (C#, SQL, scripts): //, /* */, /// e --.
   Onde um comentário explicava algo que não está óbvio, melhore o nome em vez de comentar.
   Se a explicação for uma decisão de arquitetura, confirme que ela está no ADR correspondente.
   Ajuste o .editorconfig e o stylecop.json para não exigir documentação XML.
4. Ajuste os testes de arquitetura, as convenções, os skills (remova event-sourced-module e
   new-integration-event; new-module passa a copiar o esqueleto do Quadro; new-domain-event
   sem outbox) e o Backend/CLAUDE.md (comandos a partir de Backend/; docker compose na raiz).
   Remova o ADR 0028 e escreva:
   - ADR 0034 "Sem mensageria assíncrona", marcando 0014, 0015, 0020 e 0024 como substituídos
     e ajustando o 0021, com a seção "Como reintroduzir" apontando para o template mmddd 1.1.0
     em ~/dev/projects/mmddd-template;
   - ADR 0035 "Linguagem do domínio em português e código sem comentários", com as regras da
     seção 4 ("Linguagem e estilo do código"). Leve essas regras também para
     docs/conventions/code-style.md, para o Backend/CLAUDE.md (regras inegociáveis) e para os
     skills que geram código (new-aggregate, new-command, new-query, new-domain-event,
     new-business-rule, new-value-object, new-migration), com exemplos em português.
5. Crie os módulos Contas (global, schema contas) e Quadro (tenant-scoped, schema quadro)
   vazios, com a estrutura da seção 2: Domain, Application, Infrastructure e Tests
   (ArchTests e IntegrationTests, este só para os testes de segurança; sem projeto UnitTests).
   Remova do template os testes e helpers de teste funcional que não servirem aos testes de
   segurança (seção 3) e registre a estratégia "só testes de segurança + arquitetura" no ADR 0035.
6. Critério de pronto: `cd Backend && dotnet build -c Release` sem avisos, `dotnet test` verde,
   `grep -ri "catalog\|outbox\|inbox\|internalcommand" Backend/src` sem resultados e
   nenhum comentário nos .cs e .sql de Backend/src. Mostre a árvore final, faça o commit e pare.
```

### Prompt B1: Contas e login

```
Fase B1: módulo Contas (seção 4 do plano, "Contas"). Siga a seção "Linguagem e estilo do código".

- Domínio: agregado Conta (ContaId é o tenant id), regras de nome e de e-mail único.
- Infraestrutura: ASP.NET Core Identity no schema "contas" (migration SQL do template, nada
  de EF migrations) só para a credencial; a Conta de domínio fica no mesmo schema.
- Commands: CadastrarContaCommand (cria a Conta + credencial numa transação e já faz login) e
  EntrarCommand. Query: ObterContaAtualQuery.
- Emissão do JWT com sub, tenant_id e permission=Quadro.Gerenciar, validade de 12h, no cookie
  httpOnly "access_token" (SameSite=Strict; Secure fora de Development). Configure o JwtBearer
  para ler o cookie. Logout apaga o cookie.
- ContasController com os 4 endpoints da tabela da seção 4. Cadastro e login com
  [AllowAnonymous] e rate limit nativo (login 10/min por IP, cadastro 5/h por IP).
- Testes de segurança da B1 (seção 4, "Testes de segurança"): 401 sem cookie e com JWT
  adulterado/expirado, atributos do cookie, mesma resposta para e-mail inexistente e senha
  errada, 429 no rate limit e senha não gravada em texto.
- ADR 0036: autenticação por cookie com JWT e Identity no módulo Contas, registrando como
  limitação conhecida que o logout não revoga o token (evolução: security stamp ou token curto
  com refresh).
Pronto quando: build + testes verdes e um teste manual via curl (cadastro → atual → logout →
atual) mostrado no terminal. Pare e aguarde.
```

### Prompt B2: tags

```
Fase B2: Quadro, parte das tags (seção 4, "Quadro", agregado Tag).

- Limite de corpo de 64 KB em todas as rotas (Kestrel), com teste de segurança (413) subindo o
  Kestrel de verdade no WebApplicationFactory (UseKestrel); se não for viável, teste que o limite
  está configurado.
- Agregado Tag com as regras (nome de 1 a 30, único no quadro ignorando maiúsculas e minúsculas;
  Cor como value object com a paleta fixa de 8 cores).
- Migration: tabela quadro.tags com tenant_id, índice único (tenant_id, lower(nome)) e a view
  v_tags filtrando por current_setting('app.tenant_id'), seguindo o ADR 0033.
- Commands CriarTagCommand, EditarTagCommand (nome e cor) e ExcluirTagCommand.
  Query ObterTagsQuery, por enquanto com quantidadeDeCartoes = 0 (o cartão chega na B3).
- TagsController (GET, POST, PUT, DELETE) com [HasPermission(QuadroPermissions.Gerenciar)].
- Testes de segurança do módulo (TenantIsolationTests): outra conta não vê nem altera tags,
  toda view filtra por tenant, chamada sem tenant falha e tenantId enviado pelo cliente é ignorado.
Pronto quando: build + testes verdes e curl criando, renomeando, listando e excluindo uma tag
com o cookie da B1. Pare e aguarde.
```

### Prompt B3: cartões

```
Fase B3: Quadro, parte dos cartões: criar, editar, excluir (seção 4, agregado Cartao).

- Agregado Cartao: Titulo, Descricao, Coluna, até 10 tags sem repetição e o value object
  Posicao (fractional indexing, incluindo o rebalanceamento), com o algoritmo implementado no
  próprio value object, sem pacote, e um arquivo de teste dele (ADR 0039).
- Eventos CartaoCriadoDomainEvent e CartaoExcluidoDomainEvent. Tag excluída: handler de
  TagExcluidaDomainEvent, síncrono e na mesma transação, remove a tag dos cartões. Atualize
  ObterTagsQuery com a quantidade real de cartões.
- Migration: quadro.cartoes com tenant_id e as tags do cartão na coluna tag_ids (uuid[], sem
  tabela filha), a view v_cartoes filtrada por tenant e a v_tags com a quantidade de cartões.
- Commands CriarCartaoCommand (entra no fim da coluna indicada, padrão QueroAprender),
  EditarCartaoCommand e ExcluirCartaoCommand.
- CartoesController: POST, PUT e DELETE.
- Testes de segurança: outra conta não lê, edita nem exclui cartões; tag de outra conta num
  cartão → 404.
Pronto quando: build + testes verdes e curl criando um cartão com tags, editando e excluindo.
Pare e aguarde.
```

### Prompt B4: quadro, mover e filtrar

```
Fase B4: o quadro em si.

- MoverCartaoCommand(cartaoId, coluna, antesDeCartaoId?, depoisDeCartaoId?): qualquer direção
  entre colunas e reordenação dentro da coluna, gravando só o cartão movido (Posicao entre os
  vizinhos; rebalanceamento da coluna quando necessário). Evento CartaoMovidoDomainEvent.
- Regras: os vizinhos precisam estar na coluna de destino; mover para a mesma posição não faz nada.
  Os vizinhos não precisam ser consecutivos (com o filtro ligado há cartões ocultos entre eles):
  o cartão entra logo depois do depoisDe. Sem vizinhos, vai para o fim da coluna.
- ObterQuadroQuery(tagIds?): as 3 colunas, sempre presentes mesmo vazias, com os cartões em
  ordem de Posicao e as tags de cada cartão (id, nome, cor). Com filtro, aparecem só os
  cartões que têm pelo menos uma das tags.
- QuadroController (GET /api/v1/quadro) e POST /api/v1/cartoes/{id}/mover.
- Testes de segurança: outra conta não move cartões; vizinho de outra conta ao mover → 404;
  o filtro por tag nunca traz cartões de outra conta.
- Valide o comportamento (mover, reordenar, rebalancear, filtrar) pelo roteiro curl abaixo, não
  por testes automatizados.
Pronto quando: build + testes verdes e um roteiro curl que cria 3 cartões, move entre as
colunas e mostra o GET /api/v1/quadro antes e depois. Pare e aguarde.
```

### Prompt B5: fechamento do backend

```
Fase B5: fechar o backend antes do front.

- docker-compose.yml da raiz com postgres + api (Dockerfile multi-stage em Backend/), com a
  migration rodando no start (Database:MigrateOnStartup).
- OpenAPI funcionando em Development e um arquivo Backend/requests.http com todos os endpoints
  em ordem de uso (cadastro, login, tags, cartões, mover, quadro, logout).
- Rode /ddd-review no código dos dois módulos e corrija o que for apontado, incluindo nomes fora
  da convenção da seção 4 e comentários que tenham sobrado.
- ForwardedHeaders confiando só no container do Nginx (X-Forwarded-For e X-Forwarded-Proto),
  para o rate limit enxergar o IP real do cliente.
- Condição de saída da fase: uma conta não degrada as outras (ADR 0038). Limite os pools de
  conexão (a soma abaixo do max_connections do PostgreSQL) e a concorrência de leituras por
  conta. Pool esgotado responde 503 com Retry-After, nunca 500. Teste de segurança: rajada de
  leituras de uma conta e zero 500 para a outra.
  O limite de leituras é de concorrência e segura a vaga até o fim da resposta (leitor lento de um
  GET /quadro de conta cheia consome memória, não conexão). O teste usa GET /quadro com 1000
  cartões grandes e um caso de leitor lento. Limite de memória no container da API.
- Atualize docs/domain (glossário, modules/contas.md e modules/quadro.md) e o CLAUDE.md.
- `dotnet build -c Release` sem avisos e testes verdes; suba com docker compose e execute o
  requests.http de ponta a ponta mostrando as respostas.
Mostre o resumo final do backend (endpoints, testes, ADRs novos) e pare.
```

### Prompt B6: contas, e-mail e recuperação de senha

```
Fase B6: confirmação de e-mail, esqueci a senha e troca de senha, antes do front.

1. Confirmação de e-mail: o cadastro responde sempre igual ("Enviamos um link para o seu e-mail"),
   sem cookie e sem 409. Se o e-mail já existe, o dono recebe um aviso. Login só depois de
   confirmar, com a mesma resposta genérica de login inválido. Reenviar com resposta genérica.
2. Esqueci a senha: resposta sempre igual. Token de uso único, 1 h; confirmação, 24 h.
3. Trocar senha (logado): exige a senha atual.
4. Trocar ou redefinir a senha invalida as sessões existentes (security stamp no JWT, conferido a
   cada requisição com cache curto). Atualize o ADR 0036.
5. Envio fora da requisição: fila em memória na API (Channel + BackgroundService).
6. Links montados com App:UrlPublica, nunca com o header Host.
7. Chaves do Data Protection no PostgreSQL.
8. Rate limit em esqueci, reenviar e redefinir: por IP e por e-mail.
9. SMTP por configuração e segredos por variável de ambiente. Mailpit no override.
10. Testes de segurança da tabela da seção 4.
11. Atualize a especificação do front.
Confirmar o e-mail pede a senha da conta. A API também passa a seguir a seção 9 da especificação
do front (paleta, formato do quadro e erros por campo).
Ao fim: security-reviewer, ensaio em modo produção, resumo e pare.
```

## 7. Prompts do front (depois do backend aprovado)

### Prompt F1: estrutura do front

```
Fase F1: Frontend. Leia de novo as seções 1 e 4 do plano.

- Frontend/ com Vite + React + TypeScript (strict), Tailwind, shadcn/ui, TanStack Query,
  React Router e dnd-kit. ESLint + Prettier, com uma regra de lint que proíbe comentários.
  Sem testes automatizados no front.
- Proxy do Vite: /api → http://localhost:5080. Assim o cookie funciona como em produção,
  no mesmo domínio.
- Camada de API tipada (fetch com credentials: "include"), tipos espelhando os DTOs do backend
  e tratamento de ProblemDetails (400 com erros por campo, 401 leva ao login, 404, 409).
- Frontend/CLAUDE.md com as convenções (pastas por feature, sem lógica de negócio no front,
  textos em pt-BR, tipos e funções do domínio em português como no backend, sem comentários). Atualize o CLAUDE.md da raiz e o CI com o job do front (lint e build).
- Telas de cadastro e login, com rota protegida.
Pronto quando: npm run build e lint verdes; cadastro e login funcionando contra a API
local. Pare e aguarde.
```

### Prompt F2: quadro com drag and drop

```
Fase F2: o quadro.

- Quadro com as 3 colunas (Quero aprender, Estudando, Dominei), cartões com título, trecho da
  descrição e chips de tags coloridas.
- dnd-kit: arrastar entre colunas e reordenar dentro da coluna, funcionando com mouse, toque
  e teclado. Atualização otimista: move na hora, chama POST /api/v1/cartoes/{id}/mover com
  antesDeCartaoId/depoisDeCartaoId e desfaz com um toast se der erro.
- As alterações saem uma por vez: todas as mutations do quadro usam o mesmo escopo do TanStack
  Query (scope: { id }), porque a API enfileira as alterações de cada conta e responde 429 acima
  de 20 em espera (ADR 0038). No 429, espere o Retry-After e tente de novo.
- Criar cartão (botão em cada coluna), editar em um painel lateral e excluir com confirmação.
- Tags: campo com autocomplete que cria a tag na hora se ela não existir; gerenciador de tags
  (renomear, mudar a cor, excluir com o aviso "será removida de N cartões").
- Filtro por tag no topo do quadro (repita a chave: tagIds=a&tagIds=b; com tagIds[] a API ignora
  o filtro).
- Layout clean e responsivo (no celular, as colunas viram abas ou rolagem horizontal), com
  estados de carregando, vazio e erro.
Pronto quando: build e lint verdes e o fluxo completo funcionando no navegador. Pare e aguarde.
```

### Prompt F3: deploy completo

```
Fase F3: compose completo e endurecimento para a VPS.

- docker-compose.yml com postgres + api + nginx (build estático do front servido pelo Nginx,
  com /api passando para a API), pronto para a VPS. Postgres sem porta exposta fora do compose
  em produção; segredos (senha do banco, chave do JWT) por variáveis de ambiente, nunca no repo.
- Nginx com HTTPS, HSTS, X-Content-Type-Options, Referrer-Policy e Content-Security-Policy
  adequada ao front; envia X-Forwarded-For e X-Forwarded-Proto para a API.
- Documente o deploy no README da raiz.
- CI rodando os testes do backend (segurança + arquitetura) e o lint/build do front.
- Rode o security-reviewer sobre o projeto inteiro (não só o diff) e corrija os bloqueantes.
Mostre o resumo final e pare.
```

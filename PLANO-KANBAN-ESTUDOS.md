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
| Login | E-mail e senha próprios, cadastro aberto. ASP.NET Core Identity no módulo Accounts |
| Sessão | JWT do template, entregue num **cookie httpOnly** (`SameSite=Strict`, `Secure` fora de dev). Front e API no mesmo domínio, sem CORS e sem token no JavaScript |
| Colunas | Fixas: Quero aprender, Estudando, Dominei (`ToLearn`, `Studying`, `Mastered`). Elas são o **status** do card |
| Movimento | Livre, em qualquer direção (pode voltar e pular) |
| Ordem | Reordenar dentro da coluna e entre colunas, com a posição salva no backend |
| Card | Título, descrição e tags. Criar, editar, excluir (com confirmação) |
| Tags | Livres, criadas na hora, com cor. Renomear, mudar cor e excluir; excluir remove a tag dos cards, com aviso da quantidade |
| Filtro | Quadro filtrável por tag |
| Front | React + Vite + TypeScript, dnd-kit, shadcn/ui + Tailwind, TanStack Query |
| Testes | Backend: os do template (unitários, arquitetura, integração). Front: Vitest + Playwright E2E |
| Deploy | Local com docker compose; VPS depois, com Caddy servindo front e API no mesmo domínio |
| Execução | Backend primeiro, por fases, com o agente narrando o que faz. A estrutura é aprovada antes de criar o projeto. Depois, o front |
| Template | Mantém só o que o projeto usa, mas preserva o padrão arquitetural. O que sair fica registrado num ADR que explica como reintroduzir |

## 2. Estrutura do monorepo

```
kanban-study/
├── CLAUDE.md                  ← índice: aponta para Backend/CLAUDE.md e Frontend/CLAUDE.md
├── .claude/                   ← skills e agentes do backend, movidos para a raiz; hook entra em Backend/
├── .github/workflows/ci.yml   ← dois jobs: backend (working-directory: Backend) e frontend
├── docker-compose.yml         ← postgres (+ api, web e caddy na fase de deploy)
├── Backend/
│   ├── Service.Kanban.Study.slnx  global.json  Directory.*.props  .editorconfig
│   ├── CLAUDE.md  docs/adr  docs/conventions  docs/domain
│   └── src/
│       ├── API/Service.Kanban.Study.API/                 ← controllers Accounts e Board
│       ├── BuildingBlocks/{Domain,Application,Infrastructure,Testing}
│       ├── Modules/Accounts/{Domain,Application,Infrastructure,Tests}   ← global
│       ├── Modules/Board/{Domain,Application,Infrastructure,Tests}      ← tenant-scoped
│       └── Tests/ArchTests
└── Frontend/                  ← Vite + React (fase de front)
```

## 3. O que sai do template (poda)

Não existe comunicação assíncrona entre módulos: criar conta não precisa avisar o quadro, porque o quadro de um tenant novo simplesmente começa vazio.

**Sai:**
- O módulo Catalog de exemplo, inteiro, com os controllers e as docs dele.
- Os projetos `IntegrationEvents` dos módulos.
- `InMemoryEventsBus`, outbox, inbox, internal commands (`ICommandsScheduler`, `InternalCommandBase`), notificações de domínio que vão para o outbox, e o processamento em background (`ModuleBackgroundProcessing`, a parte de processamento do `ModulesHostedService`, `ProcessingLock`, `PendingMessages`).
- O envio de e-mail (`IEmailSender` e `LoggingEmailSender`).
- O skill `event-sourced-module` e o ADR 0028.
- O skill `new-integration-event`.
- O template `mmddd-module`: o skill `new-module` passa a copiar o esqueleto do Board.

**Fica:**
- Módulos com fachada, Clean Architecture na escrita e CQRS (EF Core na escrita, Dapper + views na leitura).
- O pipeline de comandos próprio (validação, handler, unidade de trabalho).
- **Eventos de domínio com handlers síncronos dentro do módulo**, na mesma transação. Exemplo: `TagDeleted` remove a tag dos cards.
- Regras de negócio (`IBusinessRule`), ids tipados e value objects.
- Migrations SQL embutidas, schema por módulo, multi-tenant (ADR 0033), JWT + permissões e ProblemDetails.
- Testes de arquitetura (ajustados à poda), StyleCop e analyzers, CI e a camada `.claude`.

**Documentação:** o ADR 0034 ("Sem mensageria assíncrona") substitui o 0014, 0015, 0020 e 0024 e ajusta o 0021. Ele diz o que saiu e como reintroduzir a partir do template mmddd 1.1.0, para quando o projeto crescer.

## 4. Modelo de domínio

### Accounts (global)

- **`Account`** (raiz): `AccountId` (é o **tenant id** do usuário), nome (2 a 80), e-mail (único, normalizado em minúsculas) e data de criação.
- A credencial (hash de senha) fica no ASP.NET Core Identity, na infraestrutura do módulo, no schema `accounts`. O domínio não conhece senha.
- **Regras:**
  - Senha de 8 a 128 caracteres.
  - O e-mail não pode estar em uso.
  - Login inválido devolve sempre a mesma mensagem, sem dizer se o e-mail existe.
- **Token:** claims `sub`, `tenant_id` (= `AccountId`) e `permission=Board.Manage`. Validade de 12 horas. Vai no cookie `access_token`, e o JwtBearer lê o cookie (`OnMessageReceived`).
- **Rate limit** (nativo do ASP.NET Core): login, 10 por minuto por IP; cadastro, 5 por hora por IP.

### Board (tenant-scoped)

- **`Card`** (raiz): `CardId`, título (1 a 100), descrição (até 2000, opcional), `CardStatus` (`ToLearn`, `Studying`, `Mastered`), `Rank` e `TagIds` (no máximo 10, sem repetição).
  - `Rank` é um value object de **fractional indexing** (texto ordenável). Mover calcula um rank entre os vizinhos, então só o card movido é gravado. Se o espaço entre dois ranks acabar, a coluna é rebalanceada.
  - Ações: `Create` (entra no fim de "Quero aprender", ou na coluna escolhida), `Edit`, `MoveTo(status, before?, after?)`, `RemoveTag`.
  - Eventos: `CardCreated`, `CardMoved` (status de, status para) e `CardDeleted`. Por ora ninguém escuta, mas eles dão histórico e servem de ponto de expansão.
- **`Tag`** (raiz): `TagId`, nome (1 a 30, **único no quadro, ignorando maiúsculas e minúsculas**) e cor (uma paleta fixa de 8 cores).
  - Ações: `Rename`, `ChangeColor`, `Delete`. A exclusão emite `TagDeleted`, e um handler no mesmo módulo e na mesma transação remove a tag de todos os cards.
- **Regras:** um card só recebe tags do próprio quadro (o filtro de tenant garante isso); uma tag inexistente devolve 404.

### API

Todas as rotas exigem `Board.Manage`, exceto cadastro e login (anônimos).

| Método | Rota | Ação |
|---|---|---|
| POST | `/api/accounts/register` | Cadastro (já entra logado) |
| POST | `/api/accounts/login` | Login (define o cookie) |
| POST | `/api/accounts/logout` | Apaga o cookie |
| GET | `/api/accounts/me` | Usuário atual |
| GET | `/api/board?tagIds=...` | As 3 colunas com os cards ordenados e as tags de cada card |
| POST | `/api/cards` | Criar card (título, descrição, tagIds, status opcional) |
| PUT | `/api/cards/{id}` | Editar título, descrição e tags |
| POST | `/api/cards/{id}/move` | `{ status, beforeCardId?, afterCardId? }` |
| DELETE | `/api/cards/{id}` | Excluir card |
| GET | `/api/tags` | Tags com a quantidade de cards em cada uma (usada no aviso de exclusão) |
| POST | `/api/tags` | Criar tag (nome, cor) |
| PUT | `/api/tags/{id}` | Renomear ou mudar a cor |
| DELETE | `/api/tags/{id}` | Excluir (remove dos cards) |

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
- Backend primeiro, por fases (B0 a B5). O front só começa depois que eu aprovar o backend.
- Trabalhe em loop dentro da fase: antes de cada passo, diga em uma linha o que vai fazer;
  depois, o resultado. Ao terminar a fase, rode build + testes, mostre um resumo (arquivos,
  endpoints, testes) e PARE, esperando meu ok.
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
   pretendida (com Accounts e Board vazios) e a lista exata do que sai e do que fica (seção 3).
   Aguarde meu ok.
2. Depois do ok, faça a poda uma parte por vez, compilando a cada uma: Catalog → projetos
   IntegrationEvents → e-mail → mensageria assíncrona (outbox, inbox, internal commands,
   event bus, background) → notificações de domínio. Os eventos de domínio continuam,
   despachados para IDomainEventHandler síncronos na mesma transação.
3. Ajuste os testes de arquitetura, as convenções, os skills (remova event-sourced-module e
   new-integration-event; new-module passa a copiar o esqueleto do Board; new-domain-event
   sem outbox) e o Backend/CLAUDE.md (comandos a partir de Backend/; docker compose na raiz).
   Remova o ADR 0028 e escreva o ADR 0034 "Sem mensageria assíncrona", marcando 0014, 0015,
   0020 e 0024 como substituídos e ajustando o 0021, com a seção "Como reintroduzir" apontando
   para o template mmddd 1.1.0 em ~/dev/projects/mmddd-template.
4. Crie os módulos Accounts (global) e Board (tenant-scoped) vazios, com a estrutura da seção 2:
   Domain, Application, Infrastructure e Tests (Unit, Arch, Integration).
5. Critério de pronto: `cd Backend && dotnet build -c Release` sem avisos, `dotnet test` verde
   e `grep -ri "catalog\|outbox\|inbox\|internalcommand" Backend/src` sem resultados.
   Mostre a árvore final, faça o commit e pare.
```

### Prompt B1: Accounts e login

```
Fase B1: módulo Accounts (seção 4 do plano, "Accounts").

- Domínio: agregado Account (AccountId é o tenant id), regras de nome e e-mail único, testes unitários.
- Infraestrutura: ASP.NET Core Identity no schema "accounts" (migration SQL do template, nada
  de EF migrations) só para a credencial; o Account de domínio fica no mesmo schema.
- Comandos: RegisterAccount (cria Account + credencial numa transação e já faz login) e SignIn.
  Consulta: GetCurrentAccount.
- Emissão do JWT com sub, tenant_id e permission=Board.Manage, validade de 12h, no cookie
  httpOnly "access_token" (SameSite=Strict; Secure fora de Development). Configure o JwtBearer
  para ler o cookie. Logout apaga o cookie.
- AccountsController com os 4 endpoints da tabela da seção 4. Register e login com
  [AllowAnonymous] e rate limit nativo (login 10/min por IP, cadastro 5/h por IP).
- Testes de integração: cadastro, e-mail duplicado (409), login certo e errado (mesma mensagem),
  /me autenticado e sem cookie (401).
- ADR 0035: autenticação por cookie com JWT e Identity no módulo Accounts.
Pronto quando: build + testes verdes e um teste manual via curl (register → me → logout → me)
mostrado no terminal. Pare e aguarde.
```

### Prompt B2: tags

```
Fase B2: Board, parte das tags (seção 4, "Board", agregado Tag).

- Agregado Tag com as regras (nome de 1 a 30, único no quadro ignorando maiúsculas e minúsculas,
  cor da paleta fixa de 8 cores, definida como value object) e testes unitários.
- Migration: tabela tags com tenant_id, índice único (tenant_id, lower(name)) e a view v_tags
  filtrando por current_setting('app.tenant_id'), seguindo o ADR 0033.
- Comandos CreateTag, UpdateTag (nome e cor) e DeleteTag. Consulta GetTags, por enquanto com
  cardCount = 0 (o card chega na B3).
- TagsController (GET, POST, PUT, DELETE) com [HasPermission(BoardPermissions.Manage)].
- Testes de integração e os TenantIsolationTests do módulo: outro tenant não vê nem altera
  tags, e o mesmo nome é permitido em quadros diferentes.
Pronto quando: build + testes verdes e curl criando, renomeando, listando e excluindo uma tag
com o cookie da B1. Pare e aguarde.
```

### Prompt B3: cards

```
Fase B3: Board, parte dos cards: criar, editar, excluir (seção 4, agregado Card).

- Agregado Card: título, descrição, status, até 10 tags sem repetição e o value object Rank
  (fractional indexing, com testes unitários próprios cobrindo inserir no início, no meio e
  no fim, e o rebalanceamento).
- Eventos de domínio CardCreated e CardDeleted. Tag excluída: handler de TagDeleted, síncrono
  e na mesma transação, remove a tag dos cards. Atualize GetTags com a contagem real de cards.
- Migration: cards e card_tags (filha do card) com tenant_id, e as views v_cards e
  v_card_tags filtradas por tenant.
- Comandos CreateCard (entra no fim da coluna indicada, padrão ToLearn), UpdateCard e DeleteCard.
- CardsController: POST, PUT e DELETE.
- Testes de integração: tags de outro quadro → 404; excluir tag remove dos cards; isolamento
  entre tenants.
Pronto quando: build + testes verdes e curl criando um card com tags, editando e excluindo.
Pare e aguarde.
```

### Prompt B4: quadro, mover e filtrar

```
Fase B4: o quadro em si.

- Comando MoveCard(cardId, status, beforeCardId?, afterCardId?): qualquer direção entre colunas
  e reordenação dentro da coluna, gravando só o card movido (Rank entre os vizinhos;
  rebalanceamento da coluna quando necessário). Evento CardMoved.
- Validações: os vizinhos precisam estar na coluna de destino; mover para a mesma posição
  não faz nada.
- Consulta GetBoard(tagIds?): as 3 colunas, sempre presentes mesmo vazias, com os cards
  ordenados por Rank e as tags de cada card (id, nome, cor). Com filtro, aparecem só os cards
  que têm pelo menos uma das tags.
- BoardController (GET /api/board) e POST /api/cards/{id}/move.
- Testes de integração: mover entre colunas, reordenar, mover para o início e para o fim,
  muitos movimentos seguidos no mesmo ponto (força o rebalanceamento), filtro por tag e isolamento.
Pronto quando: build + testes verdes e um roteiro curl que cria 3 cards, move entre as colunas
e mostra o GET /api/board antes e depois. Pare e aguarde.
```

### Prompt B5: fechamento do backend

```
Fase B5: fechar o backend antes do front.

- docker-compose.yml da raiz com postgres + api (Dockerfile multi-stage em Backend/), com a
  migration rodando no start (Database:MigrateOnStartup).
- OpenAPI funcionando em Development e um arquivo Backend/requests.http com todos os endpoints
  em ordem de uso (register, login, tags, cards, move, board, logout).
- Rode /ddd-review no código dos dois módulos e corrija o que for apontado.
- Atualize docs/domain (glossário, modules/accounts.md e modules/board.md) e o CLAUDE.md.
- `dotnet build -c Release` sem avisos e testes verdes; suba com docker compose e execute o
  requests.http de ponta a ponta mostrando as respostas.
Mostre o resumo final do backend (endpoints, testes, ADRs novos) e pare.
```

## 7. Prompts do front (depois do backend aprovado)

### Prompt F1: estrutura do front

```
Fase F1: Frontend. Leia de novo as seções 1 e 4 do plano.

- Frontend/ com Vite + React + TypeScript (strict), Tailwind, shadcn/ui, TanStack Query,
  React Router, dnd-kit, Vitest + Testing Library e Playwright. ESLint + Prettier.
- Proxy do Vite: /api → http://localhost:5080. Assim o cookie funciona como em produção,
  no mesmo domínio.
- Camada de API tipada (fetch com credentials: "include"), tipos espelhando os DTOs do backend
  e tratamento de ProblemDetails (400 com erros por campo, 401 leva ao login, 404, 409).
- Frontend/CLAUDE.md com as convenções (pastas por feature, sem lógica de negócio no front,
  textos em pt-BR). Atualize o CLAUDE.md da raiz e o CI com o job do front (lint, test, build).
- Telas de cadastro e login, com rota protegida.
Pronto quando: npm run build, lint e test verdes; cadastro e login funcionando contra a API
local. Pare e aguarde.
```

### Prompt F2: quadro com drag and drop

```
Fase F2: o quadro.

- Board com as 3 colunas (Quero aprender, Estudando, Dominei), cards com título, trecho da
  descrição e chips de tags coloridas.
- dnd-kit: arrastar entre colunas e reordenar dentro da coluna, funcionando com mouse, toque
  e teclado. Atualização otimista: move na hora, chama POST /api/cards/{id}/move com
  beforeCardId/afterCardId e desfaz com um toast se der erro.
- Criar card (botão em cada coluna), editar em um painel lateral e excluir com confirmação.
- Tags: campo com autocomplete que cria a tag na hora se ela não existir; gerenciador de tags
  (renomear, mudar a cor, excluir com o aviso "será removida de N cards").
- Filtro por tag no topo do quadro.
- Layout clean e responsivo (no celular, as colunas viram abas ou rolagem horizontal), com
  estados de carregando, vazio e erro.
- Testes Vitest da lógica de vizinhos (before/after) e dos hooks.
Pronto quando: build, lint e test verdes e o fluxo completo funcionando no navegador. Pare e aguarde.
```

### Prompt F3: E2E e deploy local completo

```
Fase F3: Playwright E2E e o compose completo.

- E2E contra a stack local: cadastrar → criar 2 tags → criar 3 cards → arrastar entre colunas
  → reordenar → filtrar por tag → excluir tag → logout. Inclua um teste garantindo que um
  segundo usuário não vê o quadro do primeiro.
- docker-compose.yml com postgres + api + web (build estático servido pelo Caddy, com /api
  passando para a API), pronto para a VPS. Documente o deploy no README da raiz.
- CI rodando os testes do backend, o lint/test/build do front e o E2E.
Mostre o resumo final e pare.
```

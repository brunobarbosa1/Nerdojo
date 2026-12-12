# 0036. Autenticar por cookie httpOnly com JWT emitido pela API, com a credencial no ASP.NET Core Identity do módulo Contas

Data: 2026-12-11

## Status

Aceito. Atualizado em 2026-12-12 (fase B6): as sessões passam a ser revogáveis, e o cadastro deixa de revelar quem tem conta (ver [0041](0041-transactional-email-and-account-recovery.md)).

## Contexto

O plano do projeto (seção 1 e seção 4, "Contas") decidiu:

- cadastro aberto com e-mail e senha próprios, sem provedor externo;
- ASP.NET Core Identity no módulo Contas, só para a credencial;
- sessão com o JWT do template, entregue num cookie httpOnly (`SameSite=Strict`, `Secure` fora de Development), com front e API no mesmo domínio, sem CORS e sem token no JavaScript;
- token com `sub`, `tenant_id` (= `ContaId`) e `permission=Quadro.Gerenciar`, válido por 12 horas;
- login inválido com uma única mensagem, e rate limit nativo (login 10 por minuto por IP, cadastro 5 por hora por IP).

O ADR 0026 supunha um provedor OIDC externo emitindo o token, e a API lendo o header `Authorization`. Aqui quem emite é a própria API, e o transporte é um cookie.

## Opções consideradas

1. **JWT assinado pela API (HS256) num cookie httpOnly; Identity só para guardar e verificar a senha.**
   - Prós: mantém o JwtBearer e a autorização por permissões do template; a API continua sem estado de sessão; o tenant vem de uma claim assinada.
   - Contras: o token vale até expirar, mesmo depois do logout.
2. **Cookie de autenticação do ASP.NET Core (`SignInManager` + `AddIdentityCookies`).**
   - Prós: o security stamp é validado periodicamente, o que permite revogar a sessão.
   - Contras: troca o esquema de autenticação do template; claims de tenant e de permissão passam a viver no ticket do cookie, fora do padrão JWT; e o plano já decidiu pelo JWT.
3. **JWT no header `Authorization`, guardado pelo front.**
   - Contras: o token fica acessível ao JavaScript, que é exatamente o que o plano proíbe.

## Decisão

Usar a opção 1.

**Credencial (módulo Contas):**
- `Credencial : IdentityUser<Guid>` na tabela `contas.credenciais`, com o **mesmo id da `Conta`** e `UserName` igual a esse id.
- `UserManager` com `AddIdentityCore` e um `UserOnlyStore` que não salva sozinho (`AutoSaveChanges = false`). Assim, a `Conta` e a credencial entram no banco no mesmo `SaveChanges` do unit of work do pipeline.
- A FK `credenciais.id → contas.id` é `DEFERRABLE INITIALLY DEFERRED`, porque o EF Core não conhece a relação e pode inserir a credencial primeiro.
- Hash do Identity (PBKDF2, com o custo do [ADR 0043](0043-encrypt-link-keys-and-raise-password-hash-cost.md)). A política de senha do Identity foi alinhada à regra `SenhaDeveTerEntre8E128CaracteresRule` (8 caracteres, sem exigir classes de caracteres). O domínio só conhece a senha pelo value object `Senha`, que valida o tamanho e não é gravado.
- No login, se o e-mail não existe, o serviço calcula um hash descartável, para o tempo de resposta não revelar se a conta existe.
- O e-mail tem uma só normalização (`Conta.NormalizarEmail`: sem espaços nas pontas, em minúsculas), usada pelo domínio e pelo Identity (`NormalizadorDeEmail` como `ILookupNormalizer`). Assim a unicidade da conta e a da credencial nunca divergem.

**Token e cookie (API, `Configuration/Authentication`):**
- `AccessTokenSession` emite o JWT (HS256, `iss`/`aud` de `Authentication:Jwt`, validade de 12 horas) e grava o cookie de sessão com `HttpOnly`, `SameSite=Strict` e `Path=/`, sem `Domain`. O token nunca vai no corpo da resposta.
- O nome do cookie depende do ambiente. Fora de Development é `__Host-access_token`, com `Secure`: o prefixo `__Host-` faz o navegador recusar o cookie se não for `Secure`, com `Path=/` e sem `Domain`, e impede que um subdomínio do mesmo site o sobrescreva (o `SameSite=Strict` não protege disso). Em Development é `access_token`, sem `Secure`, porque roda em `http://localhost` e o navegador recusaria o prefixo. O JwtBearer lê o cookie com o nome do ambiente atual (decisão do usuário em 2026-12-11).
- A chave vem de `Authentication:Jwt:SigningKey`: user-secrets em desenvolvimento e variável de ambiente no deploy, nunca no `appsettings`. Ela é **Base64 de bytes aleatórios** (`openssl rand -base64 48`), e a assinatura usa os bytes decodificados. A API não sobe se a chave não for Base64 sem espaços, se tiver menos de 32 bytes decodificados, ou se faltar `Issuer` ou `Audience` (`ValidateOnStart`). Isso barra o erro comum, que é uma frase legível, mas não mede entropia: 48 letras sem espaço também são Base64 válido.
- O JwtBearer lê **só** o cookie. Sem cookie, a requisição não é autenticada, mesmo com header `Authorization`. A validação exige assinatura com a chave configurada, `HS256`, emissor, audiência e expiração, com `ClockSkew` zero e sem mapear as claims de entrada.
- O 401 não explica por que o token foi recusado (`IncludeErrorDetails = false`): o `WWW-Authenticate` é só `Bearer`.
- O logout apaga o cookie e encerra as sessões da conta (ver "Sessões revogáveis").

**Login e rate limit:**
- Login inválido (e-mail inexistente ou senha errada) devolve sempre 401 com o título "E-mail ou senha inválidos".
- O rate limiter nativo usa janela fixa por IP: `login`, 10 por minuto, e `cadastro`, 5 por hora. A chave é `Connection.RemoteIpAddress`. Na B5, o ForwardedHeaders passa a confiar só no Nginx.

**Rotas:** cadastro e login são `[AllowAnonymous]`. `logout` e `atual` exigem `Quadro.Gerenciar`, como todas as outras rotas do plano.

**Erros:** o 409 de regra de negócio não expõe mais o nome da classe da regra, e o 403 de tenant não cita a claim `tenant_id`.

## Sessões revogáveis (B6)

Até a B5, o logout só apagava o cookie, e um token copiado valia até expirar. A B6 fechou essa limitação:

- O token leva a claim `sessao`, que é o SHA-256 do security stamp da credencial. O stamp em si não sai do servidor.
- Toda requisição autenticada confere a claim com o valor atual do banco (`OnTokenValidated`), com cache de 30 segundos por conta. Se forem diferentes, a resposta é 401.
- Trocar a senha, redefinir a senha, confirmar o e-mail e sair trocam o stamp. A instância que fez a mudança esquece o valor em cache na hora; outra instância pode aceitar a sessão antiga por até 30 segundos.
- **Sair encerra as sessões de todos os aparelhos**, porque a conta tem um stamp só. Encerrar só uma exigiria guardar cada sessão no servidor.
- Trocar a senha devolve um cookie novo, então só a sessão de quem trocou continua.
- Se o banco não responde, a requisição falha com 503; a sessão nunca é aceita sem conferir.
- A conferência só acontece depois da assinatura, então um token falso não chega ao banco. Requisições simultâneas da mesma conta compartilham uma consulta.

Outras limitações aceitas:

- Trocar a chave de assinatura derruba todas as sessões.
- O rate limit é por IP.
- O CSRF fica contido por `SameSite=Strict`, front e API no mesmo domínio, sem CORS e corpo JSON.
- (Fechada na B6.) O cadastro respondia 409 e revelava se um e-mail estava cadastrado. Agora responde sempre 202 (ADR 0041).

## Consequências

- Os testes de segurança da B1 ficam em `Modules/Contas/Tests/IntegrationTests/Seguranca`, contra a API em memória (`WebApplicationFactory<Program>`) e um PostgreSQL do Testcontainers:
  - toda rota protegida sem cookie devolve 401, e também com token adulterado, expirado há segundos, de outra chave, sem assinatura (`alg: none`), de outro emissor, para outra audiência, sem expiração, ou válido mas só no header `Authorization`; o 401 não detalha o motivo;
  - a API não sobe com chave fora do formato;
  - atributos e nome do cookie nos dois ambientes (`__Host-access_token` fora de Development, `access_token` em Development), inclusive no logout, e token fora do corpo da resposta;
  - mesma resposta para e-mail inexistente e senha errada;
  - 429 no 11º login e no 6º cadastro do mesmo IP, sem afetar outro IP;
  - senha ausente, em texto, de todas as tabelas.
- `SolutionArchitectureTests` ganhou duas regras: toda action tem `[HasPermission]` ou `[AllowAnonymous]`, e nenhuma action combina os dois (o `[AllowAnonymous]` venceria em silêncio).
- O `ContasController` recebe, além da fachada, o `AccessTokenSession`. É o único controller que mexe na sessão.
- Para rodar a API localmente é preciso definir a chave: `dotnet user-secrets set "Authentication:Jwt:SigningKey" "$(openssl rand -base64 48)" --project src/API/Service.Kanban.Study.API`.
- Ajusta o [ADR 0026](0026-jwt-authentication-and-permission-authorization.md): o emissor é a própria API e o transporte é o cookie.

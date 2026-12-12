# 0040. Limites de recursos por conta, proxy reverso confiável e contêineres

Data: 2026-12-12

## Status

Proposto (os requisitos são do usuário; os números e o desenho do compose aguardam a aprovação da B5)

## Contexto

O [ADR 0038](0038-serialize-commands-per-account.md) deixou para a B5 uma condição de saída: uma conta não pode degradar as outras. Faltavam limitar os pools de conexão e as leituras por conta, e responder 503 quando faltar conexão. A B5 também precisa rodar por Docker na máquina de quem desenvolve e poder subir em produção a qualquer momento, com um detalhe: o repositório é público, então nada de produção pode estar nele.

## Opções consideradas

1. **Só limitar os pools.** Contras: um `GET /api/v1/quadro` de conta cheia chega a 7,9 MB, e a conexão do banco é devolvida antes do envio; leitores lentos esgotam memória, não conexão.
2. **Janela de requisições por conta** (N por minuto). Contras: não mede o que está em andamento; poucas respostas lentas já ocupam a memória.
3. **Concorrência por conta, com a vaga presa até o fim da resposta, mais pools limitados por módulo.** Prós: limita conexão e memória pelo mesmo mecanismo da fila de alterações. Contras: uma conta com muitas abas espera.

## Decisão

Opção 3.

**Leituras por conta:** no mesmo limite global do rate limiter (`RateLimitPolicies`), `GET`, `HEAD` e `OPTIONS` autenticados rodam 4 por vez por conta, com 20 em espera; acima disso, 429. A vaga só é liberada quando a resposta termina de ser enviada. Alterações seguem com 1 por vez e 20 em espera.

**Leituras na API inteira:** no máximo 40 ao mesmo tempo (`RateLimiting:ReadsAtATime`), somando todas as contas, sem fila; acima disso, 429. O limite por conta não basta: cada resposta de conta cheia ocupa alguns MB, e na revisão da B5 60 contas com leitores lentos derrubaram a API por falta de memória no contêiner de 1 GB. Mudou o `mem_limit`, refaça a conta.

**Pools por módulo** (`ModuleConnectionPools`), com leitura (Dapper) e escrita (EF Core) separadas:

| Módulo | Escrita | Leitura |
|---|---|---|
| Contas | 10 | 10 |
| Quadro | 20 | 30 |

- A soma é 70, abaixo do `max_connections` padrão do PostgreSQL (100). Com mais de uma instância da API, refaça a conta antes.
- Contas tem pool próprio: quadro cheio não impede login.
- Escrita e leitura ficam separadas porque o command com a trava ainda precisa de uma conexão de leitura; num pool só, uma rajada travaria até o tempo limite.
- Quem espera por conexão desiste em 5 segundos. As consultas abrem a conexão de forma assíncrona (`GetOpenConnectionAsync`), para a espera não prender thread. Só os verificadores do domínio usam a versão síncrona.
- Falha transitória do banco (pool esgotado, `too many clients`, queda de conexão) responde 503 com `Retry-After`, nunca 500 (`DatabaseAvailability`).

**Proxy reverso** (`TrustedReverseProxy`): `X-Forwarded-For` e `X-Forwarded-Proto` só valem quando a conexão vem de um endereço listado em `ReverseProxy:TrustedAddresses`. Sem a configuração, os headers são ignorados. Só o último salto conta (`ForwardLimit = 1`), então um `X-Forwarded-For` forjado pelo cliente não passa pelo proxy. Na fase F3, o endereço do contêiner do Nginx entra por variável de ambiente.

**Rate limit por IP:** IPv6 é contado pela rede `/64`, porque um cliente costuma receber uma rede inteira e trocaria de endereço à vontade.

**OpenAPI e Swagger** (`/openapi/v1.json` e `/swagger`) só existem em Development. A tela é o pacote `Swashbuckle.AspNetCore.SwaggerUI`, a pedido do usuário; o documento vem do gerador nativo.

**Contêineres:**

- `docker-compose.yml` é a base, segura por padrão: ambiente Production, nenhuma porta publicada e segredos obrigatórios por variável (`POSTGRES_PASSWORD`, `JWT_SIGNING_KEY`); sem eles, o compose não sobe.
- `docker-compose.override.yml` é só para a máquina de quem desenvolve. O Docker o carrega sozinho no `docker compose up`: ambiente Development e portas presas a `127.0.0.1`. Produção usa só a base: `docker compose -f docker-compose.yml up -d`.
- Os valores vêm de um `.env` ignorado pelo git. O `.env.example` só tem os nomes.
- `init: true` na API: como PID 1, o .NET que aborta não termina, e `restart` nunca age. O CI confere que o contêiner com configuração inválida termina.
- Fora da máquina de quem desenvolve, `COMPOSE_FILE=docker-compose.yml` no `.env` impede que o override seja carregado por engano.
- A API roda sem root, com sistema de arquivos somente leitura, sem capabilities, com limite de memória e de processos e rotação de log.
- As migrações rodam na subida (`Database:MigrateOnStartup`).

## Consequências

- O front não deve disparar mais de 24 leituras em paralelo, e trata 429 e 503 do mesmo jeito: espera o `Retry-After` e tenta de novo.
- Um 503 numa alteração não garante que ela não foi gravada (a conexão pode cair depois do commit). O front recarrega o quadro em vez de supor.
- Muitas contas ao mesmo tempo ainda podem esgotar o pool de leitura do Quadro (8 contas com 4 leituras cada). O efeito é 503 no Quadro, com login e cadastro funcionando.
- Dez contas com leitores lentos ocupam o teto da API, e as leituras de todos recebem 429 enquanto durar; login e alterações seguem. É a troca por não cair. O buffer do Nginx reduz isso na F3, com limite de conexões por IP. Criar contas é limitado a 5 por hora por IP.
- Todo 503 deixa um aviso no log.
- A API usa no banco o usuário dono das tabelas. Um usuário com menos privilégios fica para a fase de deploy (F3).
- Testes de segurança: `LeiturasPorContaTests` (rajada, leitor lento, teto da API e pools esgotados), `RateLimitTests` (proxy, conexão direta e IPv6) e `OpenApiTests`.

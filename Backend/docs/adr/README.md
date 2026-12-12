# Architecture Decision Log

Toda decisão de arquitetura deste projeto está registrada aqui, no formato de Michael Nygard
(Status, Contexto, Decisão, Consequências). A base vem do repositório
[kgrzybek/modular-monolith-with-ddd](https://github.com/kgrzybek/modular-monolith-with-ddd):
cada ADR diz a **origem** e se a decisão foi **mantida**, **modernizada** ou é **nova**.

**Regras**

- Antes de fazer algo que contrarie um ADR aceito, crie um novo ADR que o substitua (skill `/new-adr`). Nunca edite a decisão de um ADR aceito: marque-o como `Substituído por ADR-XXXX`.
- Testes de arquitetura são a forma executável destes ADRs. Mudar uma regra de teste exige um ADR.
- Numeração sequencial de 4 dígitos, nome do arquivo em kebab-case, conteúdo em português.

| # | Decisão | Origem | Situação |
|---|---|---|---|
| [0001](0001-record-architecture-decisions.md) | Registrar decisões de arquitetura | ADR 1 original | Mantida |
| [0002](0002-modular-monolith.md) | Monólito modular | ADR 2 original | Mantida |
| [0003](0003-dotnet-10-and-csharp-14.md) | .NET 10 LTS e C# 14 | ADR 3 original | Modernizada |
| [0004](0004-modules-are-bounded-contexts.md) | Um módulo por bounded context | ADR 4 original | Mantida (generalizada); ajustada por 0034 |
| [0005](0005-single-api-host-with-controllers.md) | Um único host de API, com controllers | ADR 5 original | Mantida |
| [0006](0006-module-facade.md) | Fachada entre API e módulo | ADR 6 original | Mantida |
| [0007](0007-cqrs.md) | CQRS | ADR 7 original | Mantida; ajustada por 0034 |
| [0008](0008-commands-may-return-result.md) | Comandos podem retornar resultado | ADR 8 original | Mantida |
| [0009](0009-two-layer-reads-with-raw-sql.md) | Leituras em 2 camadas com SQL sobre views | ADR 9 original | Mantida |
| [0010](0010-clean-architecture-for-writes.md) | Clean Architecture para escrita | ADR 10 original | Mantida |
| [0011](0011-rich-domain-model.md) | Modelo de domínio rico | ADR 11 original | Mantida |
| [0012](0012-ddd-tactical-patterns.md) | Padrões táticos de DDD | ADR 12 original | Mantida; ajustada por 0034 |
| [0013](0013-business-invariants-with-exceptions.md) | Invariantes protegidas com exceções | ADR 13 original | Mantida |
| [0014](0014-event-driven-integration-between-modules.md) | Integração entre módulos por eventos | ADR 14 original | Substituído por 0034 |
| [0015](0015-in-memory-events-bus.md) | Barramento de eventos em memória | ADR 15 original | Substituído por 0034 |
| [0016](0016-composition-root-per-module.md) | Composition root por módulo (MS DI) | ADR 16 original | Modernizada; ajustada por 0034 |
| [0017](0017-architecture-tests.md) | Testes de arquitetura | ADR 17 original | Mantida (ampliada); ajustada por 0034 e 0035 |
| [0018](0018-postgresql-schema-per-module.md) | PostgreSQL, schema por módulo, snake_case | README §4 | Nova; ajustada por 0034 |
| [0019](0019-own-command-pipeline-instead-of-mediatr.md) | Pipeline próprio no lugar do MediatR | README §3.4/§3.6 | Nova; ajustada por 0034 |
| [0020](0020-outbox-inbox-internal-commands.md) | Outbox, Inbox e Internal Commands | README §3.7/§3.8 | Substituído por 0034 |
| [0021](0021-domain-events-and-notifications.md) | Eventos de domínio no unit of work e notificações | README §3.6 | Mantida; ajustada por 0034 |
| [0022](0022-records-for-messages-and-value-objects.md) | Records para mensagens e value objects | — | Nova; ajustada por 0034 |
| [0023](0023-system-text-json.md) | System.Text.Json | README §4 | Modernizada; ajustada por 0034 |
| [0024](0024-background-processing-with-periodic-timer.md) | Processamento em background com PeriodicTimer | README §4 | Substituído por 0034 |
| [0025](0025-sql-first-embedded-migrations.md) | Migrações SQL-first embarcadas | README §3.16 | Modernizada; ajustada por 0034 |
| [0026](0026-jwt-authentication-and-permission-authorization.md) | JWT de qualquer OIDC + autorização por permissões | README §3.9 | Modernizada; ajustada por 0036 |
| [0027](0027-testing-strategy.md) | Estratégia de testes | README §3.10–§3.14 | Substituído por 0035 |
| 0028 | Event sourcing opcional por módulo (Marten) | README §3.15 | Removida (ver 0034) |
| [0029](0029-logging.md) | Logging: abstrações nos módulos, Serilog no host | README §3.6 | Modernizada |
| [0030](0030-static-analysis-and-warnings.md) | Análise estática, nullable e warnings | README §3.18 | Modernizada |
| [0031](0031-agent-driven-development.md) | Desenvolvimento guiado por agentes | — | Nova; ajustada por 0034 e 0035 |
| [0032](0032-build-ci-and-dropped-tools.md) | Build/CI com dotnet CLI; ferramentas descartadas | README §3.17, §3.19, §3.20 | Modernizada; ajustada por 0034 |
| [0033](0033-multi-tenancy-shared-database.md) | Multi-tenancy: banco compartilhado, tenant por módulo | — | Nova; ajustada por 0034 |
| [0034](0034-no-asynchronous-messaging.md) | Sem mensageria assíncrona | Poda do template (B0) | Nova; ajustada por 0041 |
| [0035](0035-portuguese-domain-language-no-comments-and-security-tests.md) | Domínio em português, código sem comentários, só testes de segurança e de arquitetura | Plano do projeto, seção 4 | Nova; ajustada por 0039 |
| [0036](0036-cookie-jwt-authentication-with-identity-in-contas.md) | Cookie httpOnly com JWT emitido pela API; credencial no Identity do módulo Contas; sessões revogáveis | Plano do projeto, seções 1 e 4 | Nova; atualizada na B6 (0041) |
| [0037](0037-per-account-quotas.md) | Cotas por conta: 100 tags e 1000 cartões, como regra de domínio | Revisão de segurança da B2 | Nova |
| [0038](0038-serialize-commands-per-account.md) | Commands de cada conta rodam um por vez (trava do PostgreSQL por tenant, com fila em memória por conta na API) | Revisão de segurança da B2 | Nova |
| [0039](0039-card-position-with-fractional-indexing.md) | Posição do cartão por fractional indexing, com implementação própria | Plano do projeto (B3) | Nova |
| [0040](0040-resource-limits-reverse-proxy-and-containers.md) | Limites de leituras e conexões por conta e módulo, proxy reverso confiável e contêineres | Plano do projeto (B5) | Nova; completada por 0042 |
| [0041](0041-transactional-email-and-account-recovery.md) | E-mail transacional com fila em memória, confirmação de e-mail e redefinição de senha | Plano do projeto (B6) | Nova |
| [0042](0042-production-stack-with-nginx-and-least-privilege-database-user.md) | Produção com Nginx na borda e usuário do banco com menos privilégios | Plano do projeto (F3) | Nova |
| [0043](0043-encrypt-link-keys-and-raise-password-hash-cost.md) | Chaves dos links de e-mail cifradas com certificado fora do banco; hash da senha com 220.000 iterações | Auditoria de credenciais | Nova |

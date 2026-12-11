# 0017. Implementar testes de arquitetura

Origem: ADR 17 do repositório original. **Mantida e ampliada.**

## Status

Aceito (ajustado por ADR 0034 e ADR 0035)

## Contexto

O compilador não garante camadas, encapsulamento e convenções de DDD. Revisão de código não basta, principalmente com agentes de IA gerando código.

## Decisão

- **NetArchTest** + reflexão.
- `ModuleArchitectureTestsBase` (BuildingBlocks.Testing) contém todas as regras de módulo: camadas, estilo de entidades, VOs, eventos, regras, comandos, handlers, validators, repositórios, configurações EF, integration events. Cada módulo tem um projeto `{Root}.Modules.{Module}.ArchTests` com uma classe vazia que herda dessa base.
- `src/Tests/ArchTests` contém as regras entre módulos e da API; descobre os módulos pelas pastas em `src/Modules`.
- `src/Tests/ArchTests` referencia o projeto `Infrastructure` de cada módulo. Ao criar um módulo, adicione a referência (skill `/new-module`); sem ela, o teste falha dizendo qual referência falta.
- Um hook do Claude Code roda build + testes de arquitetura ao final de cada tarefa (ADR 0031).

## Consequências

- Feedback rápido e mensagens que dizem a regra violada e os tipos culpados.
- Os testes documentam a arquitetura. **Corrija o código, não a regra.** Mudar regra exige ADR.
- Usa reflexão; testes um pouco mais lentos que unitários.

## Ajustes posteriores

- [ADR 0034](0034-no-asynchronous-messaging.md): as regras de integration events, internal commands e notificações saíram com esses conceitos. A regra entre módulos ficou mais rígida: `Modules_DoNotDependOn_OtherModules`.
- [ADR 0035](0035-portuguese-domain-language-no-comments-and-security-tests.md): nova regra `SourceFiles_HaveNoComments`.

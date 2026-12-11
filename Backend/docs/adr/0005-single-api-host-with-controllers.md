# 0005. Um único host de API, com controllers

Origem: ADR 5 do repositório original. **Mantida** (controllers ASP.NET Core, como no original).

## Status

Aceito

## Contexto

O sistema expõe uma API HTTP. Separar um projeto de API por módulo adiciona complexidade com pouco valor. Entre Minimal APIs e controllers, a preferência do projeto é controllers: estrutura familiar, atributos declarativos (rota, permissão, tipos de resposta) e organização por recurso.

## Decisão

- Um único projeto `API` hospeda todos os módulos. Controllers de cada módulo ficam em `API/Modules/{Module}/{Recurso}/`.
- **Controllers** (`[ApiController]`, `ControllerBase`), um por agregado/recurso, com construtor primário recebendo só a fachada `I{Module}Module`. Cada action: recebe request → monta comando/consulta → chama a fachada → devolve `IActionResult`/`ActionResult<T>`. Nenhuma lógica de aplicação no host.
- Toda action tem `[HasPermission(...)]` ou `[AllowAnonymous]` (ADR 0026).
- A API conhece a infraestrutura dos módulos em um único lugar: `API/Configuration/Modules/ModulesConfiguration.cs`. Controllers são descobertos automaticamente.
- Erros esperados viram Problem Details (RFC 9457) via `IExceptionHandler`: validação 400, não encontrado 404, regra de negócio 409.

## Consequências

- Estrutura conhecida, fácil de navegar no Rider e de gerar por agentes.
- Testes de arquitetura garantem que controllers de um módulo não referenciam outro módulo nem Domain/Infrastructure.

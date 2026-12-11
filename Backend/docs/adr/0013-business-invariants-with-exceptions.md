# 0013. Proteger invariantes de negócio com exceções

Origem: ADR 13 do repositório original. **Mantida.**

## Status

Aceito

## Contexto

Opções: exceções (fail-fast, menos if/else) ou objetos Result (sem indireção, assinatura explícita). O C# 15 trouxe union types, mas este template está no .NET 10 (ADR 0003).

## Decisão

- Cada invariante é uma classe `...Rule : IBusinessRule`. O agregado chama `CheckRule(new XRule(...))` **antes** de mudar estado.
- Regra quebrada lança `BusinessRuleValidationException`, mapeada para HTTP 409.
- Validação de formato da entrada (obrigatório, tamanho) fica nos validators FluentValidation do comando (HTTP 400). Invariantes de negócio ficam no domínio, mesmo que repitam algo do validator.

## Consequências

- Um mecanismo genérico trata erros de negócio na API.
- Testes de domínio têm só dois desfechos: evento publicado ou regra quebrada.
- Reavaliar com ADR se migrar para .NET com union types estáveis.

# 0011. Criar modelos de domínio ricos

Origem: ADR 11 do repositório original. **Mantida.**

## Status

Aceito

## Contexto

Opções: modelo anêmico + transaction script, lógica em stored procedures, ou modelo rico. Esperamos regras, cálculos e invariantes.

## Decisão

Modelo de domínio **rico**: o estado muda apenas por métodos de comportamento nomeados na linguagem ubíqua. Princípios (README original §3.5):

1. **Encapsulamento máximo**: `private` por padrão, depois `internal`, `public` só na borda.
2. **Persistence ignorance**: POCOs sem dependências de infraestrutura.
3. **Rico em comportamento**: toda regra de negócio está no domínio, nada vaza para Application.
4. **Pouca primitive obsession**: value objects e ids tipados.
5. **Linguagem de negócio** em classes, métodos e eventos.
6. **Testável** pela API pública.

O estilo de classe exato está em `docs/conventions/domain-model.md` e é verificado por testes de arquitetura.

## Consequências

- Mapeamento EF mais trabalhoso (campos privados por nome).
- Clientes do domínio (handlers, testes) ficam simples; invariantes protegidas num só lugar.

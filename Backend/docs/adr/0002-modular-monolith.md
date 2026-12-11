# 0002. Usar arquitetura de monólito modular

Origem: ADR 2 do repositório original. **Mantida.**

## Status

Aceito

## Contexto

Projetos novos raramente justificam microsserviços desde o início (custo operacional, consistência distribuída, deploy), mas um monólito sem fronteiras vira uma "big ball of mud".

## Decisão

Toda a aplicação roda em **um único processo** (monólito) dividido em **módulos autônomos** (modular), cada um um bounded context implementado com padrões táticos de DDD.

## Consequências

- Um deploy, uma transação local por módulo, depuração simples.
- Fronteiras entre módulos são protegidas por testes de arquitetura, não pela rede.
- Um módulo pode ser extraído para um serviço no futuro: ele já tem schema próprio, composition root própria e se comunica só por eventos (ADR 0014, 0016, 0018).

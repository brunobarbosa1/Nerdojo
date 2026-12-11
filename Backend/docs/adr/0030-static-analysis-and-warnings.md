# 0030. Análise estática, nullable e warnings como erro

Origem: README original §3.18 (StyleCop + `.editorconfig`). **Modernizada.**

## Status

Aceito

## Decisão

- StyleCop.Analyzers + .NET analyzers (`AnalysisLevel=latest-recommended`) + `EnforceCodeStyleInBuild`.
- Nullable habilitado em tudo. Exceção única: projetos Domain suprimem `CS8618`, porque o construtor privado sem parâmetros existe só para o EF Core.
- `TreatWarningsAsErrors` em **Release e CI** (`ContinuousIntegrationBuild=true`); em Debug os avisos aparecem sem quebrar o ciclo rápido de desenvolvimento.
- Regras desligadas ficam no `.editorconfig` com o motivo ao lado. Desligar uma regra nova exige justificativa no próprio `.editorconfig`.

## Consequências

- `dotnet build -c Release` é o critério de pronto (skill `/verify`).
- Análise estática não é um fim em si: regras que atrapalham sem ajudar são desligadas (como no original).

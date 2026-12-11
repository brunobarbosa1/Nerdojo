---
name: new-module
description: Cria um novo módulo (bounded context) completo - 4 projetos, testes, schema, migração inicial e registro no host. Use quando o usuário pedir um novo módulo, contexto ou área do sistema.
argument-hint: <NomeDoModulo em PascalCase, singular ou plural conforme o negócio>
---

# Novo módulo

Nome: PascalCase, termo do negócio (ex.: `Billing`, `Inventory`). Schema = nome em minúsculas.

**Tenant-scoped?** (ADR 0033) Se os dados do módulo pertencem a uma conta de cliente, gere com `--tenantScoped`. Módulos globais (contas, usuários, planos) ficam sem a opção. Na dúvida, pergunte.

## 1. Gerar a partir do template

```bash
dotnet new mmddd-module -n {Module} --rootNamespace Service.Kanban.Study -o src/Modules/{Module}
# por tenant:
dotnet new mmddd-module -n {Module} --rootNamespace Service.Kanban.Study --tenantScoped -o src/Modules/{Module}
```

Se o template `mmddd-module` não estiver instalado (`dotnet new list mmddd`), copie a estrutura de `src/Modules/Catalog` sem os arquivos de `Products/` e `SharedKernel/`, renomeando `Catalog` → `{Module}` e `catalog` → `{module}` em nomes de arquivos, namespaces, SQL e strings.

Resultado esperado:

```
src/Modules/{Module}/
  Domain/            AssemblyReference.cs
  Application/       AssemblyReference.cs, Contracts/I{Module}Module.cs
  Infrastructure/    {Module}Module.cs, {Module}Context.cs, Configuration/{Module}Startup.cs, Configuration/{Module}CompositionRoot.cs,
                     Database/Migrations/0001_create_module_infrastructure.sql
  IntegrationEvents/
  Tests/UnitTests | Tests/ArchTests ({Module}ArchitectureTests.cs) | Tests/IntegrationTests (SetUpFixture + SeedWork/TestBase.cs)
```

## 2. Registrar na solução

```bash
for p in $(find src/Modules/{Module} -name "*.csproj"); do dotnet sln Service.Kanban.Study.slnx add "$p" --solution-folder Modules/{Module}; done
```

(Os projetos de teste podem ficar na pasta de solução `Modules/{Module}/Tests`.)

## 3. Registrar no host — `src/API/Service.Kanban.Study.API/Configuration/Modules/ModulesConfiguration.cs`

Adicione uma linha em cada membro, seguindo o Catalog:

- `MigrationScripts`: `.. {Module}Startup.MigrationScripts,`
- `AddModules`: `services.AddSingleton<I{Module}Module, {Module}Module>();`
- `InitializeModules`: `{Module}Startup.Initialize(context);`
- `StopModulesAsync`: `await {Module}Startup.StopAsync();`

Controllers não precisam de registro: quando houver o primeiro caso de uso, crie `API/Modules/{Module}/{Module}Permissions.cs` e `API/Modules/{Module}/{Aggregate}s/{Aggregate}sController.cs` (veja `/new-command`).

E `ProjectReference` para `src/Modules/{Module}/Infrastructure/...Infrastructure.csproj` em `src/API/.../API.csproj`.

## 4. Testes de arquitetura globais

Adicione em `src/Tests/ArchTests/Service.Kanban.Study.ArchTests.csproj` as referências a `Infrastructure` e `IntegrationEvents` do módulo. (O teste descobre o módulo pela pasta e falha com mensagem clara se faltar a referência.)

## 5. Documentar

- `docs/domain/modules/{module}.md` (copie o formato de `catalog.md`).
- Se o módulo não estava no mapa de contextos, atualize `docs/domain/context-map.md`.

## 6. Verificar

`/verify`. Depois use `/new-aggregate` para o primeiro agregado.

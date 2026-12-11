---
name: new-module
description: Cria um novo módulo (bounded context) completo - 3 projetos de código, testes de arquitetura e de segurança, schema, migração inicial e registro no host. Use quando o usuário pedir um novo módulo, contexto ou área do sistema.
argument-hint: <NomeDoModulo em PascalCase, termo do negócio em português>
---

# Novo módulo

Caminhos relativos a `Backend/`. Nome: PascalCase, termo do negócio em português e sem acento (ex.: `Contas`, `Quadro`). Schema = nome em minúsculas.

**Por tenant?** (ADR 0033) Se os dados do módulo pertencem a uma conta, o módulo é tenant-scoped: copie o **Quadro**. Módulos globais (como Contas) copiam o **Contas**. Na dúvida, pergunte.

Lembre: módulos não se conhecem (ADR 0034). Se o módulo novo precisa de dados de outro, pare e discuta com o usuário antes de criar.

## 1. Copiar o esqueleto

Copie `src/Modules/Quadro` (ou `src/Modules/Contas`) para `src/Modules/{Modulo}`, **sem** agregados, casos de uso, migrações além da `0001` e testes de segurança. Renomeie `Quadro` → `{Modulo}` e `quadro` → `{modulo}` em nomes de arquivo, namespaces, SQL e strings. Ajuste `IsTenantScoped` no `{Modulo}Startup`.

Resultado esperado:

```
src/Modules/{Modulo}/
  Domain/            AssemblyReference.cs
  Application/       AssemblyReference.cs, Contracts/I{Modulo}Module.cs
  Infrastructure/    {Modulo}Module.cs, {Modulo}Context.cs, Configuration/{Modulo}Startup.cs, Configuration/{Modulo}CompositionRoot.cs,
                     Database/Migrations/0001_criar_schema.sql
  Tests/ArchTests        {Modulo}ArchitectureTests.cs
  Tests/IntegrationTests {Modulo}Database.cs (SetUpFixture) e SeedWork/TestBase.cs
```

Não crie projeto `UnitTests` nem `IntegrationEvents` (ADR 0034, 0035). Sem comentários nos arquivos copiados.

## 2. Registrar na solução

```bash
for p in $(find src/Modules/{Modulo} -name "*.csproj" -not -path "*/Tests/*"); do dotnet sln Service.Kanban.Study.slnx add "$p" --solution-folder Modules/{Modulo}; done
for p in $(find src/Modules/{Modulo}/Tests -name "*.csproj"); do dotnet sln Service.Kanban.Study.slnx add "$p" --solution-folder Modules/{Modulo}/Tests; done
```

## 3. Registrar no host

Em `src/API/Service.Kanban.Study.API/Configuration/Modules/ModulesConfiguration.cs`, uma linha em cada membro, como o Quadro:

- `MigrationScripts`: `.. {Modulo}Startup.MigrationScripts,`
- `AddModules`: `services.AddSingleton<I{Modulo}Module, {Modulo}Module>();`
- `InitializeModules`: `{Modulo}Startup.Initialize(context);`
- `StopModulesAsync`: `await {Modulo}Startup.StopAsync();`

E `ProjectReference` para `src/Modules/{Modulo}/Infrastructure/...Infrastructure.csproj` em `src/API/Service.Kanban.Study.API/Service.Kanban.Study.API.csproj`.

Controllers não precisam de registro: quando houver o primeiro caso de uso, crie `API/Modules/{Modulo}/{Modulo}Permissions.cs` e o controller do recurso (veja `/new-command`).

## 4. Testes de arquitetura globais

Adicione em `src/Tests/ArchTests/Service.Kanban.Study.ArchTests.csproj` a referência à `Infrastructure` do módulo. O teste descobre o módulo pela pasta e falha com mensagem clara se faltar a referência.

## 5. Documentar

- `docs/domain/modules/{modulo}.md`: agregados, invariantes, eventos.
- Termos novos em `docs/domain/glossary.md`.

## 6. Verificar

`/verify`. Depois use `/new-aggregate` para o primeiro agregado.

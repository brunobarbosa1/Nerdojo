using Service.Kanban.Study.API.Configuration.Authorization;
using Service.Kanban.Study.API.Configuration.Errors;
using Service.Kanban.Study.API.Configuration.ExecutionContext;
using Service.Kanban.Study.API.Configuration.Modules;
using Service.Kanban.Study.API.Configuration.Tenancy;
using Service.Kanban.Study.BuildingBlocks.Application;
using Service.Kanban.Study.BuildingBlocks.Application.Emails;
using Service.Kanban.Study.BuildingBlocks.Application.IntegrationEvents;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Emails;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.EventBus;
using Serilog;

// Thin host (ADR 0005): controllers authenticate, authorize by permission, translate HTTP into commands/queries, return.
// No application logic here.
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog((_, logger) => logger
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] [{Module}] {Message:lj}{NewLine}{Exception}"));

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApplicationExceptionHandler>();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();
builder.Services.AddHttpContextAccessor();

builder.Services.AddSingleton<IExecutionContextAccessor, ExecutionContextAccessor>();
builder.Services.AddSingleton<IEventsBus, InMemoryEventsBus>();
builder.Services.AddSingleton<IEmailSender, LoggingEmailSender>();

builder.Services.AddPermissionBasedAuthorization();
builder.Services.AddModules();

var app = builder.Build();

if (args.Contains("migrate", StringComparer.OrdinalIgnoreCase))
{
    await ModulesConfiguration.MigrateDatabaseAsync(app.Configuration, app.Services.GetRequiredService<ILoggerFactory>());
    return;
}

app.UseExceptionHandler();
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseAuthentication();
app.UseMiddleware<TenantResolutionMiddleware>();
app.UseAuthorization();

app.MapOpenApi().AllowAnonymous();
app.MapHealthChecks("/health").AllowAnonymous();
app.MapControllers();

app.EnsureEveryEndpointRequiresPermission();

await app.RunAsync();

// Exposed for WebApplicationFactory-based tests.
public partial class Program
{
}

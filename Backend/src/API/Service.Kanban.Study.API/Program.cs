using Service.Kanban.Study.API.Configuration.Authentication;
using Service.Kanban.Study.API.Configuration.Authorization;
using Service.Kanban.Study.API.Configuration.Errors;
using Service.Kanban.Study.API.Configuration.ExecutionContext;
using Service.Kanban.Study.API.Configuration.Modules;
using Service.Kanban.Study.API.Configuration.RateLimiting;
using Service.Kanban.Study.API.Configuration.ReverseProxy;
using Service.Kanban.Study.API.Configuration.Tenancy;
using Service.Kanban.Study.BuildingBlocks.Application;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(kestrel => kestrel.Limits.MaxRequestBodySize = 64 * 1024);

builder.Services.AddSerilog((_, logger) => logger
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] [{Module}] {Message:lj}{NewLine}{Exception}"));

builder.Services
    .AddControllers(mvc => mvc.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true)
    .ConfigureApiBehaviorOptions(api => api.InvalidModelStateResponseFactory = InvalidRequestResponse.ForMalformedRequest)
    .AddJsonOptions(json => json.AllowInputFormatterExceptionMessages = false);
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApplicationExceptionHandler>();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();
builder.Services.AddHttpContextAccessor();
builder.Services.AddTrustedReverseProxy();

builder.Services.AddSingleton<IExecutionContextAccessor, ExecutionContextAccessor>();

builder.Services.AddCookieJwtAuthentication();
builder.Services.AddPermissionBasedAuthorization();
builder.Services.AddRateLimitPolicies();
builder.Services.AddModules();

var app = builder.Build();

if (args.Contains("migrate", StringComparer.OrdinalIgnoreCase))
{
    await ModulesConfiguration.MigrateDatabaseAsync(app.Configuration, app.Services.GetRequiredService<ILoggerFactory>());
    return;
}

app.WarnWhenNoReverseProxyIsTrusted();
app.UseForwardedHeaders();
app.UseExceptionHandler();
app.UseMiddleware<CorrelationIdMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerUI(swagger =>
    {
        swagger.DocumentTitle = "Kanban de Estudos";
        swagger.SwaggerEndpoint("/openapi/v1.json", "Kanban de Estudos v1");
    });
}

app.UseAuthentication();
app.UseRateLimiter();
app.UseMiddleware<TenantResolutionMiddleware>();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
}

app.MapHealthChecks("/health").AllowAnonymous();
app.MapControllers();

app.EnsureEveryEndpointRequiresPermission();

await app.RunAsync();

public partial class Program
{
}

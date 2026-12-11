using Service.Kanban.Study.BuildingBlocks.Application;
using Service.Kanban.Study.BuildingBlocks.Application.Emails;
using Microsoft.Extensions.Logging;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;

/// Everything the host hands to a module when initializing it (ADR 0006, 0016).
/// Every module's Startup.Initialize receives exactly this object.
public sealed record ModuleStartupContext(
    string ConnectionString,
    IExecutionContextAccessor ExecutionContextAccessor,
    ILoggerFactory LoggerFactory,
    IEmailSender EmailSender,
    ModuleProcessingOptions ProcessingOptions);

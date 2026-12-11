using Service.Kanban.Study.BuildingBlocks.Application;
using Microsoft.Extensions.Logging;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;

public sealed record ModuleStartupContext(
    string ConnectionString,
    IExecutionContextAccessor ExecutionContextAccessor,
    ILoggerFactory LoggerFactory);

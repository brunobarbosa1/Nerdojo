using System.Text.Json;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Serialization;

/// Single serializer configuration for outbox, inbox and internal commands (ADR 0023).
internal static class JsonSerialization
{
    public static JsonSerializerOptions Options { get; } = new(JsonSerializerDefaults.General);
}

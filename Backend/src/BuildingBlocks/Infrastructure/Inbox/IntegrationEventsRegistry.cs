using Service.Kanban.Study.BuildingBlocks.Application.IntegrationEvents;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Inbox;

/// The integration events a module subscribes to, by full name, so inbox rows can be deserialized.
internal sealed class IntegrationEventsRegistry
{
    private readonly Dictionary<string, Type> _typesByName = new(StringComparer.Ordinal);

    public IntegrationEventsRegistry(IEnumerable<Type> subscribedIntegrationEvents)
    {
        foreach (var type in subscribedIntegrationEvents)
        {
            if (!type.IsSubclassOf(typeof(IntegrationEvent)))
            {
                throw new InvalidOperationException($"{type} is not an integration event.");
            }

            _typesByName.Add(GetName(type), type);
        }
    }

    public IReadOnlyCollection<Type> SubscribedTypes => _typesByName.Values;

    public static string GetName(Type integrationEventType) =>
        integrationEventType.FullName ?? integrationEventType.Name;

    public Type GetIntegrationEventType(string name) =>
        _typesByName.TryGetValue(name, out var type)
            ? type
            : throw new InvalidOperationException($"Integration event '{name}' is not subscribed by this module.");
}

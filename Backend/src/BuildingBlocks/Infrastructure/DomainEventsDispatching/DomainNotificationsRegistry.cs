using System.Reflection;
using Service.Kanban.Study.BuildingBlocks.Application.Events;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.DomainEventsDispatching;

/// Maps domain event types to their notification types (found by convention in the Application assembly)
/// and notification names to types, so outbox rows can be deserialized. Replaces the original manual BiDictionary.
internal sealed class DomainNotificationsRegistry
{
    private readonly Dictionary<Type, Type> _notificationTypeByDomainEventType = [];
    private readonly Dictionary<string, Type> _notificationTypeByName = new(StringComparer.Ordinal);

    public DomainNotificationsRegistry(Assembly applicationAssembly)
    {
        var notificationTypes = applicationAssembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false });

        foreach (var notificationType in notificationTypes)
        {
            var notificationInterface = notificationType.GetInterfaces()
                .FirstOrDefault(@interface => @interface.IsGenericType
                    && @interface.GetGenericTypeDefinition() == typeof(IDomainEventNotification<>));

            if (notificationInterface is null)
            {
                continue;
            }

            var domainEventType = notificationInterface.GetGenericArguments()[0];

            if (!_notificationTypeByDomainEventType.TryAdd(domainEventType, notificationType))
            {
                throw new InvalidOperationException(
                    $"Domain event {domainEventType.Name} has more than one notification type. Keep exactly one.");
            }

            _notificationTypeByName.Add(notificationType.Name, notificationType);
        }
    }

    public Type? FindNotificationType(Type domainEventType) =>
        _notificationTypeByDomainEventType.GetValueOrDefault(domainEventType);

    public string GetName(Type notificationType) => notificationType.Name;

    public Type GetNotificationType(string name) =>
        _notificationTypeByName.TryGetValue(name, out var type)
            ? type
            : throw new InvalidOperationException($"Unknown notification type '{name}'.");
}

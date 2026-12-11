using System.Collections;
using System.Reflection;
using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.BuildingBlocks.Testing.Domain;

/// Walks an aggregate (and its child entities) to read or clear domain events,
/// so unit tests only use the public API of the domain model (README §3.10).
public static class DomainEventsTestHelper
{
    public static IReadOnlyList<IDomainEvent> GetAllDomainEvents(Entity aggregate)
    {
        var domainEvents = new List<IDomainEvent>();
        Visit(aggregate, entity => domainEvents.AddRange(entity.DomainEvents), new HashSet<object>(ReferenceEqualityComparer.Instance));
        return domainEvents;
    }

    public static void ClearAllDomainEvents(Entity aggregate)
    {
        Visit(aggregate, entity => entity.ClearDomainEvents(), new HashSet<object>(ReferenceEqualityComparer.Instance));
    }

    private static void Visit(Entity entity, Action<Entity> action, HashSet<object> visited)
    {
        if (!visited.Add(entity))
        {
            return;
        }

        action(entity);

        foreach (var field in GetAllInstanceFields(entity.GetType()))
        {
            var value = field.GetValue(entity);
            if (value is Entity childEntity)
            {
                Visit(childEntity, action, visited);
            }
            else if (value is IEnumerable items and not string)
            {
                foreach (var item in items)
                {
                    if (item is Entity childItem)
                    {
                        Visit(childItem, action, visited);
                    }
                }
            }
        }
    }

    private static IEnumerable<FieldInfo> GetAllInstanceFields(Type? type)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        while (type is not null && type != typeof(object))
        {
            foreach (var field in type.GetFields(flags))
            {
                yield return field;
            }

            type = type.BaseType;
        }
    }
}

using Service.Kanban.Study.BuildingBlocks.Domain;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Data;

/// Stores a strongly typed id as a uuid column. Registered for every TypedIdValueBase in the module's
/// domain assembly by ModuleDbContext, so entity configurations never need to mention it.
public sealed class TypedIdValueConverter<TTypedId> : ValueConverter<TTypedId, Guid>
    where TTypedId : TypedIdValueBase
{
    public TypedIdValueConverter()
        : base(id => id.Value, value => Create(value))
    {
    }

    private static TTypedId Create(Guid value) =>
        (TTypedId)(Activator.CreateInstance(typeof(TTypedId), value)
            ?? throw new InvalidOperationException($"Could not create {typeof(TTypedId).Name}."));
}

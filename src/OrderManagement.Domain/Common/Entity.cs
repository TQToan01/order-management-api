namespace OrderManagement.Domain.Common;

/// <summary>Base type for objects with a stable identity.</summary>
public abstract class Entity
{
    protected Entity(Guid id)
    {
        Id = id;
    }

    protected Entity()
    {
    }

    public Guid Id { get; private init; }
}

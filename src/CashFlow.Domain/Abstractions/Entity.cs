namespace CashFlow.Domain.Abstractions;

public abstract class Entity : AuditableEntity
{
    public Guid Id { get; private set; }

    public Entity()
    {
        Id = Guid.NewGuid();
    }
}

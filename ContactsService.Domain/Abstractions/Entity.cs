namespace ContactsService.Domain.Abstractions;

public abstract class Entity<T>
{
    public T Id { get; protected set; } = default!;
    protected Entity(T id) => Id = id;
    protected Entity() { }
}
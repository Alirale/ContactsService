namespace ContactsService.Domain.Abstractions;

public abstract class ValueObject
{
    protected abstract IEnumerable<object?> EqualityComponents { get; }

    public override bool Equals(object? obj) =>
        obj is ValueObject other &&
        GetType() == other.GetType() &&
        EqualityComponents.SequenceEqual(other.EqualityComponents);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var component in EqualityComponents)
            hash.Add(component);
        return hash.ToHashCode();
    }

    public static bool operator ==(ValueObject? left, ValueObject? right) => Equals(left, right);
    public static bool operator !=(ValueObject? left, ValueObject? right) => !Equals(left, right);
}

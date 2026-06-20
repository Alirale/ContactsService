namespace ContactsService.Domain.Abstractions;

public sealed record Error(string Code, string Message)
{
    public static readonly Error None = new(string.Empty, string.Empty);
    public Error(string code) : this(code, code) { }
}
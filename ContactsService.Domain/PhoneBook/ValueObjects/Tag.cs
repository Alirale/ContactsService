using ContactsService.Domain.Abstractions;

namespace ContactsService.Domain.PhoneBook.ValueObjects;

public sealed class Tag : ValueObject
{
    public const int MaxLength = 100;
    private Tag(string value) => Value = value;
    public string Value { get; }

    protected override IEnumerable<object?> EqualityComponents => [Value.ToLowerInvariant()];

    public static Result<Tag> Create(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return Result.Failure<Tag>(Errors.Required);

        var trimmed = input.Trim();

        if (trimmed.Length > MaxLength)
            return Result.Failure<Tag>(Errors.TooLong);

        return Result.Success(new Tag(trimmed));
    }

    public static class Errors
    {
        public static readonly Error Required = new(ErrorCodes.Tag.Required);
        public static readonly Error TooLong = new(ErrorCodes.Tag.TooLong);
    }
}
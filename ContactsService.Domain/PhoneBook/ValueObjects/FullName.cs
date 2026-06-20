using ContactsService.Domain.Abstractions;

namespace ContactsService.Domain.PhoneBook.ValueObjects;

public sealed class FullName : ValueObject
{
    public const int MaxLength = 100;

    private FullName(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
    }

    public string FirstName { get; }
    public string LastName { get; }
    public string Display => $"{FirstName} {LastName}";

    protected override IEnumerable<object?> EqualityComponents => [FirstName, LastName];

    public static Result<FullName> Create(string? firstName, string? lastName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            return Result.Failure<FullName>(Errors.FirstNameRequired);

        if (string.IsNullOrWhiteSpace(lastName))
            return Result.Failure<FullName>(Errors.LastNameRequired);

        var trimmedFirst = firstName.Trim();
        var trimmedLast = lastName.Trim();

        if (trimmedFirst.Length > MaxLength)
            return Result.Failure<FullName>(Errors.FirstNameTooLong);

        if (trimmedLast.Length > MaxLength)
            return Result.Failure<FullName>(Errors.LastNameTooLong);

        return Result.Success(new FullName(trimmedFirst, trimmedLast));
    }

    public static class Errors
    {
        public static readonly Error FirstNameRequired = new(ErrorCodes.FullName.FirstNameRequired);
        public static readonly Error LastNameRequired = new(ErrorCodes.FullName.LastNameRequired);
        public static readonly Error FirstNameTooLong = new(ErrorCodes.FullName.FirstNameTooLong);
        public static readonly Error LastNameTooLong = new(ErrorCodes.FullName.LastNameTooLong);
    }
}
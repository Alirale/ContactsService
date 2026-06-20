using System.Text.RegularExpressions;
using ContactsService.Domain.Abstractions;

namespace ContactsService.Domain.PhoneBook.ValueObjects;

public sealed class PhoneNumber : ValueObject
{
    private static readonly Regex Pattern = new(@"^\+?[0-9]{7,15}$", RegexOptions.Compiled);

    private PhoneNumber(string value) => Value = value;

    public string Value { get; }

    protected override IEnumerable<object?> EqualityComponents => [Value];

    public static Result<PhoneNumber> Create(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return Result.Failure<PhoneNumber>(Errors.Required);

        var normalized = Normalize(input);

        if (!Pattern.IsMatch(normalized))
            return Result.Failure<PhoneNumber>(Errors.Invalid);

        return Result.Success(new PhoneNumber(normalized));
    }

    private static string Normalize(string input)
    {
        var trimmed = input.Trim();
        var digits = new string(trimmed.Where(char.IsDigit).Select(ToEnglishDigit).ToArray());
        return trimmed.StartsWith('+') ? "+" + digits : digits;
    }

    private static char ToEnglishDigit(char c) => c switch
    {
        >= '۰' and <= '۹' => (char)('0' + (c - '۰')),
        >= '٠' and <= '٩' => (char)('0' + (c - '٠')),
        _ => c
    };

    public static class Errors
    {
        public static readonly Error Required = new(ErrorCodes.PhoneNumber.Required);
        public static readonly Error Invalid = new(ErrorCodes.PhoneNumber.Invalid);
    }
}

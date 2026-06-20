using ContactsService.Domain.PhoneBook.ValueObjects;
using FluentAssertions;

namespace ContactsService.Tests.Domain;

public class PhoneNumberTests
{
    [Theory]
    [InlineData("0912 345 6789", "09123456789")]
    [InlineData("۰۹۱۲۳۴۵۶۷۸۹", "09123456789")]
    public void Create_normalizes_valid_numbers(string input, string expected)
    {
        var result = PhoneNumber.Create(input);

        result.IsSuccess.Should().BeTrue();
        result.Value.Value.Should().Be(expected);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-a-phone")]
    public void Create_fails_for_invalid_input(string input)
    {
        PhoneNumber.Create(input).IsFailure.Should().BeTrue();
    }
}
using ContactsService.Domain.PhoneBook.ValueObjects;
using FluentAssertions;
using Xunit;

namespace ContactsService.Tests.Domain;

public class FullNameTests
{
    [Fact]
    public void Create_succeeds_with_persian_names()
    {
        FullName.Create("علی", "یعقوبی").IsSuccess.Should().BeTrue();
    }

    [Theory]
    [InlineData("", "یعقوبی")]
    [InlineData("علی", "")]
    public void Create_fails_when_a_part_is_missing(string first, string last)
    {
        FullName.Create(first, last).IsFailure.Should().BeTrue();
    }
}

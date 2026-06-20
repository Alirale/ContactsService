using ContactsService.Domain.PhoneBook.ValueObjects;
using FluentAssertions;
using Xunit;

namespace ContactsService.Tests.Domain;

public class TagTests
{
    [Fact]
    public void Matches_ignores_case()
    {
        var work = Tag.Create("Work").Value;

        work.Should().Be(Tag.Create("work").Value);
    }

    [Fact]
    public void Create_fails_when_blank()
    {
        Tag.Create("   ").IsFailure.Should().BeTrue();
    }
}
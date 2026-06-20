using ContactsService.Domain.PhoneBook.Entities;
using FluentAssertions;

namespace ContactsService.Tests.Domain;

public class ContactTests
{
    private static Contact NewContact() =>
        Contact.Create(Guid.NewGuid(), 1, "علی", "یعقوبی", "09123456789", "Work", DateTime.Now).Value;

    [Fact]
    public void Create_succeeds_with_valid_data()
    {
        Contact.Create(Guid.NewGuid(), 1, "علی", "یعقوبی", "09123456789", "work", DateTime.Now)
            .IsSuccess.Should().BeTrue();
    }

    [Fact]
    public void Update_changes_nothing_when_a_field_is_invalid()
    {
        var contact = NewContact();

        var result = contact.Update("رضا", "کریمی", "bad-phone", "friend");

        result.IsFailure.Should().BeTrue();
        contact.Name.FirstName.Should().Be("علی");
        contact.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public void Create_fails_when_userId_is_not_positive()
    {
        Contact.Create(Guid.NewGuid(), 0, "علی", "یعقوبی", "09123456789", "work", DateTime.Now)
            .IsFailure.Should().BeTrue();
    }
}

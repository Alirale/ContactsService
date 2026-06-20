using ContactsService.Application.Abstractions.Persistence;
using ContactsService.Application.Contacts;
using ContactsService.Application.Contacts.Commands;
using ContactsService.Application.Contacts.Commands.Handlers;
using ContactsService.Domain.Abstractions;
using ContactsService.Domain.PhoneBook.Entities;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace ContactsService.Tests.Application;

public class UpdateContactHandlerTests
{
    private readonly Mock<IContactRepository> _repository = new();

    private UpdateContactHandler UpdateHandler() => new(_repository.Object, NullLogger<UpdateContactHandler>.Instance);

    private static Contact ExistingContact() =>
        Contact.Create(Guid.NewGuid(), 1, "علی", "یعقوبی", "09123456789", "work", DateTime.Now).Value;

    [Fact]
    public async Task Applies_the_change_and_saves_when_contact_exists_and_input_is_valid()
    {
        _repository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<long>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success(ExistingContact()));
        _repository.Setup(r => r.UpdateAsync(It.IsAny<Contact>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success());

        var command = new UpdateContactCommand(1, Guid.NewGuid(), "رضا", "کریمی", "09120000000", "خانواده");
        var result = await UpdateHandler().Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        _repository.Verify(r => r.UpdateAsync(
            It.Is<Contact>(c => c.Name.FirstName == "رضا"), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Fails_with_not_found_and_does_not_save_when_contact_is_missing()
    {
        _repository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<long>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<Contact>(ContactErrors.NotFound));

        var command = new UpdateContactCommand(1, Guid.NewGuid(), "علی", "یعقوبی", "09123456789", "کار");
        var result = await UpdateHandler().Handle(command, CancellationToken.None);

        result.Error.Code.Should().Be("Contact.NotFound");
        _repository.Verify(r => r.UpdateAsync(It.IsAny<Contact>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Fails_and_does_not_save_when_input_is_invalid()
    {
        _repository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<long>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success(ExistingContact()));

        var command = new UpdateContactCommand(1, Guid.NewGuid(), "رضا", "کریمی", "bad-phone", "خانواده");
        var result = await UpdateHandler().Handle(command, CancellationToken.None);

        result.Error.Code.Should().Be("PhoneNumber.Invalid");
        _repository.Verify(r => r.UpdateAsync(It.IsAny<Contact>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}

using ContactsService.Application.Abstractions.Persistence;
using ContactsService.Application.Contacts.Commands;
using ContactsService.Application.Contacts.Commands.Handlers;
using ContactsService.Domain.Abstractions;
using ContactsService.Domain.PhoneBook.Entities;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace ContactsService.Tests.Application;

public class CreateContactHandlerTests
{
    private readonly Mock<IContactRepository> _repository = new();

    private CreateContactHandler Handler() => new(_repository.Object, NullLogger<CreateContactHandler>.Instance);

    [Fact]
    public async Task Saves_and_returns_id_when_input_is_valid()
    {
        _repository.Setup(r => r.AddAsync(It.IsAny<Contact>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success());

        var result = await Handler().Handle(new CreateContactCommand(1, "علی", "یعقوبی", "09123456789", "work"), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        _repository.Verify(r => r.AddAsync(It.IsAny<Contact>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Fails_and_does_not_save_when_phone_is_invalid()
    {
        var result = await Handler().Handle(new CreateContactCommand(1, "علی", "یعقوبی", "bad", "work"), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("PhoneNumber.Invalid");
        _repository.Verify(r => r.AddAsync(It.IsAny<Contact>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}

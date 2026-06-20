using ContactsService.Application.Abstractions.Persistence;
using ContactsService.Application.Common;
using ContactsService.Application.Contacts;
using ContactsService.Application.Contacts.Queries;
using ContactsService.Application.Contacts.Queries.Handlers;
using ContactsService.Domain.PhoneBook.Entities;
using ContactsService.Domain.PhoneBook.ValueObjects;
using FluentAssertions;
using Mapster;
using Moq;

namespace ContactsService.Tests.Application;

public class GetContactsByTagHandlerTests
{
    public GetContactsByTagHandlerTests() =>
        new ContactMappingConfig().Register(TypeAdapterConfig.GlobalSettings);

    [Fact]
    public async Task Maps_repository_results_to_response()
    {
        var contact = Contact.Create(Guid.NewGuid(), 1, "علی", "یعقوبی", "09123456789", "work", DateTime.Now).Value;
        var repository = new Mock<IContactRepository>();
        repository
            .Setup(r => r.GetByTagAsync(It.IsAny<long>(), It.IsAny<Tag>(), 1, 20, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<Contact>([contact], 1, 20, 1));

        var result = await new GetContactsByTagHandler(repository.Object)
            .Handle(new GetContactsByTagQuery(1, "work", 1, 20), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Should().ContainSingle().Which.FirstName.Should().Be("علی");
    }
}

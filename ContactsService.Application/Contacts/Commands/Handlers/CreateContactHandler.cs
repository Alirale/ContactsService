using ContactsService.Application.Abstractions.Persistence;
using ContactsService.Application.Diagnostics;
using ContactsService.Domain.Abstractions;
using ContactsService.Domain.PhoneBook.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ContactsService.Application.Contacts.Commands.Handlers;

public sealed class CreateContactHandler(IContactRepository contacts, ILogger<CreateContactHandler> logger)
    : IRequestHandler<CreateContactCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateContactCommand command, CancellationToken cancellationToken)
    {
        var id = Guid.NewGuid();

        var contact = Contact.Create(id, command.UserId, command.FirstName, command.LastName, command.Phone, command.Tag, DateTime.Now);
        if (contact.IsFailure)
        {
            logger.LogWarning("[Contact.Create] Invalid | Code={Code}", contact.Error.Code);
            return Result.Failure<Guid>(contact.Error);
        }

        var add = await contacts.AddAsync(contact.Value, cancellationToken);
        if (add.IsFailure)
        {
            logger.LogWarning("[Contact.Create] NotAdded | Code={Code}", add.Error.Code);
            return Result.Failure<Guid>(add.Error);
        }

        logger.LogInformation("[Contact.Create] Created | Id={Id}", id);
        ApplicationDiagnostics.ContactsCreated.Add(1);
        return Result.Success(id);
    }
}
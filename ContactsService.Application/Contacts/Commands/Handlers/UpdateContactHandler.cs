using ContactsService.Application.Abstractions.Persistence;
using ContactsService.Application.Diagnostics;
using ContactsService.Domain.Abstractions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ContactsService.Application.Contacts.Commands.Handlers;

public sealed class UpdateContactHandler(IContactRepository contacts, ILogger<UpdateContactHandler> logger)
    : IRequestHandler<UpdateContactCommand, Result>
{
    public async Task<Result> Handle(UpdateContactCommand command, CancellationToken cancellationToken)
    {
        var found = await contacts.GetByIdAsync(command.Id, command.UserId, cancellationToken);
        if (found.IsFailure)
        {
            logger.LogWarning("[Contact.Update] NotFound | Id={Id}", command.Id);
            return Result.Failure(found.Error);
        }

        var contact = found.Value;

        var update = contact.Update(command.FirstName, command.LastName, command.Phone, command.Tag);
        if (update.IsFailure)
        {
            logger.LogWarning("[Contact.Update] Invalid | Id={Id} | Code={Code}", command.Id, update.Error.Code);
            return update;
        }

        var saved = await contacts.UpdateAsync(contact, cancellationToken);
        if (saved.IsSuccess)
        {
            logger.LogInformation("[Contact.Update] Updated | Id={Id}", command.Id);
            ApplicationDiagnostics.ContactsUpdated.Add(1);
        }

        return saved;
    }
}
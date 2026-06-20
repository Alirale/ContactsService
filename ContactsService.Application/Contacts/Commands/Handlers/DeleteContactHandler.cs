using ContactsService.Application.Abstractions.Persistence;
using ContactsService.Application.Diagnostics;
using ContactsService.Domain.Abstractions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ContactsService.Application.Contacts.Commands.Handlers;

public sealed class DeleteContactHandler(IContactRepository contacts, ILogger<DeleteContactHandler> logger)
    : IRequestHandler<DeleteContactCommand, Result>
{
    public async Task<Result> Handle(DeleteContactCommand command, CancellationToken cancellationToken)
    {
        var result = await contacts.DeleteAsync(command.Id, command.UserId, cancellationToken);

        if (result.IsSuccess)
        {
            logger.LogInformation("[Contact.Delete] Deleted | Id={Id}", command.Id);
            ApplicationDiagnostics.ContactsDeleted.Add(1);
        }
        else
            logger.LogWarning("[Contact.Delete] NotFound | Id={Id}", command.Id);

        return result;
    }
}
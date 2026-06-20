using ContactsService.Application.Abstractions.Persistence;
using ContactsService.Application.Contacts.ViewModels;
using ContactsService.Domain.Abstractions;
using Mapster;
using MediatR;

namespace ContactsService.Application.Contacts.Queries.Handlers;

public sealed class GetContactByIdHandler(IContactRepository contacts)
    : IRequestHandler<GetContactByIdQuery, Result<ContactResponse>>
{
    public async Task<Result<ContactResponse>> Handle(GetContactByIdQuery query, CancellationToken cancellationToken)
    {
        var contact = await contacts.GetByIdAsync(query.Id, query.UserId, cancellationToken);

        return contact.IsFailure
            ? Result.Failure<ContactResponse>(contact.Error)
            : Result.Success(contact.Value.Adapt<ContactResponse>());
    }
}

using ContactsService.Application.Abstractions.Persistence;
using ContactsService.Application.Common;
using ContactsService.Application.Contacts.ViewModels;
using ContactsService.Domain.Abstractions;
using ContactsService.Domain.PhoneBook.ValueObjects;
using Mapster;
using MediatR;

namespace ContactsService.Application.Contacts.Queries.Handlers;

public sealed class GetContactsByTagHandler(IContactRepository contacts)
    : IRequestHandler<GetContactsByTagQuery, Result<PagedResult<ContactResponse>>>
{
    public async Task<Result<PagedResult<ContactResponse>>> Handle(GetContactsByTagQuery query, CancellationToken cancellationToken)
    {
        var tag = Tag.Create(query.Tag);
        if (tag.IsFailure)
            return Result.Failure<PagedResult<ContactResponse>>(tag.Error);

        var page = await contacts.GetByTagAsync(query.UserId, tag.Value, query.PageNumber, query.PageSize, cancellationToken);

        return Result.Success(page.Adapt<PagedResult<ContactResponse>>());
    }
}

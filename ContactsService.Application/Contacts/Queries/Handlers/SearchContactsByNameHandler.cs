using ContactsService.Application.Abstractions.Persistence;
using ContactsService.Application.Common;
using ContactsService.Application.Contacts.ViewModels;
using ContactsService.Domain.Abstractions;
using Mapster;
using MediatR;

namespace ContactsService.Application.Contacts.Queries.Handlers;

public sealed class SearchContactsByNameHandler(IContactRepository contacts)
    : IRequestHandler<SearchContactsByNameQuery, Result<PagedResult<ContactResponse>>>
{
    public async Task<Result<PagedResult<ContactResponse>>> Handle(SearchContactsByNameQuery query, CancellationToken cancellationToken)
    {
        var term = query.Term.Trim();

        var page = await contacts.SearchByNameAsync(query.UserId, term, query.PageNumber, query.PageSize, cancellationToken);

        return Result.Success(page.Adapt<PagedResult<ContactResponse>>());
    }
}

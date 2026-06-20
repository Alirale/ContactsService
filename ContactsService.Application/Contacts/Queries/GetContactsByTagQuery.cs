using ContactsService.Application.Common;
using ContactsService.Application.Contacts.ViewModels;
using ContactsService.Domain.Abstractions;
using MediatR;

namespace ContactsService.Application.Contacts.Queries;

public sealed record GetContactsByTagQuery(long UserId, string Tag, int PageNumber, int PageSize) 
    : IRequest<Result<PagedResult<ContactResponse>>>;
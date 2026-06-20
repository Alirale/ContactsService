using ContactsService.Application.Contacts.ViewModels;
using ContactsService.Domain.Abstractions;
using MediatR;

namespace ContactsService.Application.Contacts.Queries;

public sealed record GetContactByIdQuery(long UserId, Guid Id) : IRequest<Result<ContactResponse>>;

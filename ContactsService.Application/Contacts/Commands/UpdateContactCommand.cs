using ContactsService.Domain.Abstractions;
using MediatR;

namespace ContactsService.Application.Contacts.Commands;

public sealed record UpdateContactCommand(long UserId, Guid Id, string FirstName, string LastName, string Phone, string Tag) : IRequest<Result>;
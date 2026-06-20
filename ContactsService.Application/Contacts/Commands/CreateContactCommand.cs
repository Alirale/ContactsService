using ContactsService.Domain.Abstractions;
using MediatR;

namespace ContactsService.Application.Contacts.Commands;

public sealed record CreateContactCommand(long UserId, string FirstName, string LastName, string Phone, string Tag) : IRequest<Result<Guid>>;
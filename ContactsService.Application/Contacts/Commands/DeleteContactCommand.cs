using ContactsService.Domain.Abstractions;
using MediatR;

namespace ContactsService.Application.Contacts.Commands;

public sealed record DeleteContactCommand(long UserId, Guid Id) : IRequest<Result>;
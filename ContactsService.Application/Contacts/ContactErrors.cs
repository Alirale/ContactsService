using ContactsService.Domain.Abstractions;

namespace ContactsService.Application.Contacts;

public static class ContactErrors
{
    public static readonly Error NotFound = new(ErrorCodes.Contact.NotFound);
    public static readonly Error AlreadyExists = new(ErrorCodes.Contact.AlreadyExists);
}
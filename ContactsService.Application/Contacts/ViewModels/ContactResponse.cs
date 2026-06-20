namespace ContactsService.Application.Contacts.ViewModels;

public sealed record ContactResponse(Guid Id, string FirstName, string LastName, string Phone, string Tag, DateTime CreatedAt, DateTime? UpdatedAt);
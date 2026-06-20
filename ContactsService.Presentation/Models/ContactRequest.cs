namespace ContactsService.Presentation.Models;

public sealed record ContactRequest(long UserId, string FirstName, string LastName, string Phone, string Tag);
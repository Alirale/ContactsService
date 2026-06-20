namespace ContactsService.Domain.Abstractions;
public static class ErrorCodes
{
    public static class FullName
    {
        public const string FirstNameRequired = "FullName.FirstNameRequired";
        public const string LastNameRequired = "FullName.LastNameRequired";
        public const string FirstNameTooLong = "FullName.FirstNameTooLong";
        public const string LastNameTooLong = "FullName.LastNameTooLong";
    }

    public static class PhoneNumber
    {
        public const string Required = "PhoneNumber.Required";
        public const string Invalid = "PhoneNumber.Invalid";
    }

    public static class Tag
    {
        public const string Required = "Tag.Required";
        public const string TooLong = "Tag.TooLong";
    }

    public static class Contact
    {
        public const string NotFound = "Contact.NotFound";
        public const string AlreadyExists = "Contact.AlreadyExists";
        public const string InvalidUserId = "Contact.InvalidUserId";
    }
}
using ContactsService.Domain.Abstractions;

namespace ContactsService.Application.Localization;

public static class FaExceptionMessage
{
    public static class Contact
    {
        public const string FirstNameRequired = "نام الزامی است.";
        public const string LastNameRequired = "نام خانوادگی الزامی است.";
        public const string PhoneRequired = "شماره تلفن الزامی است.";
        public const string TagRequired = "برچسب الزامی است.";
        public const string IdRequired = "شناسهٔ مخاطب الزامی است.";
        public const string NotFound = "مخاطب یافت نشد.";
        public const string AlreadyExists = "مخاطبی با این شناسه از قبل وجود دارد.";
        public const string FirstNameTooLong = "طول نام نباید بیش از ۱۰۰ کاراکتر باشد.";
        public const string LastNameTooLong = "طول نام خانوادگی نباید بیش از ۱۰۰ کاراکتر باشد.";
        public const string PhoneInvalid = "شماره تلفن نامعتبر است.";
        public const string TagTooLong = "طول برچسب نباید بیش از ۱۰۰ کاراکتر باشد.";
        public const string InvalidUserId = "شناسهٔ کاربر نامعتبر است.";
    }

    public static class Search
    {
        public const string TermRequired = "عبارت جست‌وجو الزامی است.";
        public const string TagRequired = "برچسب الزامی است.";
        public const string PageNumberMin = "شمارهٔ صفحه باید حداقل ۱ باشد.";
        public const string PageSizeMin = "اندازهٔ صفحه باید حداقل ۱ باشد.";
        public const string PageSizeMax = "اندازهٔ صفحه نباید بیش از ۱۰۰ باشد.";
    }

    private static readonly Dictionary<string, string> ByCode = new()
    {
        ["FullName.FirstNameRequired"] = Contact.FirstNameRequired,
        ["FullName.LastNameRequired"] = Contact.LastNameRequired,
        ["FullName.FirstNameTooLong"] = Contact.FirstNameTooLong,
        ["FullName.LastNameTooLong"] = Contact.LastNameTooLong,
        ["PhoneNumber.Required"] = Contact.PhoneRequired,
        ["PhoneNumber.Invalid"] = Contact.PhoneInvalid,
        ["Tag.Required"] = Contact.TagRequired,
        ["Tag.TooLong"] = Contact.TagTooLong,
        ["Contact.NotFound"] = Contact.NotFound,
        ["Contact.AlreadyExists"] = Contact.AlreadyExists,
        ["Contact.InvalidUserId"] = Contact.InvalidUserId,
    };

    public static string Resolve(Error error) => ByCode.GetValueOrDefault(error.Code, error.Message);
}

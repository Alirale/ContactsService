using ContactsService.Application.Contacts.Commands;
using ContactsService.Application.Localization;
using FluentValidation;

namespace ContactsService.Application.Contacts.Validators;

public sealed class UpdateContactValidator : AbstractValidator<UpdateContactCommand>
{
    public UpdateContactValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage(FaExceptionMessage.Contact.IdRequired);
        RuleFor(x => x.FirstName).NotEmpty().WithMessage(FaExceptionMessage.Contact.FirstNameRequired);
        RuleFor(x => x.LastName).NotEmpty().WithMessage(FaExceptionMessage.Contact.LastNameRequired);
        RuleFor(x => x.Phone).NotEmpty().WithMessage(FaExceptionMessage.Contact.PhoneRequired);
        RuleFor(x => x.Tag).NotEmpty().WithMessage(FaExceptionMessage.Contact.TagRequired);
    }
}

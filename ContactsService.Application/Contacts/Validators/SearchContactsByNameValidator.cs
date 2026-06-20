using ContactsService.Application.Contacts.Queries;
using ContactsService.Application.Localization;
using FluentValidation;

namespace ContactsService.Application.Contacts.Validators;

public sealed class SearchContactsByNameValidator : AbstractValidator<SearchContactsByNameQuery>
{
    public SearchContactsByNameValidator()
    {
        RuleFor(x => x.Term).Must(term => !string.IsNullOrWhiteSpace(term)).WithMessage(FaExceptionMessage.Search.TermRequired);
        RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(1).WithMessage(FaExceptionMessage.Search.PageNumberMin);
        RuleFor(x => x.PageSize).GreaterThanOrEqualTo(1).WithMessage(FaExceptionMessage.Search.PageSizeMin)
            .LessThanOrEqualTo(100).WithMessage(FaExceptionMessage.Search.PageSizeMax);
    }
}

using ContactsService.Application.Contacts.Queries;
using ContactsService.Application.Localization;
using FluentValidation;

namespace ContactsService.Application.Contacts.Validators;

public sealed class GetContactsByTagValidator : AbstractValidator<GetContactsByTagQuery>
{
    public GetContactsByTagValidator()
    {
        RuleFor(x => x.Tag).NotEmpty().WithMessage(FaExceptionMessage.Search.TagRequired);
        RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(1).WithMessage(FaExceptionMessage.Search.PageNumberMin);
        RuleFor(x => x.PageSize).GreaterThanOrEqualTo(1).WithMessage(FaExceptionMessage.Search.PageSizeMin)
            .LessThanOrEqualTo(100).WithMessage(FaExceptionMessage.Search.PageSizeMax);
    }
}
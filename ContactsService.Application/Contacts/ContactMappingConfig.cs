using ContactsService.Application.Common;
using ContactsService.Application.Contacts.ViewModels;
using ContactsService.Domain.PhoneBook.Entities;
using Mapster;

namespace ContactsService.Application.Contacts;

public sealed class ContactMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Contact, ContactResponse>()
            .Map(dest => dest.FirstName, src => src.Name.FirstName)
            .Map(dest => dest.LastName, src => src.Name.LastName)
            .Map(dest => dest.Phone, src => src.Phone.Value)
            .Map(dest => dest.Tag, src => src.Tag.Value);

        config.NewConfig<PagedResult<Contact>, PagedResult<ContactResponse>>()
            .MapWith(src => new PagedResult<ContactResponse>(
                src.Items.Adapt<List<ContactResponse>>(),
                src.PageNumber,
                src.PageSize,
                src.TotalCount));
    }
}
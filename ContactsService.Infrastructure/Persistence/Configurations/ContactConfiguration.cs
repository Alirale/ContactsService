using ContactsService.Domain.PhoneBook.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContactsService.Infrastructure.Persistence.Configurations;

public sealed class ContactConfiguration : IEntityTypeConfiguration<Contact>
{
    public void Configure(EntityTypeBuilder<Contact> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();
        builder.OwnsOne(c => c.Name, name =>
        {
            name.Property(n => n.FirstName);
            name.Property(n => n.LastName);
            name.Ignore(n => n.Display);
        });

        builder.OwnsOne(c => c.Phone, phone => phone.Property(p => p.Value));
        builder.OwnsOne(c => c.Tag, tag => tag.Property(t => t.Value));
        builder.HasIndex(c => new { c.UserId, c.CreatedAt });
    }
}
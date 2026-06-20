using ContactsService.Domain.Abstractions;
using ContactsService.Domain.PhoneBook.ValueObjects;

namespace ContactsService.Domain.PhoneBook.Entities;

public sealed class Contact : Entity<Guid>
{
    private Contact() { }

    private Contact(Guid id, long userId, FullName name, PhoneNumber phone, Tag tag, DateTime createdAt) : base(id)
    {
        UserId = userId;
        Name = name;
        Phone = phone;
        Tag = tag;
        CreatedAt = DateTime.SpecifyKind(createdAt, DateTimeKind.Local);
    }

    public long UserId { get; private set; }
    public FullName Name { get; private set; } = null!;
    public PhoneNumber Phone { get; private set; } = null!;
    public Tag Tag { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public static Result<Contact> Create(Guid id, long userId, string? firstName, string? lastName, string? phone, string? tag, DateTime createdAt)
    {
        if (userId <= 0)
            return Result.Failure<Contact>(Errors.InvalidUserId);

        var nameResult = FullName.Create(firstName, lastName);
        if (nameResult.IsFailure)
            return Result.Failure<Contact>(nameResult.Error);

        var phoneResult = PhoneNumber.Create(phone);
        if (phoneResult.IsFailure)
            return Result.Failure<Contact>(phoneResult.Error);

        var tagResult = Tag.Create(tag);
        if (tagResult.IsFailure)
            return Result.Failure<Contact>(tagResult.Error);

        return Result.Success(new Contact(id, userId, nameResult.Value, phoneResult.Value, tagResult.Value, createdAt));
    }

    public Result Update(string? firstName, string? lastName, string? phone, string? tag)
    {
        var name = FullName.Create(firstName, lastName);
        if (name.IsFailure)
            return Result.Failure(name.Error);

        var newPhone = PhoneNumber.Create(phone);
        if (newPhone.IsFailure)
            return Result.Failure(newPhone.Error);

        var newTag = Tag.Create(tag);
        if (newTag.IsFailure)
            return Result.Failure(newTag.Error);

        Name = name.Value;
        Phone = newPhone.Value;
        Tag = newTag.Value;
        SetUpdatedAt();
        return Result.Success();
    }

    private void SetUpdatedAt() => UpdatedAt = DateTime.Now;

    public static class Errors
    {
        public static readonly Error InvalidUserId = new(ErrorCodes.Contact.InvalidUserId);
    }
}
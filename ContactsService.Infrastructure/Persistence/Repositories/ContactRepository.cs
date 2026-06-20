using ContactsService.Application.Abstractions.Persistence;
using ContactsService.Application.Common;
using ContactsService.Application.Contacts;
using ContactsService.Domain.Abstractions;
using ContactsService.Domain.PhoneBook.Entities;
using ContactsService.Domain.PhoneBook.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace ContactsService.Infrastructure.Persistence.Repositories;

public sealed class ContactRepository(ContactsDbContext db) : IContactRepository
{
    private const int DefaultPageSize = 20;

    public async Task<Result> AddAsync(Contact contact, CancellationToken ct)
    {
        await db.Contacts.AddAsync(contact, ct);
        await db.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<Contact>> GetByIdAsync(Guid id, long userId, CancellationToken ct)
    {
        var contact = await db.Contacts.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId, ct);

        return contact is null
            ? Result.Failure<Contact>(ContactErrors.NotFound)
            : Result.Success(contact);
    }

    public async Task<Result> UpdateAsync(Contact contact, CancellationToken ct)
    { 
        await db.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> DeleteAsync(Guid id, long userId, CancellationToken ct)
    {
        var contact = await db.Contacts.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId, ct);
        if (contact is null)
            return Result.Failure(ContactErrors.NotFound);

        db.Contacts.Remove(contact);
        await db.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<PagedResult<Contact>> GetByTagAsync(long userId, Tag tag, int pageNumber, int pageSize, CancellationToken ct)
    {
        var loweredTag = tag.Value.ToLower();
        var query = db.Contacts
            .AsNoTracking()
            .Where(c => c.UserId == userId && c.Tag.Value.ToLower() == loweredTag);

        return await PageAsync(query, pageNumber, pageSize, ct);
    }

    public async Task<PagedResult<Contact>> SearchByNameAsync(long userId, string term, int pageNumber, int pageSize, CancellationToken ct)
    {
        var query = db.Contacts
            .AsNoTracking()
            .Where(c => c.UserId == userId && (c.Name.FirstName + " " + c.Name.LastName).Contains(term));

        return await PageAsync(query, pageNumber, pageSize, ct);
    }

    private static async Task<PagedResult<Contact>> PageAsync(IQueryable<Contact> query, int pageNumber, int pageSize, CancellationToken ct)
    {
        pageNumber = pageNumber < 1 ? 1 : pageNumber;
        pageSize = pageSize < 1 ? DefaultPageSize : pageSize;

        var total = await query.CountAsync(ct);

        var skip = (long)(pageNumber - 1) * pageSize;
        if (skip >= total)
            return new PagedResult<Contact>([], pageNumber, pageSize, total);

        var items = await query
            .OrderBy(c => c.CreatedAt)
            .ThenBy(c => c.Id)
            .Skip((int)skip)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<Contact>(items, pageNumber, pageSize, total);
    }
}

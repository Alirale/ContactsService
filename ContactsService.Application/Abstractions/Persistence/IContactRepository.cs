using ContactsService.Application.Common;
using ContactsService.Domain.Abstractions;
using ContactsService.Domain.PhoneBook.Entities;
using ContactsService.Domain.PhoneBook.ValueObjects;

namespace ContactsService.Application.Abstractions.Persistence;

public interface IContactRepository
{
    Task<Result> AddAsync(Contact contact, CancellationToken ct);
    Task<Result<Contact>> GetByIdAsync(Guid id, long userId, CancellationToken ct);
    Task<Result> UpdateAsync(Contact contact, CancellationToken ct);
    Task<Result> DeleteAsync(Guid id, long userId, CancellationToken ct);
    Task<PagedResult<Contact>> GetByTagAsync(long userId, Tag tag, int pageNumber, int pageSize, CancellationToken ct);
    Task<PagedResult<Contact>> SearchByNameAsync(long userId, string term, int pageNumber, int pageSize, CancellationToken ct);
}
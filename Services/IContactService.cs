using ContactsApi.Models;

namespace ContactsApi.Services;

public interface IContactService
{
    Task<IEnumerable<Contact>> GetAllAsync(string? query, int page, int limit);
    Task<Contact?> GetByIdAsync(Guid id);
    Task<Contact> CreateAsync(Contact contact);
    Task<bool> UpdateAsync(Guid id, Contact contact);
    Task<bool> PatchAsync(Guid id, Contact contact);
    Task<bool> DeleteAsync(Guid id);
    Task<bool> EmailExistsAsync(string email, Guid? excludeId = null);
    Task<bool> PhoneExistsAsync(string phone, Guid? excludeId = null);
}

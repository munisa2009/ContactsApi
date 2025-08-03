using ContactsApi.Models;
using ContactsApi.Dtos;
using ContactsApi.Exceptions;

using System.Data.Common;
using System.ComponentModel.DataAnnotations;
using System.Net.Sockets;
using ContactsApi.Services;
namespace ContactsApi.Services;

public class ContactService : IContactService
{
  private readonly List<Contact> _contacts = new();
  private readonly object _lock = new();

  public Task<IEnumerable<Contact>> GetAllAsync(string? query, int page, int limit)
  {
    var filtered = string.IsNullOrWhiteSpace(query)
    ? _contacts
    : _contacts.Where(c =>
    c.FirstName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
    c.LastName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
    c.Email.Contains(query, StringComparison.Ordinal)).ToList();

    var paginated = filtered
    .Skip((page - 1) * limit)
    .Take(limit);

    return Task.FromResult(paginated.AsEnumerable());
  }

  public Task<Contact?> GetByIdAsync(Guid Id)
  {
    var contact = _contacts.FirstOrDefault(c => c.Id == id);
    return Task.FromResult(contact);
  }

  public async Task<Contact> CreateAsync(CreateContactDto dto)
  {
        if (await EmailExistsAsync(dto.Email))
        throw new CustomConflictException("Email is already in use.");

        if(await PhoneNumberExistsAsync(dto.PhoneNumber))
     throw new CustomConflictException("Phone number is already in use.");

        var contact = new Contact
        {

            Id = Guid.NewGuid(),
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            Address = dto.Address
        };

      _contacts.Add(contact);
      return contact;
  }

  public async Task UpdateAsync(Guid id, UpdateContact dto)
  {
    var contact = await GetByIdAsync(id)
    ?? throw new CustomNotFoundException("Contact not found.");

    if(await EmailExistsAsync(dto.Email, id))
    throw new CustomConflictException("Email is already in use by another contact.");

    if(await PhoneNumberExistsAsync(dto.PhoneNumber, id))
     throw new CustomConflictException("Phone number is already in use by another contact. ");

     contact.FirstName = dto.FirstName;
     contact.LastName = dto.LastName;
     contact.Email = dto.Email;
     contact.PhoneNumber = dto.PhoneNumber;
     contact.Address = dto.Address;
  }

  public async Task PatchAsync(Guid id, PatchContactDto dto)
  {
    var contact = await GetByIdAsync(id)
      ?? throw new CustomNotFoundException("Contact not found.");

      if (dto.Email != null && await EmailExistsAsync(dto.Email, id))
      throw new CustomConflictException("Email is already in use");

      if (dto.PhoneNumber != null && await PhoneNumberExistsAsync(dto.PhoneNumber, id))
       throw new CustomConflictException("Phone number is already in use.");

       if (dto.FirstName != null) contact.FirstName = dto.FirstName;
       if (dto.LastName != null) contact.LastName = dto.LastName;
       if (dto.Email != null) contact.Email = dto.Email;
       if (dto.PhoneNumber != null) contact.PhoneNumber = dto.PhoneNumber;
       if (dto.Address != null) contact.Address = dto.Address;
  }

  public async Task DeleteAsync(Guid id)
  {
    var contact = await GetByIdAsync(id)
    ?? throw new CustomNotFoundException("Contact not found.");
    _contacts.Remove(contact);
  }

   public Task<bool> EmailExistsAsync(string email, Guid? excludeId = null)
   {
    var exists = _contacts.Any(c =>
        c.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
        (!excludeId.HasValue || c.Id != excludeId.Value));
    return Task.FromResult(exists);
   }

public Task<bool> PhoneNumberExistsAsync(string phone, Guid? excludeId = null)
        {
            var exists = _contacts.Any(c => 
                c.PhoneNumber.Equals(phone, StringComparison.OrdinalIgnoreCase) &&
                (!excludeId.HasValue || c.Id != excludeId.Value));
            return Task.FromResult(exists);
        }
    }


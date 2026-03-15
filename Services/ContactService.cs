using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LawFirmAPI.Data;
using LawFirmAPI.DTOs;
using LawFirmAPI.Models;
using LawFirmAPI.Services.Interfaces;
using Newtonsoft.Json;

namespace LawFirmAPI.Services
{
    public class ContactService : IContactService
    {
        private readonly ApplicationDbContext _context;

        public ContactService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ContactListDto>> GetAllContactsAsync(long firmId, string searchTerm = null, string contactType = null)
        {
            var query = _context.Contacts
                .Include(c => c.ContactType)
                .Include(c => c.ContactTags)
                    .ThenInclude(ct => ct.Tag)
                .Where(c => c.FirmId == firmId && c.DeletedAt == null);

            // Apply filters
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(c => 
                    c.FirstName.ToLower().Contains(searchTerm) ||
                    c.LastName.ToLower().Contains(searchTerm) ||
                    c.Email.ToLower().Contains(searchTerm) ||
                    c.Phone.Contains(searchTerm) ||
                    c.CompanyName.ToLower().Contains(searchTerm));
            }

            if (!string.IsNullOrWhiteSpace(contactType))
            {
                query = query.Where(c => c.ContactType.Name == contactType);
            }

            var contacts = await query
                .OrderBy(c => c.LastName)
                .ThenBy(c => c.FirstName)
                .Select(c => new ContactListDto
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    CompanyName = c.CompanyName,
                    Email = c.Email,
                    Phone = c.Phone,
                    ContactType = c.ContactType.Name,
                    ProfileImageUrl = c.ProfileImageUrl,
                    IsClient = c.IsClient,
                    IsImportant = c.IsImportant,
                    CreatedAt = c.CreatedAt
                })
                .ToListAsync();

            return contacts;
        }

        public async Task<ContactDetailDto> GetContactByIdAsync(long id, long firmId)
        {
            var contact = await _context.Contacts
                .Include(c => c.ContactType)
                .Include(c => c.Addresses)
                .Include(c => c.Phones)
                .Include(c => c.Emails)
                .Include(c => c.ContactTags)
                    .ThenInclude(ct => ct.Tag)
                .Include(c => c.CreatedByUser)
                .FirstOrDefaultAsync(c => c.Id == id && c.FirmId == firmId && c.DeletedAt == null);

            if (contact == null)
            {
                throw new Exception("Contact not found.");
            }

            return MapToContactDetailDto(contact);
        }

        public async Task<ContactDetailDto> CreateContactAsync(CreateContactDto createContactDto, long firmId, long userId)
        {
            // Create contact
            var contact = new Contact
            {
                FirmId = firmId,
                FirstName = createContactDto.FirstName,
                LastName = createContactDto.LastName,
                MiddleName = createContactDto.MiddleName,
                Prefix = createContactDto.Prefix,
                Suffix = createContactDto.Suffix,
                Nickname = createContactDto.Nickname,
                CompanyName = createContactDto.CompanyName,
                Title = createContactDto.Title,
                Email = createContactDto.Email,
                Phone = createContactDto.Phone,
                ContactTypeId = createContactDto.ContactTypeId,
                IsClient = createContactDto.IsClient,
                IsOpponent = createContactDto.IsOpponent,
                IsImportant = createContactDto.IsImportant,
                Notes = createContactDto.Notes,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Contacts.Add(contact);
            await _context.SaveChangesAsync();

            // Add addresses
            if (createContactDto.Addresses != null)
            {
                foreach (var addrDto in createContactDto.Addresses)
                {
                    var address = new ContactAddress
                    {
                        ContactId = contact.Id,
                        AddressType = addrDto.AddressType,
                        AddressLine1 = addrDto.AddressLine1,
                        AddressLine2 = addrDto.AddressLine2,
                        City = addrDto.City,
                        State = addrDto.State,
                        PostalCode = addrDto.PostalCode,
                        Country = addrDto.Country,
                        IsPrimary = addrDto.IsPrimary,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.ContactAddresses.Add(address);
                }
            }

            // Add phones
            if (createContactDto.Phones != null)
            {
                foreach (var phoneDto in createContactDto.Phones)
                {
                    var phone = new ContactPhone
                    {
                        ContactId = contact.Id,
                        PhoneType = phoneDto.PhoneType,
                        PhoneNumber = phoneDto.PhoneNumber,
                        CountryCode = phoneDto.CountryCode,
                        Extension = phoneDto.Extension,
                        IsPrimary = phoneDto.IsPrimary,
                        IsWhatsApp = phoneDto.IsWhatsApp,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.ContactPhones.Add(phone);
                }
            }

            // Add emails
            if (createContactDto.Emails != null)
            {
                foreach (var emailDto in createContactDto.Emails)
                {
                    var email = new ContactEmail
                    {
                        ContactId = contact.Id,
                        EmailType = emailDto.EmailType,
                        Email = emailDto.Email,
                        IsPrimary = emailDto.IsPrimary,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.ContactEmails.Add(email);
                }
            }

            // Add tags
            if (createContactDto.Tags != null)
            {
                foreach (var tagName in createContactDto.Tags)
                {
                    var tag = await _context.Tags
                        .FirstOrDefaultAsync(t => t.FirmId == firmId && t.Name == tagName);
                    
                    if (tag == null)
                    {
                        tag = new Tag
                        {
                            FirmId = firmId,
                            Name = tagName,
                            CreatedAt = DateTime.UtcNow
                        };
                        _context.Tags.Add(tag);
                        await _context.SaveChangesAsync();
                    }

                    _context.ContactTags.Add(new ContactTag
                    {
                        ContactId = contact.Id,
                        TagId = tag.Id,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }

            await _context.SaveChangesAsync();

            // Log activity
            await LogActivityAsync(userId, firmId, "CREATE", "Contact", contact.Id, $"Created contact: {contact.FirstName} {contact.LastName}");

            return await GetContactByIdAsync(contact.Id, firmId);
        }

        public async Task<ContactDetailDto> UpdateContactAsync(UpdateContactDto updateContactDto, long firmId, long userId)
        {
            var contact = await _context.Contacts
                .Include(c => c.Addresses)
                .Include(c => c.Phones)
                .Include(c => c.Emails)
                .Include(c => c.ContactTags)
                .FirstOrDefaultAsync(c => c.Id == updateContactDto.Id && c.FirmId == firmId && c.DeletedAt == null);

            if (contact == null)
            {
                throw new Exception("Contact not found.");
            }

            // Update basic info
            contact.FirstName = updateContactDto.FirstName;
            contact.LastName = updateContactDto.LastName;
            contact.MiddleName = updateContactDto.MiddleName;
            contact.Prefix = updateContactDto.Prefix;
            contact.Suffix = updateContactDto.Suffix;
            contact.Nickname = updateContactDto.Nickname;
            contact.CompanyName = updateContactDto.CompanyName;
            contact.Title = updateContactDto.Title;
            contact.Email = updateContactDto.Email;
            contact.Phone = updateContactDto.Phone;
            contact.ContactTypeId = updateContactDto.ContactTypeId;
            contact.IsClient = updateContactDto.IsClient;
            contact.IsOpponent = updateContactDto.IsOpponent;
            contact.IsImportant = updateContactDto.IsImportant;
            contact.Notes = updateContactDto.Notes;
            contact.UpdatedAt = DateTime.UtcNow;

            // Update addresses
            if (updateContactDto.Addresses != null)
            {
                // Remove old addresses
                _context.ContactAddresses.RemoveRange(contact.Addresses);

                // Add new addresses
                foreach (var addrDto in updateContactDto.Addresses)
                {
                    var address = new ContactAddress
                    {
                        ContactId = contact.Id,
                        AddressType = addrDto.AddressType,
                        AddressLine1 = addrDto.AddressLine1,
                        AddressLine2 = addrDto.AddressLine2,
                        City = addrDto.City,
                        State = addrDto.State,
                        PostalCode = addrDto.PostalCode,
                        Country = addrDto.Country,
                        IsPrimary = addrDto.IsPrimary,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.ContactAddresses.Add(address);
                }
            }

            // Update phones
            if (updateContactDto.Phones != null)
            {
                _context.ContactPhones.RemoveRange(contact.Phones);

                foreach (var phoneDto in updateContactDto.Phones)
                {
                    var phone = new ContactPhone
                    {
                        ContactId = contact.Id,
                        PhoneType = phoneDto.PhoneType,
                        PhoneNumber = phoneDto.PhoneNumber,
                        CountryCode = phoneDto.CountryCode,
                        Extension = phoneDto.Extension,
                        IsPrimary = phoneDto.IsPrimary,
                        IsWhatsApp = phoneDto.IsWhatsApp,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.ContactPhones.Add(phone);
                }
            }

            // Update emails
            if (updateContactDto.Emails != null)
            {
                _context.ContactEmails.RemoveRange(contact.Emails);

                foreach (var emailDto in updateContactDto.Emails)
                {
                    var email = new ContactEmail
                    {
                        ContactId = contact.Id,
                        EmailType = emailDto.EmailType,
                        Email = emailDto.Email,
                        IsPrimary = emailDto.IsPrimary,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.ContactEmails.Add(email);
                }
            }

            // Update tags
            if (updateContactDto.Tags != null)
            {
                // Remove old tags
                _context.ContactTags.RemoveRange(contact.ContactTags);

                // Add new tags
                foreach (var tagName in updateContactDto.Tags)
                {
                    var tag = await _context.Tags
                        .FirstOrDefaultAsync(t => t.FirmId == firmId && t.Name == tagName);
                    
                    if (tag == null)
                    {
                        tag = new Tag
                        {
                            FirmId = firmId,
                            Name = tagName,
                            CreatedAt = DateTime.UtcNow
                        };
                        _context.Tags.Add(tag);
                        await _context.SaveChangesAsync();
                    }

                    _context.ContactTags.Add(new ContactTag
                    {
                        ContactId = contact.Id,
                        TagId = tag.Id,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }

            await _context.SaveChangesAsync();

            // Log activity
            await LogActivityAsync(userId, firmId, "UPDATE", "Contact", contact.Id, $"Updated contact: {contact.FirstName} {contact.LastName}");

            return await GetContactByIdAsync(contact.Id, firmId);
        }

        public async Task<bool> DeleteContactAsync(long id, long firmId)
        {
            var contact = await _context.Contacts
                .FirstOrDefaultAsync(c => c.Id == id && c.FirmId == firmId && c.DeletedAt == null);

            if (contact == null)
            {
                throw new Exception("Contact not found.");
            }

            // Soft delete
            contact.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> AddTagToContactAsync(long contactId, long tagId, long firmId)
        {
            var contact = await _context.Contacts
                .FirstOrDefaultAsync(c => c.Id == contactId && c.FirmId == firmId && c.DeletedAt == null);

            if (contact == null)
            {
                throw new Exception("Contact not found.");
            }

            var tag = await _context.Tags
                .FirstOrDefaultAsync(t => t.Id == tagId && t.FirmId == firmId);

            if (tag == null)
            {
                throw new Exception("Tag not found.");
            }

            var existingTag = await _context.ContactTags
                .FirstOrDefaultAsync(ct => ct.ContactId == contactId && ct.TagId == tagId);

            if (existingTag != null)
            {
                return true; // Tag already exists
            }

            _context.ContactTags.Add(new ContactTag
            {
                ContactId = contactId,
                TagId = tagId,
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveTagFromContactAsync(long contactId, long tagId, long firmId)
        {
            var contactTag = await _context.ContactTags
                .FirstOrDefaultAsync(ct => ct.ContactId == contactId && ct.TagId == tagId);

            if (contactTag == null)
            {
                return false;
            }

            _context.ContactTags.Remove(contactTag);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<ContactListDto>> GetContactsByTagAsync(long tagId, long firmId)
        {
            var contacts = await _context.ContactTags
                .Where(ct => ct.TagId == tagId && ct.Contact.FirmId == firmId && ct.Contact.DeletedAt == null)
                .Select(ct => new ContactListDto
                {
                    Id = ct.Contact.Id,
                    FirstName = ct.Contact.FirstName,
                    LastName = ct.Contact.LastName,
                    CompanyName = ct.Contact.CompanyName,
                    Email = ct.Contact.Email,
                    Phone = ct.Contact.Phone,
                    ContactType = ct.Contact.ContactType.Name,
                    ProfileImageUrl = ct.Contact.ProfileImageUrl,
                    IsClient = ct.Contact.IsClient,
                    IsImportant = ct.Contact.IsImportant,
                    CreatedAt = ct.Contact.CreatedAt
                })
                .ToListAsync();

            return contacts;
        }

        public async Task<IEnumerable<ContactListDto>> GetClientsAsync(long firmId)
        {
            var contacts = await _context.Contacts
                .Where(c => c.FirmId == firmId && c.IsClient && c.DeletedAt == null)
                .OrderBy(c => c.LastName)
                .Select(c => new ContactListDto
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    CompanyName = c.CompanyName,
                    Email = c.Email,
                    Phone = c.Phone,
                    ContactType = c.ContactType.Name,
                    ProfileImageUrl = c.ProfileImageUrl,
                    IsClient = c.IsClient,
                    IsImportant = c.IsImportant,
                    CreatedAt = c.CreatedAt
                })
                .ToListAsync();

            return contacts;
        }

        public async Task<IEnumerable<ContactListDto>> GetImportantContactsAsync(long firmId)
        {
            var contacts = await _context.Contacts
                .Where(c => c.FirmId == firmId && c.IsImportant && c.DeletedAt == null)
                .OrderBy(c => c.LastName)
                .Select(c => new ContactListDto
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    CompanyName = c.CompanyName,
                    Email = c.Email,
                    Phone = c.Phone,
                    ContactType = c.ContactType.Name,
                    ProfileImageUrl = c.ProfileImageUrl,
                    IsClient = c.IsClient,
                    IsImportant = c.IsImportant,
                    CreatedAt = c.CreatedAt
                })
                .ToListAsync();

            return contacts;
        }

        private ContactDetailDto MapToContactDetailDto(Contact contact)
        {
            return new ContactDetailDto
            {
                Id = contact.Id,
                Prefix = contact.Prefix,
                FirstName = contact.FirstName,
                MiddleName = contact.MiddleName,
                LastName = contact.LastName,
                Suffix = contact.Suffix,
                Nickname = contact.Nickname,
                CompanyName = contact.CompanyName,
                Title = contact.Title,
                Department = contact.Department,
                Email = contact.Email,
                AlternativeEmail = null,  // Removed - not in Contact model
                Phone = contact.Phone,
                AlternativePhone = null,   // Removed - not in Contact model
                Fax = null,                 // Removed - not in Contact model
                Website = null,              // Removed - not in Contact model
                DateOfBirth = contact.DateOfBirth,
                Gender = contact.Gender,
                MaritalStatus = contact.MaritalStatus,
                Anniversary = contact.Anniversary,
                Nationality = contact.Nationality,
                ContactType = contact.ContactType?.Name,
                IsClient = contact.IsClient,
                IsOpponent = contact.IsOpponent,  // Added missing mapping
                IsImportant = contact.IsImportant,
                Notes = contact.Notes,
                ProfileImageUrl = contact.ProfileImageUrl,
                Addresses = contact.Addresses?.Select(a => new ContactAddressDto
                {
                    Id = a.Id,
                    AddressType = a.AddressType,
                    AddressLine1 = a.AddressLine1,
                    AddressLine2 = a.AddressLine2,
                    City = a.City,
                    State = a.State,
                    PostalCode = a.PostalCode,
                    Country = a.Country,
                    IsPrimary = a.IsPrimary
                }).ToList(),
                Phones = contact.Phones?.Select(p => new ContactPhoneDto
                {
                    Id = p.Id,
                    PhoneType = p.PhoneType,
                    PhoneNumber = p.PhoneNumber,
                    CountryCode = p.CountryCode,
                    Extension = p.Extension,
                    IsPrimary = p.IsPrimary,
                    IsWhatsApp = p.IsWhatsApp
                }).ToList(),
                Emails = contact.Emails?.Select(e => new ContactEmailDto
                {
                    Id = e.Id,
                    EmailType = e.EmailType,
                    Email = e.Email,
                    IsPrimary = e.IsPrimary
                }).ToList(),
                Tags = contact.ContactTags?.Select(ct => ct.Tag.Name).ToList(),
                CreatedBy = contact.CreatedBy,
                CreatedByName = contact.CreatedByUser != null ? $"{contact.CreatedByUser.FirstName} {contact.CreatedByUser.LastName}" : null,
                CreatedAt = contact.CreatedAt,
                UpdatedAt = contact.UpdatedAt
            };
        }

        private async System.Threading.Tasks.Task LogActivityAsync(long userId, long firmId, string activityType, string entityType, long entityId, string description)
        {
            var activity = new RecentActivity
            {
                FirmId = firmId,
                UserId = userId,
                ActivityType = activityType,
                EntityType = entityType,
                EntityId = entityId,
                Description = description,
                CreatedAt = DateTime.UtcNow
            };

            _context.RecentActivities.Add(activity);
            await _context.SaveChangesAsync();
        }
    }
}
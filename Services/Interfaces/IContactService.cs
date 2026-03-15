using System.Collections.Generic;
using System.Threading.Tasks;
using LawFirmAPI.DTOs;

namespace LawFirmAPI.Services.Interfaces
{
    public interface IContactService
    {
        Task<IEnumerable<ContactListDto>> GetAllContactsAsync(long firmId, string searchTerm = null, string contactType = null);
        Task<ContactDetailDto> GetContactByIdAsync(long id, long firmId);
        Task<ContactDetailDto> CreateContactAsync(CreateContactDto createContactDto, long firmId, long userId);
        Task<ContactDetailDto> UpdateContactAsync(UpdateContactDto updateContactDto, long firmId, long userId);
        Task<bool> DeleteContactAsync(long id, long firmId);
        Task<bool> AddTagToContactAsync(long contactId, long tagId, long firmId);
        Task<bool> RemoveTagFromContactAsync(long contactId, long tagId, long firmId);
        Task<IEnumerable<ContactListDto>> GetContactsByTagAsync(long tagId, long firmId);
        Task<IEnumerable<ContactListDto>> GetClientsAsync(long firmId);
        Task<IEnumerable<ContactListDto>> GetImportantContactsAsync(long firmId);
    }
}
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using LawFirmAPI.DTOs;
using LawFirmAPI.Services.Interfaces;

namespace LawFirmAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class ContactsController : ControllerBase
    {
        private readonly IContactService _contactService;

        public ContactsController(IContactService contactService)
        {
            _contactService = contactService;
        }

        private long GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return long.Parse(userIdClaim);
        }

        private long GetCurrentUserFirmId()
        {
            // In a real app, you'd get this from the user's claims or from a service
            // For now, we'll return 1 as default
            return 1;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllContacts([FromQuery] string search = null, [FromQuery] string type = null)
        {
            try
            {
                var firmId = GetCurrentUserFirmId();
                var contacts = await _contactService.GetAllContactsAsync(firmId, search, type);
                return Ok(contacts);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetContactById(long id)
        {
            try
            {
                var firmId = GetCurrentUserFirmId();
                var contact = await _contactService.GetContactByIdAsync(id, firmId);
                return Ok(contact);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateContact([FromBody] CreateContactDto createContactDto)
        {
            try
            {
                var firmId = GetCurrentUserFirmId();
                var userId = GetCurrentUserId();
                var contact = await _contactService.CreateContactAsync(createContactDto, firmId, userId);
                return CreatedAtAction(nameof(GetContactById), new { id = contact.Id }, contact);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateContact(long id, [FromBody] UpdateContactDto updateContactDto)
        {
            try
            {
                if (id != updateContactDto.Id)
                {
                    return BadRequest(new { message = "ID mismatch" });
                }

                var firmId = GetCurrentUserFirmId();
                var userId = GetCurrentUserId();
                var contact = await _contactService.UpdateContactAsync(updateContactDto, firmId, userId);
                return Ok(contact);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContact(long id)
        {
            try
            {
                var firmId = GetCurrentUserFirmId();
                await _contactService.DeleteContactAsync(id, firmId);
                return Ok(new { message = "Contact deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{id}/tags/{tagId}")]
        public async Task<IActionResult> AddTagToContact(long id, long tagId)
        {
            try
            {
                var firmId = GetCurrentUserFirmId();
                await _contactService.AddTagToContactAsync(id, tagId, firmId);
                return Ok(new { message = "Tag added successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}/tags/{tagId}")]
        public async Task<IActionResult> RemoveTagFromContact(long id, long tagId)
        {
            try
            {
                var firmId = GetCurrentUserFirmId();
                await _contactService.RemoveTagFromContactAsync(id, tagId, firmId);
                return Ok(new { message = "Tag removed successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("by-tag/{tagId}")]
        public async Task<IActionResult> GetContactsByTag(long tagId)
        {
            try
            {
                var firmId = GetCurrentUserFirmId();
                var contacts = await _contactService.GetContactsByTagAsync(tagId, firmId);
                return Ok(contacts);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("clients")]
        public async Task<IActionResult> GetClients()
        {
            try
            {
                var firmId = GetCurrentUserFirmId();
                var contacts = await _contactService.GetClientsAsync(firmId);
                return Ok(contacts);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("important")]
        public async Task<IActionResult> GetImportantContacts()
        {
            try
            {
                var firmId = GetCurrentUserFirmId();
                var contacts = await _contactService.GetImportantContactsAsync(firmId);
                return Ok(contacts);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
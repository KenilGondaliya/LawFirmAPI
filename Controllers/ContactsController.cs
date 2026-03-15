using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LawFirmAPI.DTOs;
using LawFirmAPI.Services.Interfaces;
using LawFirmAPI.Data;

namespace LawFirmAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class ContactsController : ControllerBase
    {
        private readonly IContactService _contactService;
        private readonly ApplicationDbContext _context;

        public ContactsController(IContactService contactService, ApplicationDbContext context)
        {
            _contactService = contactService;
            _context = context;
        }

        private long GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim))
            {
                throw new Exception("User not authenticated");
            }
            return long.Parse(userIdClaim);
        }

        private async Task<long> GetCurrentUserFirmId()
        {
            var userId = GetCurrentUserId();
            
            var userFirm = await _context.UserFirms
                .FirstOrDefaultAsync(uf => uf.UserId == userId && uf.IsPrimary);

            if (userFirm == null)
            {
                // Try to get from claims as fallback
                var firmIdClaim = User.FindFirst("FirmId")?.Value;
                if (!string.IsNullOrEmpty(firmIdClaim))
                {
                    return long.Parse(firmIdClaim);
                }
                
                throw new Exception("User does not have a primary firm. Please complete firm registration first.");
            }

            return userFirm.FirmId;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllContacts([FromQuery] string search = null, [FromQuery] string type = null)
        {
            try
            {
                var firmId = await GetCurrentUserFirmId();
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
                var firmId = await GetCurrentUserFirmId();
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
                var firmId = await GetCurrentUserFirmId();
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

                var firmId = await GetCurrentUserFirmId();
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
                var firmId = await GetCurrentUserFirmId();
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
                var firmId = await GetCurrentUserFirmId();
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
                var firmId = await GetCurrentUserFirmId();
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
                var firmId = await GetCurrentUserFirmId();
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
                var firmId = await GetCurrentUserFirmId();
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
                var firmId = await GetCurrentUserFirmId();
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
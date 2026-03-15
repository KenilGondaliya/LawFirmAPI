using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LawFirmAPI.Data;
using LawFirmAPI.Models;

namespace LawFirmAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class ContactTypesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ContactTypesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/v1/ContactTypes
        [HttpGet]
        public async Task<IActionResult> GetAllContactTypes()
        {
            var contactTypes = await _context.ContactTypes
                .Where(ct => !ct.IsDeleted)
                .OrderBy(ct => ct.Name)
                .Select(ct => new 
                {
                    ct.Id,
                    ct.Name,
                    ct.Description,
                    ct.Color,
                    ct.IsSystem,
                    ct.CreatedAt
                })
                .ToListAsync();
            
            return Ok(contactTypes);
        }

        // GET: api/v1/ContactTypes/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetContactTypeById(long id)
        {
            var contactType = await _context.ContactTypes
                .Where(ct => !ct.IsDeleted)
                .FirstOrDefaultAsync(ct => ct.Id == id);

            if (contactType == null)
                return NotFound(new { message = "Contact type not found" });

            return Ok(new 
            {
                contactType.Id,
                contactType.Name,
                contactType.Description,
                contactType.Color,
                contactType.IsSystem,
                contactType.CreatedAt
            });
        }

        // POST: api/v1/ContactTypes
        [HttpPost]
        public async Task<IActionResult> CreateContactType([FromBody] CreateContactTypeDto contactTypeDto)
        {
            try
            {
                // Validate input
                if (contactTypeDto == null)
                    return BadRequest(new { message = "Contact type data is required" });

                if (string.IsNullOrWhiteSpace(contactTypeDto.Name))
                    return BadRequest(new { message = "Name is required" });

                // Check if contact type with same name already exists
                var existing = await _context.ContactTypes
                    .AnyAsync(ct => ct.Name.ToLower() == contactTypeDto.Name.ToLower() && !ct.IsDeleted);

                if (existing)
                    return BadRequest(new { message = "Contact type with this name already exists" });

                var contactType = new ContactType
                {
                    Name = contactTypeDto.Name.Trim(),
                    Description = contactTypeDto.Description?.Trim(),
                    Color = string.IsNullOrWhiteSpace(contactTypeDto.Color) ? "#808080" : contactTypeDto.Color.Trim(),
                    IsSystem = false,
                    CreatedAt = DateTime.UtcNow
                };

                _context.ContactTypes.Add(contactType);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetContactTypeById), new { id = contactType.Id }, new 
                {
                    contactType.Id,
                    contactType.Name,
                    contactType.Description,
                    contactType.Color,
                    contactType.IsSystem,
                    contactType.CreatedAt
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, details = ex.InnerException?.Message });
            }
        }

        // PUT: api/v1/ContactTypes/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateContactType(long id, [FromBody] UpdateContactTypeDto contactTypeDto)
        {
            try
            {
                if (contactTypeDto == null)
                    return BadRequest(new { message = "Contact type data is required" });

                if (id != contactTypeDto.Id)
                    return BadRequest(new { message = "ID mismatch" });

                var existing = await _context.ContactTypes
                    .FirstOrDefaultAsync(ct => ct.Id == id && !ct.IsDeleted);

                if (existing == null)
                    return NotFound(new { message = "Contact type not found" });

                // Check if another contact type with same name exists
                if (!string.IsNullOrWhiteSpace(contactTypeDto.Name))
                {
                    var nameExists = await _context.ContactTypes
                        .AnyAsync(ct => ct.Id != id && ct.Name.ToLower() == contactTypeDto.Name.ToLower() && !ct.IsDeleted);

                    if (nameExists)
                        return BadRequest(new { message = "Another contact type with this name already exists" });

                    existing.Name = contactTypeDto.Name.Trim();
                }

                if (!string.IsNullOrWhiteSpace(contactTypeDto.Description))
                    existing.Description = contactTypeDto.Description.Trim();

                if (!string.IsNullOrWhiteSpace(contactTypeDto.Color))
                    existing.Color = contactTypeDto.Color.Trim();

                existing.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Ok(new 
                {
                    existing.Id,
                    existing.Name,
                    existing.Description,
                    existing.Color,
                    existing.IsSystem,
                    existing.CreatedAt,
                    existing.UpdatedAt
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE: api/v1/ContactTypes/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContactType(long id)
        {
            try
            {
                var contactType = await _context.ContactTypes
                    .FirstOrDefaultAsync(ct => ct.Id == id && !ct.IsDeleted);

                if (contactType == null)
                    return NotFound(new { message = "Contact type not found" });

                // Check if any contacts use this type
                var contactsUsingType = await _context.Contacts
                    .AnyAsync(c => c.ContactTypeId == id && !c.IsDeleted);

                if (contactsUsingType)
                    return BadRequest(new { message = "Cannot delete contact type that is in use" });

                // Check if it's a system type
                if (contactType.IsSystem)
                    return BadRequest(new { message = "Cannot delete system contact type" });

                // Soft delete
                contactType.IsDeleted = true;
                contactType.DeletedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                return Ok(new { message = "Contact type deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

    // DTOs for ContactType
    public class CreateContactTypeDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Color { get; set; }
    }

    public class UpdateContactTypeDto : CreateContactTypeDto
    {
        public long Id { get; set; }
    }
}
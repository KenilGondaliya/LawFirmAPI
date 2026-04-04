using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LawFirmAPI.DTOs
{
    public class ContactListDto
    {
        public long Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}".Trim();
        public string? CompanyName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? ContactType { get; set; }
        public string? ProfileImageUrl { get; set; }
        public bool IsClient { get; set; }
        public bool IsImportant { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ContactDetailDto : ContactListDto
    {
        public string? Prefix { get; set; }
        public string? MiddleName { get; set; }
        public string? Suffix { get; set; }
        public string? Nickname { get; set; }
        public string? Title { get; set; }
        public string? Department { get; set; }
        public string? AlternativeEmail { get; set; }
        public string? AlternativePhone { get; set; }
        public string? Fax { get; set; }
        public bool IsOpponent { get; set; }
        public string? Website { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? MaritalStatus { get; set; }
        public DateTime? Anniversary { get; set; }
        public string? Nationality { get; set; }
        public string? Notes { get; set; }
        public List<ContactAddressDto> Addresses { get; set; } = new();
        public List<ContactPhoneDto> Phones { get; set; } = new();
        public List<ContactEmailDto> Emails { get; set; } = new();
        public List<string> Tags { get; set; } = new();
        public long? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class CreateContactDto
    {
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        [StringLength(100)]
        public string? MiddleName { get; set; }

        [StringLength(20)]
        public string? Prefix { get; set; }

        [StringLength(20)]
        public string? Suffix { get; set; }

        [StringLength(100)]
        public string? Nickname { get; set; }

        [StringLength(255)]
        public string? CompanyName { get; set; }

        [StringLength(100)]
        public string? Title { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [Phone]
        public string? Phone { get; set; }

        public string? Gender { get; set; }
        public string? MaritalStatus { get; set; }
        public string? Nationality { get; set; }
        public long? ContactTypeId { get; set; }
        public bool IsClient { get; set; } = false;
        public bool IsOpponent { get; set; } = false;
        public bool IsImportant { get; set; } = false;
        public string? Notes { get; set; }
        public List<CreateContactAddressDto>? Addresses { get; set; }
        public List<CreateContactPhoneDto>? Phones { get; set; }
        public List<CreateContactEmailDto>? Emails { get; set; }
        public List<string>? Tags { get; set; }
    }

    public class UpdateContactDto : CreateContactDto
    {
        public long Id { get; set; }
    }

    public class ContactAddressDto
    {
        public long Id { get; set; }
        public string AddressType { get; set; } = string.Empty;
        public string AddressLine1 { get; set; } = string.Empty;
        public string? AddressLine2 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PostalCode { get; set; }
        public string? Country { get; set; }
        public bool IsPrimary { get; set; }
    }

    public class CreateContactAddressDto
    {
        [Required]
        public string AddressType { get; set; } = "HOME";

        [Required]
        public string AddressLine1 { get; set; } = string.Empty;

        public string? AddressLine2 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PostalCode { get; set; }
        public string? Country { get; set; }
        public bool IsPrimary { get; set; } = false;
    }

    public class ContactPhoneDto
    {
        public long Id { get; set; }
        public string PhoneType { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? CountryCode { get; set; }
        public string? Extension { get; set; }
        public bool IsPrimary { get; set; }
        public bool IsWhatsApp { get; set; }
    }

    public class CreateContactPhoneDto
    {
        [Required]
        public string PhoneType { get; set; } = "MOBILE";

        [Required]
        [Phone]
        public string PhoneNumber { get; set; } = string.Empty;

        public string? CountryCode { get; set; }
        public string? Extension { get; set; }
        public bool IsPrimary { get; set; } = false;
        public bool IsWhatsApp { get; set; } = false;
    }

    public class ContactEmailDto
    {
        public long Id { get; set; }
        public string EmailType { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsPrimary { get; set; }
    }

    public class CreateContactEmailDto
    {
        [Required]
        public string EmailType { get; set; } = "PERSONAL";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public bool IsPrimary { get; set; } = false;
    }
}
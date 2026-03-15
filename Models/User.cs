using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class User : BaseEntity
    {
        [Required]
        [StringLength(100)]
        public string Username { get; set; }
        
        [Required]
        [EmailAddress]
        [StringLength(255)]
        public string Email { get; set; }
        
        [Required]
        public string PasswordHash { get; set; }
        
        [StringLength(100)]
        public string FirstName { get; set; }
        
        [StringLength(100)]
        public string LastName { get; set; }
        
        [StringLength(20)]
        public string PhoneNumber { get; set; }
        
        public string? ProfileImageUrl { get; set; }
        
        // New fields from UI
        [StringLength(100)]
        public string? Country { get; set; }
        
        public DateTime? DateOfBirth { get; set; }
        
        [StringLength(100)]
        public string? Profession { get; set; }
        
        // Registration step tracking
        public int RegistrationStep { get; set; } = 1; // 1: Email/Password, 2: Profile, 3: Firm Details, 4: Complete
        
        public bool IsEmailVerified { get; set; } = false;
        
        public bool IsActive { get; set; } = true;
        
        public bool IsLocked { get; set; } = false;
        
        public DateTime? LockoutEndDate { get; set; }
        
        public int AccessFailedCount { get; set; } = 0;
        
        public DateTime? LastLoginAt { get; set; }
        
        [StringLength(45)]
        public string? LastLoginIp { get; set; }
        
        public long? CreatedBy { get; set; }
        
        // Navigation properties
        [ForeignKey("CreatedBy")]
        public virtual User? CreatedByUser { get; set; }
        
        public virtual ICollection<UserRole>? UserRoles { get; set; }
        public virtual ICollection<RefreshToken>? RefreshTokens { get; set; }
        public virtual ICollection<Notification>? Notifications { get; set; }
        
        // Add this navigation property for UserFirms
        public virtual ICollection<UserFirm>? UserFirms { get; set; }
    }
}
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class RefreshToken : BaseEntity
    {
        [Required]
        public long UserId { get; set; }
        
        [Required]
        [StringLength(500)]
        public string Token { get; set; }
        
        [Required]
        public DateTime ExpiresAt { get; set; }
        
        public bool Revoked { get; set; } = false;
        
        [StringLength(500)]
        public string? ReplacedByToken { get; set; }
        
        [StringLength(45)]
        public string CreatedByIp { get; set; }
        
        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}
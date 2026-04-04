using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class MatterParty : BaseEntity
    {
        [Required]
        public long MatterId { get; set; }
        
        [Required]
        public long ContactId { get; set; }
        
        [Required]
        [StringLength(20)]
        public string PartyType { get; set; } = string.Empty; // CLIENT, OPPONENT, WITNESS, etc.
        
        public string RoleDescription { get; set; }
        
        public bool IsPrimary { get; set; } = false; 

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        [ForeignKey("MatterId")]
        public virtual Matter Matter { get; set; } = null!;
        
        [ForeignKey("ContactId")]
        public virtual Contact Contact { get; set; } = null!;
    }
}
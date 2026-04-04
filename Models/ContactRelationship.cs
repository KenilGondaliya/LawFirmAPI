using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    [Table("ContactRelationships")]
    public class ContactRelationship
    {
        [Key]
        public long Id { get; set; }
        
        public long ContactId { get; set; }
        
        public long RelatedContactId { get; set; }
        
        [Required]
        [StringLength(20)]
        public string RelationshipType { get; set; } = string.Empty;
        
        public string? Notes { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        // Navigation properties
        [ForeignKey("ContactId")]
        public virtual Contact Contact { get; set; } = null!;
        
        [ForeignKey("RelatedContactId")]
        public virtual Contact RelatedContact { get; set; } = null!;
    }
}
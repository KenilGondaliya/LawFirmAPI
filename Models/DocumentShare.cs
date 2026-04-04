using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    [Table("DocumentShares")]
    public class DocumentShare
    {
        [Key]
        public long Id { get; set; }
        
        public long DocumentId { get; set; }
        
        public long? SharedWithUserId { get; set; }
        
        [StringLength(255)]
        public string? SharedWithEmail { get; set; }
        
        [StringLength(20)]
        public string Permission { get; set; } = "VIEW";
        
        [StringLength(255)]
        public string? ShareToken { get; set; }
        
        public DateTime? ExpiresAt { get; set; }
        
        public long SharedBy { get; set; }
        
        public DateTime SharedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        [ForeignKey("DocumentId")]
        public virtual Document Document { get; set; } = null!;
        
        [ForeignKey("SharedWithUserId")]
        public virtual User? SharedWithUser { get; set; }
        
        [ForeignKey("SharedBy")]
        public virtual User SharedByUser { get; set; } = null!;
    }
}
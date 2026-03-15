using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class CommunicationAttachment : BaseEntity
    {
        [Required]
        public long CommunicationId { get; set; }
        
        [Required]
        [StringLength(500)]
        public string FileName { get; set; }
        
        [Required]
        public string FilePath { get; set; }
        
        public long? FileSize { get; set; }
        
        [StringLength(100)]
        public string MimeType { get; set; }
        
        // Navigation properties
        [ForeignKey("CommunicationId")]
        public virtual Communication Communication { get; set; }
    }
}
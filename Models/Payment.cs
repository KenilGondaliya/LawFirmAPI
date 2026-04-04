using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    [Table("Payments")]
    public class Payment : BaseEntity
    {
        public long FirmId { get; set; }
        
        public long? BillId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string PaymentNumber { get; set; } = string.Empty;
        
        public DateTime PaymentDate { get; set; }
        
        [Column(TypeName = "decimal(15,2)")]
        public decimal Amount { get; set; }
        
        [Required]
        [StringLength(20)]
        public string PaymentMethod { get; set; } = string.Empty;
        
        [StringLength(255)]
        public string? ReferenceNumber { get; set; }
        
        public string? Notes { get; set; }
        
        public long? ReceivedBy { get; set; }
        
        // Navigation properties
        [ForeignKey("FirmId")]
        public virtual Firm Firm { get; set; } = null!;
        
        [ForeignKey("BillId")]
        public virtual Bill? Bill { get; set; }
        
        [ForeignKey("ReceivedBy")]
        public virtual User? ReceivedByUser { get; set; }
    }
}
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class Payment : BaseEntity
    {
        [Required]
        public long FirmId { get; set; }
        
        public long? BillId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string PaymentNumber { get; set; }
        
        [Required]
        public DateTime PaymentDate { get; set; }
        
        [Required]
        [Column(TypeName = "decimal(15,2)")]
        public decimal Amount { get; set; }
        
        [Required]
        [StringLength(20)]
        public string PaymentMethod { get; set; } // CASH, CHECK, CREDIT_CARD, etc.
        
        [StringLength(255)]
        public string ReferenceNumber { get; set; }
        
        public string Notes { get; set; }
        
        public long? ReceivedBy { get; set; }
        
        // Navigation properties
        [ForeignKey("FirmId")]
        public virtual Firm Firm { get; set; }
        
        [ForeignKey("BillId")]
        public virtual Bill Bill { get; set; }
        
        [ForeignKey("ReceivedBy")]
        public virtual User ReceivedByUser { get; set; }
    }
}
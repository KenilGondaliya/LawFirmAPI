using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class BillItem : BaseEntity
    {
        [Required]
        public long BillId { get; set; }
        
        [Required]
        [StringLength(500)]
        public string Description { get; set; }
        
        [Column(TypeName = "decimal(10,2)")]
        public decimal Quantity { get; set; } = 1;
        
        [Required]
        [Column(TypeName = "decimal(15,2)")]
        public decimal UnitPrice { get; set; }
        
        [Column(TypeName = "decimal(5,2)")]
        public decimal TaxRate { get; set; } = 0;
        
        [Column(TypeName = "decimal(5,2)")]
        public decimal DiscountPercentage { get; set; } = 0;
        
        public int ItemOrder { get; set; }
        
        // Computed properties
        [NotMapped]
        public decimal Amount => Quantity * UnitPrice;
        
        [NotMapped]
        public decimal TotalAmount => Amount * (1 - DiscountPercentage / 100) * (1 + TaxRate / 100);
        
        // Navigation properties
        [ForeignKey("BillId")]
        public virtual Bill Bill { get; set; }
    }
}
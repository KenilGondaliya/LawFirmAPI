using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class Matter : BaseEntity
    {
        [Required]
        public long FirmId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string MatterNumber { get; set; }
        
        [Required]
        public long MatterTypeId { get; set; }
        
        public long? MatterStageId { get; set; }
        
        public long? PracticeAreaId { get; set; }
        
        [Required]
        [StringLength(500)]
        public string Title { get; set; }
        
        public string Description { get; set; }
        
        [StringLength(20)]
        public string Status { get; set; } = "OPEN";
        
        [StringLength(20)]
        public string Priority { get; set; } = "MEDIUM";
        
        [Required]
        public DateTime OpenDate { get; set; }
        
        public DateTime? PendingDate { get; set; }
        
        public DateTime? ClosedDate { get; set; }
        
        public DateTime? StatuteOfLimitationsDate { get; set; }
        
        [Column(TypeName = "decimal(15,2)")]
        public decimal? EstimatedValue { get; set; }
        
        [StringLength(20)]
        public string BillingMethod { get; set; } = "HOURLY";
        
        [Column(TypeName = "decimal(10,2)")]
        public decimal? HourlyRate { get; set; }
        
        public long? OriginatingAdvocateId { get; set; }
        
        public long? ResponsibleAdvocateId { get; set; }
        
        public bool IsConfidential { get; set; } = false;
        
        [Required]
        public long CreatedBy { get; set; }
        
        // Navigation properties
        [ForeignKey("FirmId")]
        public virtual Firm Firm { get; set; }
        
        [ForeignKey("MatterTypeId")]
        public virtual MatterType MatterType { get; set; }
        
        [ForeignKey("MatterStageId")]
        public virtual MatterStage MatterStage { get; set; }
        
        [ForeignKey("PracticeAreaId")]
        public virtual PracticeArea PracticeArea { get; set; }
        
        [ForeignKey("OriginatingAdvocateId")]
        public virtual User OriginatingAdvocate { get; set; }
        
        [ForeignKey("ResponsibleAdvocateId")]
        public virtual User ResponsibleAdvocate { get; set; }
        
        [ForeignKey("CreatedBy")]
        public virtual User CreatedByUser { get; set; }
        
        public virtual ICollection<MatterParty> MatterParties { get; set; }
        public virtual ICollection<Task> Tasks { get; set; }
        public virtual ICollection<Document> Documents { get; set; }
    }
}
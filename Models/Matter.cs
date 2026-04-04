using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class Matter : BaseEntity
    {
        public long FirmId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string MatterNumber { get; set; } = string.Empty;
        
        public long MatterTypeId { get; set; }
        
        public long? MatterStageId { get; set; }
        
        public long? PracticeAreaId { get; set; }
        
        public long? CourtId { get; set; }
        
        public long? JudicialDistrictId { get; set; }
        
        [Required]
        [StringLength(500)]
        public string Title { get; set; } = string.Empty;
        
        public string? Description { get; set; }
        
        [StringLength(20)]
        public string Status { get; set; } = "OPEN";
        
        [StringLength(20)]
        public string Priority { get; set; } = "MEDIUM";
        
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
        
        [Column(TypeName = "decimal(15,2)")]
        public decimal? FixedFee { get; set; }
        
        [Column(TypeName = "decimal(5,2)")]
        public decimal? ContingencyPercentage { get; set; }
        
        public long? OriginatingAdvocateId { get; set; }
        
        public long? ResponsibleAdvocateId { get; set; }
        
        [StringLength(255)]
        public string? ClientReference { get; set; }
        
        public bool IsConfidential { get; set; } = false;
        
        public string? Metadata { get; set; }
        
        public long CreatedBy { get; set; }
        
        public long? UpdatedBy { get; set; }
        
        // Navigation properties
        [ForeignKey("FirmId")]
        public virtual Firm Firm { get; set; } = null!;
        
        [ForeignKey("MatterTypeId")]
        public virtual MatterType MatterType { get; set; } = null!;
        
        [ForeignKey("MatterStageId")]
        public virtual MatterStage? MatterStage { get; set; }
        
        [ForeignKey("PracticeAreaId")]
        public virtual PracticeArea? PracticeArea { get; set; }
        
        [ForeignKey("OriginatingAdvocateId")]
        public virtual User? OriginatingAdvocate { get; set; }
        
        [ForeignKey("ResponsibleAdvocateId")]
        public virtual User? ResponsibleAdvocate { get; set; }
        
        [ForeignKey("CreatedBy")]
        public virtual User CreatedByUser { get; set; } = null!;
        
        [ForeignKey("UpdatedBy")]
        public virtual User? UpdatedByUser { get; set; }
        
        public virtual ICollection<MatterParty> MatterParties { get; set; } = new List<MatterParty>();
        
        public virtual ICollection<Models.Task> Tasks { get; set; } = new List<Models.Task>();
        
        public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
        
        public virtual ICollection<MatterNote> MatterNotes { get; set; } = new List<MatterNote>();
        
        public virtual ICollection<MatterTimeline> MatterTimelines { get; set; } = new List<MatterTimeline>();
        
        public virtual ICollection<Bill> Bills { get; set; } = new List<Bill>();
        
        public virtual ICollection<CalendarEvent> CalendarEvents { get; set; } = new List<CalendarEvent>();
        
        public virtual ICollection<CommunicationThread> CommunicationThreads { get; set; } = new List<CommunicationThread>();
    }
}
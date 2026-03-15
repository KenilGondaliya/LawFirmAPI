using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LawFirmAPI.DTOs
{
    // Matter List DTO
    public class MatterListDto
    {
        public long Id { get; set; }
        public string MatterNumber { get; set; }
        public string Title { get; set; }
        public string Status { get; set; }
        public string Priority { get; set; }
        public DateTime OpenDate { get; set; }
        public DateTime? ClosedDate { get; set; }
        public string ClientName { get; set; }
        public string PracticeArea { get; set; }
        public string ResponsibleAdvocate { get; set; }
        public decimal? EstimatedValue { get; set; }
        public bool IsConfidential { get; set; }
    }

    // Matter Detail DTO
    public class MatterDetailDto : MatterListDto
    {
        public string Description { get; set; }
        public long MatterTypeId { get; set; }
        public string MatterTypeName { get; set; }
        public long? MatterStageId { get; set; }
        public string MatterStageName { get; set; }
        public long? PracticeAreaId { get; set; }
        public DateTime? PendingDate { get; set; }
        public DateTime? StatuteOfLimitationsDate { get; set; }
        public string BillingMethod { get; set; }
        public decimal? HourlyRate { get; set; }
        public decimal? FixedFee { get; set; }
        public long? OriginatingAdvocateId { get; set; }
        public string OriginatingAdvocateName { get; set; }
        public long? ResponsibleAdvocateId { get; set; }
        public string ClientReference { get; set; }
        public List<MatterPartyDto> Parties { get; set; }
        public List<MatterTaskDto> Tasks { get; set; }
        public long CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    // Create Matter DTO
    public class CreateMatterDto
    {
        [Required]
        [StringLength(500)]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        public long MatterTypeId { get; set; }

        public long? PracticeAreaId { get; set; }

        [Required]
        public DateTime OpenDate { get; set; } = DateTime.Today;

        [Required]
        public string Status { get; set; } = "OPEN";

        public string Priority { get; set; } = "MEDIUM";

        public long? OriginatingAdvocateId { get; set; }
        public long? ResponsibleAdvocateId { get; set; }

        public decimal? EstimatedValue { get; set; }

        public string BillingMethod { get; set; } = "HOURLY";
        public decimal? HourlyRate { get; set; }

        public DateTime? StatuteOfLimitationsDate { get; set; }

        public bool IsConfidential { get; set; } = false;

        public List<MatterPartyInputDto> Parties { get; set; }
    }

    // Update Matter DTO
    public class UpdateMatterDto : CreateMatterDto
    {
        public long Id { get; set; }
    }

    // Matter Party DTO
    public class MatterPartyDto
    {
        public long Id { get; set; }
        public long ContactId { get; set; }
        public string ContactName { get; set; }
        public string PartyType { get; set; }
        public string RoleDescription { get; set; }
        public bool IsPrimary { get; set; }
    }

    public class MatterPartyInputDto
    {
        [Required]
        public long ContactId { get; set; }

        [Required]
        public string PartyType { get; set; }

        public string RoleDescription { get; set; }
        public bool IsPrimary { get; set; } = false;
    }

    // Matter Task DTO (for summary)
    public class MatterTaskDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Status { get; set; }
        public string Priority { get; set; }
        public DateTime? DueDate { get; set; }
        public List<string> Assignees { get; set; }
    }
}
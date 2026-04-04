using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LawFirmAPI.DTOs
{
    public class MatterListDto
    {
        public long Id { get; set; }
        public string MatterNumber { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public DateTime OpenDate { get; set; }
        public string? ClientName { get; set; }
        public string? MatterType { get; set; }
        public string? ResponsibleAdvocate { get; set; }
        public decimal? EstimatedValue { get; set; }
    }

    public class MatterDetailDto : MatterListDto
    {
        public string? Description { get; set; }
        public DateTime? PendingDate { get; set; }
        public DateTime? ClosedDate { get; set; }
        public DateTime? StatuteOfLimitationsDate { get; set; }
        public string? BillingMethod { get; set; }
        public decimal? HourlyRate { get; set; }
        public decimal? FixedFee { get; set; }
        public decimal? ContingencyPercentage { get; set; }
        public long? OriginatingAdvocateId { get; set; }
        public string? OriginatingAdvocateName { get; set; }
        public long? ResponsibleAdvocateId { get; set; }
        public string? ResponsibleAdvocateName { get; set; }
        public string? PracticeArea { get; set; }
        public string? MatterStage { get; set; }
        public List<MatterPartyDto> Parties { get; set; } = new();
        public List<MatterNoteDto> Notes { get; set; } = new();
        public DateTime CreatedAt { get; set; }
        public string? CreatedByName { get; set; }
    }

    public class CreateMatterDto
    {
        [Required]
        [StringLength(500)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public long MatterTypeId { get; set; }

        public long? PracticeAreaId { get; set; }

        [Required]
        public DateTime OpenDate { get; set; }

        public string? Priority { get; set; } = "MEDIUM";

        public long? OriginatingAdvocateId { get; set; }
        public long? ResponsibleAdvocateId { get; set; }

        public string? BillingMethod { get; set; } = "HOURLY";
        public decimal? HourlyRate { get; set; }
        public decimal? FixedFee { get; set; }

        public List<long>? ClientContactIds { get; set; }
    }

    public class UpdateMatterDto : CreateMatterDto
    {
        public long Id { get; set; }
        public string? Status { get; set; }
    }

    public class MatterPartyDto
    {
        public long Id { get; set; }
        public long ContactId { get; set; }
        public string ContactName { get; set; } = string.Empty;
        public string PartyType { get; set; } = string.Empty;
        public string? RoleDescription { get; set; }
        public bool IsPrimary { get; set; }
    }

    public class MatterNoteDto
    {
        public long Id { get; set; }
        public string Note { get; set; } = string.Empty;
        public long UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public bool IsPrivate { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class MatterStatsDto
    {
        public int TotalMatters { get; set; }
        public int OpenMatters { get; set; }
        public int PendingMatters { get; set; }
        public int ClosedMatters { get; set; }
        public int LitigationMatters { get; set; }
        public int NonLitigationMatters { get; set; }
        public decimal? TotalEstimatedValue { get; set; }
    }
}
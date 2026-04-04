using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace LawFirmAPI.DTOs
{
    public class DocumentListDto
    {
        public long Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string? DocumentType { get; set; }
        public long FileSize { get; set; }
        public string? Extension { get; set; }
        public int Version { get; set; }
        public DateTime UploadedAt { get; set; }
        public string? UploadedByName { get; set; }
        public string? MatterTitle { get; set; }
    }

    public class DocumentDetailDto : DocumentListDto
    {
        public string? Description { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public string? MimeType { get; set; }
        public long? FolderId { get; set; }
        public string? FolderName { get; set; }
        public long? MatterId { get; set; }
        public long? ContactId { get; set; }
        public string? ContactName { get; set; }
        public bool IsTemplate { get; set; }
        public bool IsArchived { get; set; }
        public List<DocumentVersionDto> Versions { get; set; } = new();
    }

    public class CreateDocumentDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public long? DocumentTypeId { get; set; }
        public long? FolderId { get; set; }
        public long? MatterId { get; set; }
        public long? ContactId { get; set; }
    }

    public class UpdateDocumentDto
    {
        public long Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public long? DocumentTypeId { get; set; }
        public long? FolderId { get; set; }
        public bool? IsArchived { get; set; }
    }

    public class DocumentVersionDto
    {
        public long Id { get; set; }
        public int Version { get; set; }
        public string FileName { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string? ChangeSummary { get; set; }
        public string UploadedByName { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; }
    }

    public class DocumentShareDto
    {
        public long? SharedWithUserId { get; set; }
        public string? SharedWithEmail { get; set; }
        public string Permission { get; set; } = "VIEW";
        public DateTime? ExpiresAt { get; set; }
    }

    public class DocumentSummaryDto
    {
        public string Summary { get; set; } = string.Empty;
        public List<string> KeyPoints { get; set; } = new();
        public DateTime GeneratedAt { get; set; }
    }
}
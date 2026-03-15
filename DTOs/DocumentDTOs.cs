using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LawFirmAPI.DTOs
{
    // Document List DTO
    public class DocumentListDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string FileName { get; set; }
        public string FileSize { get; set; }
        public string MimeType { get; set; }
        public int Version { get; set; }
        public string DocumentType { get; set; }
        public string FolderName { get; set; }
        public long? FolderId { get; set; }
        public string MatterName { get; set; }
        public long? MatterId { get; set; }
        public string UploadedByName { get; set; }
        public DateTime UploadedAt { get; set; }
        public bool IsTemplate { get; set; }
    }

    // Document Detail DTO
    public class DocumentDetailDto : DocumentListDto
    {
        public string Description { get; set; }
        public string FilePath { get; set; }
        public string Extension { get; set; }
        public string Metadata { get; set; }
        public DateTime? LastAccessedAt { get; set; }
        public List<DocumentVersionDto> Versions { get; set; }
    }

    // Upload Document DTO
    public class UploadDocumentDto
    {
        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        public long? DocumentTypeId { get; set; }
        public long? FolderId { get; set; }
        public long? MatterId { get; set; }
        public long? ContactId { get; set; }

        public bool IsTemplate { get; set; } = false;

        [Required]
        public IFormFile File { get; set; }
    }

    // Document Version DTO
    public class DocumentVersionDto
    {
        public int Version { get; set; }
        public string FileName { get; set; }
        public string FileSize { get; set; }
        public string ChangeSummary { get; set; }
        public string UploadedByName { get; set; }
        public DateTime UploadedAt { get; set; }
    }

    // Folder DTO
    public class FolderDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Path { get; set; }
        public long? ParentFolderId { get; set; }
        public string ParentFolderName { get; set; }
        public int DocumentCount { get; set; }
        public int SubFolderCount { get; set; }
        public string CreatedByName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateFolderDto
    {
        [Required]
        [StringLength(255)]
        public string Name { get; set; }

        public string Description { get; set; }
        public long? ParentFolderId { get; set; }
    }
}
using System;
using System.ComponentModel.DataAnnotations;

namespace FYPProject.Models
{
    public class ExportRequest
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        public string Topic { get; set; } = string.Empty;
        
        public int SlideCount { get; set; } = 10;
        public bool GenerateImages { get; set; }
        
        [Required]
        public string SlidesJson { get; set; } = string.Empty;
        
        public string? FilePath { get; set; }
        public string? ExportFormat { get; set; } = "pptx";
        public string? Status { get; set; } = "pending";
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ProcessedAt { get; set; }
        
        // Foreign key
        public string? UserId { get; set; }
        public virtual ApplicationUser? User { get; set; }
    }
}
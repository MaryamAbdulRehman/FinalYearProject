using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FYPProject.Models
{
    public class Presentation
    {
        [Key]
        public int Id { get; set; }

        public string? UserId { get; set; }
        public string? UserEmail { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Topic { get; set; } = string.Empty;

        // JSON string of slides
        [Column("Content")]
        public string SlidesJson { get; set; } = "[]";

        public string? Template { get; set; }
        public int SlideCount { get; set; }

        public bool HasImages { get; set; }      // DB column
        [NotMapped]
        public bool GenerateImages { get => HasImages; set => HasImages = value; }


        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        [StringLength(50)]
        public string? Status { get; set; } = "draft";

        public string? FilePath { get; set; }     // PPT file path

        [NotMapped]
        public string? PptFilePath { get => FilePath; set => FilePath = value; }

        // Extra properties used by controllers (not stored)
        [NotMapped]
        public string? ExportFormat { get; set; }
        [NotMapped]
        public DateTime? ExportedAt { get; set; }
        [NotMapped]
        public string? GeneratedImagesJson { get; set; }

        // Navigation
        public virtual ICollection<GeneratedImage> Images { get; set; } = new List<GeneratedImage>();
    }
}
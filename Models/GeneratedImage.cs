using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace FYPProject.Models
{
    public class GeneratedImage
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(500)]
        public string Prompt { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;
        public string? LocalPath { get; set; }
        public string? Style { get; set; } = "realistic";
        public int Width { get; set; } = 1024;
        public int Height { get; set; } = 768;
        public string? AspectRatio { get; set; }

        public string Status { get; set; } = "completed";
        public string? ErrorMessage { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int? PresentationId { get; set; }
        public string? UserId { get; set; }
        [Column("UserEmail")]
        public string UserEmail { get; set; } = string.Empty;
    }
}
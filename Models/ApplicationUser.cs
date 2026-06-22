using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace FYPProject.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLogin { get; set; }
        public string? ProfileImage { get; set; }
        public bool IsActive { get; set; } = true;
        public string? SubscriptionType { get; set; }
        
        // Navigation properties
        public virtual ICollection<Presentation> Presentations { get; set; } = new List<Presentation>();
        public virtual ICollection<GeneratedImage> GeneratedImages { get; set; } = new List<GeneratedImage>();
        public virtual ICollection<ExportRequest> ExportRequests { get; set; } = new List<ExportRequest>();
        
        // User preferences
        public string? DefaultTemplate { get; set; } = "Business";
        public string? DefaultImageStyle { get; set; } = "realistic";
        public bool AutoSavePresentations { get; set; } = true;
    }
}
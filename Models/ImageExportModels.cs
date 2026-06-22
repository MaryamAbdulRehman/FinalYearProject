using System.ComponentModel.DataAnnotations;

namespace FYPProject.Models
{
    public class ImageExportOptions
    {
        [Display(Name = "Image Size")]
        public string Size { get; set; } = "Medium";

        [Display(Name = "Custom Width")]
        [Range(100, 5000)]
        public int? CustomWidth { get; set; }

        [Display(Name = "Custom Height")]
        [Range(100, 5000)]
        public int? CustomHeight { get; set; }

        [Display(Name = "Format")]
        public string Format { get; set; } = "PNG";

        [Display(Name = "Quality (JPG Only)")]
        [Range(1, 100)]
        public int Quality { get; set; } = 90;

        [Display(Name = "Include Watermark")]
        public bool IncludeWatermark { get; set; } = true;
    }

    public class ExportRequestModel
    {
        [Required]
        public string? PresentationId { get; set; }

        [Required]
        public string? ExportType { get; set; } // "PPTX", "PDF", "VIDEO", "IMAGE"

        public ImageExportOptions? ImageOptions { get; set; }

        public bool IncludeNotes { get; set; } = false;

        public string Template { get; set; } = "Default";
    }

    public class ImageSizePreset
    {
        public string? Name { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public string? Description { get; set; }

        public static List<ImageSizePreset> GetPresets()
        {
            return new List<ImageSizePreset>
            {
                new ImageSizePreset { Name = "Small", Width = 640, Height = 480, Description = "640×480 (Web Use)" },
                new ImageSizePreset { Name = "Medium", Width = 1280, Height = 720, Description = "1280×720 (HD)" },
                new ImageSizePreset { Name = "Large", Width = 1920, Height = 1080, Description = "1920×1080 (Full HD)" },
                new ImageSizePreset { Name = "Presentation", Width = 1920, Height = 1080, Description = "1920×1080 (16:9)" },
                new ImageSizePreset { Name = "Square", Width = 1024, Height = 1024, Description = "1024×1024 (Square)" },
                new ImageSizePreset { Name = "Instagram", Width = 1080, Height = 1080, Description = "1080×1080 (Instagram)" },
                new ImageSizePreset { Name = "Twitter", Width = 1200, Height = 675, Description = "1200×675 (Twitter)" },
                new ImageSizePreset { Name = "Custom", Width = 0, Height = 0, Description = "Custom dimensions" }
            };
        }
    }
}

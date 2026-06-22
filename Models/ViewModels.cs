using System.ComponentModel.DataAnnotations;

namespace FYPProject.Models
{
    // Account ViewModels
    public class LoginViewModel
    {
        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [Display(Name = "Remember me")]
        public bool RememberMe { get; set; }
    }

    public class RegisterViewModel
    {
        [Required]
        [Display(Name = "Full Name")]
        public string? FullName { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string? ConfirmPassword { get; set; }
    }

    public class ForgotPasswordViewModel
    {
        [Required]
        [EmailAddress]
        public string? Email { get; set; }
    }

    public class ResetPasswordViewModel
    {
        [Required]
        public string? Token { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password")]
        public string? ConfirmPassword { get; set; }
    }

    // Dashboard ViewModels
    public class CreatePresentationViewModel
    {
        [Required(ErrorMessage = "Topic is required")]
        [Display(Name = "Topic / Subject")]
        public string? Topic { get; set; }

        [Display(Name = "Detailed Description")]
        public string? Description { get; set; }

        [Range(3, 20, ErrorMessage = "Slides must be between 3 and 20")]
        public int SlideCount { get; set; } = 10;

        [Display(Name = "Template")]
        public string? Template { get; set; } = "Business";

        [Display(Name = "Generate Images")]
        public bool GenerateImages { get; set; } = true;


        [Display(Name = "Visual Style")]
        public string? Style { get; set; } = "realistic";
    }

    public class ImageGenerationViewModel
    {
        [Required]
        [Display(Name = "Image Description")]
        public string? Prompt { get; set; }

        [Range(1, 4, ErrorMessage = "Count must be between 1 and 4")]
        [Display(Name = "Number of Images")]
        public int Count { get; set; } = 1;

        [Display(Name = "Style")]
        public string? Style { get; set; } = "realistic";

        [Display(Name = "Aspect Ratio")]
        public string? AspectRatio { get; set; } = "1:1";

        [Display(Name = "Quality")]
        public string? Quality { get; set; } = "standard";
    }

    public class UserSettingsViewModel
    {
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? PreferredTheme { get; set; }
    }

    public class ProjectViewModel
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public int SlideCount { get; set; }
        public string? Status { get; set; }
    }

    // AI Models are now defined in Services namespace to avoid ambiguity

    public class SlideData
    {
        public string id { get; set; } = string.Empty;
        public string title { get; set; } = string.Empty;
        public string content { get; set; } = string.Empty; // Paragraph content
        public List<string> bulletPoints { get; set; } = new();
        public string imageUrl { get; set; } = string.Empty;
    }

    public class ExportPptRequest
    {
        public string title { get; set; } = "";
        public List<SlideExport> slides { get; set; } = new();
    }

    public class SlideExport
    {
        public string title { get; set; } = "";
        public string content { get; set; } = "";
        public List<string> bulletPoints { get; set; } = new();
        public string? imageUrl { get; set; }
    }
    public class ProjectManagerViewModel
    {
        public List<Presentation> Presentations { get; set; } = new();
        public List<GeneratedImage> StandaloneImages { get; set; } = new();
    }
    public class ImageEditRequest
    {
        public string Id { get; set; } = string.Empty;
        public string ImageData { get; set; } = string.Empty; // Base64
    }

}
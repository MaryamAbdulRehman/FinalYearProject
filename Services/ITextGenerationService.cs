using System.Collections.Generic;
using System.Threading.Tasks;

namespace FYPProject.Services
{
    public interface ITextGenerationService
    {
        Task<PresentationContent> GeneratePresentationContentAsync(string topic, int slideCount, string? description = null);
    }

    public class PresentationContent
    {
        public string Title { get; set; } = string.Empty;
        public List<Slide> Slides { get; set; } = new();
    }

    public class Slide
    {
        public string Title { get; set; } = string.Empty;
        public List<string> BulletPoints { get; set; } = new();
        public string Content { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
    }
}
using System.Threading.Tasks;
using FYPProject.Models;

namespace FYPProject.Services
{
    public interface IImageGenerationService
    {
        Task<GeneratedImage> GenerateImageAsync(string prompt, string style, int width, int height, string? userId = null, int? seed = null);
    }
}
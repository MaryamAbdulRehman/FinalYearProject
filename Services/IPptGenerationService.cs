using System.Threading.Tasks;

namespace FYPProject.Services
{
    public interface IPptGenerationService
    {
        Task<byte[]> GeneratePptBytesAsync(string slidesJson, string title);
        Task<string> SavePptToFileAsync(byte[] pptBytes, string fileName);
    }
}


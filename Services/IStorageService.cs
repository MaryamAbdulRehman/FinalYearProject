using System.Threading.Tasks;

namespace FYPProject.Services
{
    public interface IStorageService
    {
        Task<string> SaveBytesAsync(string folderOrContainer, string fileName, byte[] content, string contentType = "application/octet-stream");
    }
}


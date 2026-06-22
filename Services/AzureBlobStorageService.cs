using System;
using System.IO;
using System.Threading.Tasks;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Configuration;

namespace FYPProject.Services
{
    public class AzureBlobStorageService : IStorageService
    {
        private readonly BlobServiceClient _blobServiceClient;
        private readonly string _containerPrefix;

        public AzureBlobStorageService(IConfiguration configuration)
        {
            var connectionString = configuration["Azure:Blob:ConnectionString"];
            _containerPrefix = configuration["Azure:Blob:ContainerPrefix"] ?? "mind2deck";
            _blobServiceClient = new BlobServiceClient(connectionString);
        }

        public async Task<string> SaveBytesAsync(string folderOrContainer, string fileName, byte[] content, string contentType = "application/octet-stream")
        {
            var containerName = $"{_containerPrefix}-{folderOrContainer}".ToLowerInvariant();
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

            var blobClient = containerClient.GetBlobClient(fileName);
            using var ms = new MemoryStream(content);
            var options = new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders { ContentType = contentType }
            };
            await blobClient.UploadAsync(ms, options);
            return blobClient.Uri.ToString();
        }
    }
}


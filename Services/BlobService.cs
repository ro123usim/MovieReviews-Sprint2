using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Threading.Tasks;

namespace MovieReviews.Services
{
    public class BlobService
    {
        private readonly BlobContainerClient _container;

        public BlobService(string connectionString)
        {
            // Force a version compatible with Azurite
            var blobServiceClient = new BlobServiceClient(
                connectionString,
                new BlobClientOptions(Azure.Storage.Blobs.BlobClientOptions.ServiceVersion.V2021_08_06)
            );

            _container = blobServiceClient.GetBlobContainerClient("posters");
        }

        public async Task InitializeAsync()
        {
            await _container.CreateIfNotExistsAsync();
        }

        public async Task<string> UploadFileAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty", nameof(file));

            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var blobClient = _container.GetBlobClient(fileName);

            using var stream = file.OpenReadStream();
            await blobClient.UploadAsync(stream, overwrite: true);

            return blobClient.Uri.ToString();
        }
    }
}

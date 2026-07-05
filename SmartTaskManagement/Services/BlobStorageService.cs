using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;

namespace SmartTaskManagement.Services
{
    public class BlobStorageService
    {
        private readonly BlobContainerClient _containerClient;

        public BlobStorageService(IConfiguration configuration)
        {
            //string connectionString = configuration["AzureBlobStorage:ConnectionString"];
            string connectionString = configuration.GetConnectionString("BlobStorage");
            string containerName = configuration["BlobStorage:ContainerName"];

            BlobServiceClient blobServiceClient = new BlobServiceClient(connectionString);

            _containerClient = blobServiceClient.GetBlobContainerClient(containerName);

            _containerClient.CreateIfNotExists(PublicAccessType.None);
        }

        public async Task<string> UploadFileAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return null;

            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

            BlobClient blobClient = _containerClient.GetBlobClient(fileName);

            using (var stream = file.OpenReadStream())
            {
                await blobClient.UploadAsync(stream, overwrite: true);
            }

            return blobClient.Uri.ToString();
        }

        public async Task DeleteFileAsync(string fileUrl)
        {
            if (string.IsNullOrEmpty(fileUrl))
                return;

            Uri uri = new Uri(fileUrl);

            string fileName = Path.GetFileName(uri.LocalPath);

            BlobClient blobClient = _containerClient.GetBlobClient(fileName);

            await blobClient.DeleteIfExistsAsync();
        }
        public string GetBlobSasUrl(string blobUrl)
        {
            if (string.IsNullOrEmpty(blobUrl))
                return "";

            Uri uri = new Uri(blobUrl);

            string blobName = Path.GetFileName(uri.LocalPath);

            BlobClient blobClient = _containerClient.GetBlobClient(blobName);

            if (!blobClient.CanGenerateSasUri)
            {
                return blobUrl;
            }

            BlobSasBuilder sasBuilder = new BlobSasBuilder
            {
                BlobContainerName = _containerClient.Name,
                BlobName = blobName,
                Resource = "b",
                ExpiresOn = DateTimeOffset.UtcNow.AddHours(1)
            };

            sasBuilder.SetPermissions(BlobSasPermissions.Read);

            Uri sasUri = blobClient.GenerateSasUri(sasBuilder);

            return sasUri.ToString();
        }
    }
}

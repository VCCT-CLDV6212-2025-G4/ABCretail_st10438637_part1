using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Http;

namespace ABCretail.Services
{
    public class ProductBlobService
    {
        private readonly BlobContainerClient _blobContainerClient;

        public ProductBlobService(BlobServiceClient blobSvc, StorageNames names)
        {
            _blobContainerClient = blobSvc.GetBlobContainerClient(names.BlobContainer);
            _blobContainerClient.CreateIfNotExists(PublicAccessType.Blob);
        }
        //-------------------------------------------------------------------------------------------------//

        public async Task<string> UploadAsync(IFormFile image)
        {
            if (image == null || image.Length == 0)
            {
                throw new ArgumentException("Image file is null or empty", nameof(image));
            }

            var safeName = cleanUp(image.FileName);
            var blobName = $"{Guid.NewGuid()}-{safeName}";
            var blob = _blobContainerClient.GetBlobClient(blobName);

            using var stream = image.OpenReadStream();
            await blob.UploadAsync(stream, new BlobHttpHeaders { ContentType = image.ContentType });
            return blob.Uri.ToString();
        }
        //-------------------------------------------------------------------------------------------------//

        private string cleanUp(string filename)
        {
            foreach (var c in Path.GetInvalidFileNameChars())
            {
                filename = filename.Replace(c, '-');
            }
            return filename;
        }



    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Azure;
using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;
using Microsoft.AspNetCore.Http;

namespace ABCretail.Services
{
    public class ContractFileService
    {
        private readonly ShareClient _shareClient;
        private static readonly HashSet<string> Allowed = new(StringComparer.OrdinalIgnoreCase)
        { ".pdf", ".doc", ".docx", ".txt" };

        //---------------------------------------------------------------------------------------------//

        public ContractFileService(ShareServiceClient shareSvc, StorageNames names)
        {
            _shareClient = shareSvc.GetShareClient(names.FileShare);
            _shareClient.CreateIfNotExists();
        }

        //---------------------------------------------------------------------------------------------//

        public async Task<string> UploadAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is null or empty", nameof(file));

            var ext = Path.GetExtension(file.FileName);
            if (!Allowed.Contains(ext))
                throw new ArgumentException($"File type {ext} is not allowed", nameof(file));

            var safeName = CleanUp(file.FileName);
            var fileName = $"{Guid.NewGuid()}-{safeName}";

            var directory = _shareClient.GetRootDirectoryClient();
            var fileClient = directory.GetFileClient(fileName);

            // Create the file with its full length (required by Azure Files)
            await fileClient.CreateAsync(file.Length);

            // Upload in 4 MB chunks (Azure Files limit)
            const int chunkSize = 4 * 1024 * 1024;
            long offset = 0;
            var buffer = new byte[chunkSize];

            using var stream = file.OpenReadStream();
            while (true)
            {
                var read = await stream.ReadAsync(buffer, 0, buffer.Length);
                if (read <= 0) break;

                using var ms = new MemoryStream(buffer, 0, read, writable: false);
                await fileClient.UploadRangeAsync(
                    new HttpRange(offset, read),
                    ms
                );
                offset += read;
            }

            // Set MIME type for correct downloads
            // Set MIME type for correct downloads
            await fileClient.SetHttpHeadersAsync(new ShareFileSetHttpHeadersOptions
            {
                HttpHeaders = new ShareFileHttpHeaders
                {
                    ContentType = file.ContentType
                }
            });
            

            return fileClient.Uri.ToString();
        }

        //---------------------------------------------------------------------------------------------//

        public async Task<List<string>> ListFilesAsync()
        {
            var directory = _shareClient.GetRootDirectoryClient();
            var files = new List<string>();

            await foreach (ShareFileItem file in directory.GetFilesAndDirectoriesAsync())
            {
                if (!file.IsDirectory)
                    files.Add(file.Name);
            }

            return files;
        }

        //---------------------------------------------------------------------------------------------//

        private string CleanUp(string filename)
        {
            foreach (var c in Path.GetInvalidFileNameChars())
                filename = filename.Replace(c, '-');
            return filename.Trim();
        }
    }
}

//------------------------------------------- END OF FILE ------------------------------------------//

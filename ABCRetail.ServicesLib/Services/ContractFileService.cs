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


            var provider = new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider();
            var contentType = file.ContentType;
            if (string.IsNullOrWhiteSpace(contentType) &&
                !provider.TryGetContentType(file.FileName, out contentType))
            {
                contentType = "application/octet-stream";
            }

            await fileClient.SetHttpHeadersAsync(new ShareFileSetHttpHeadersOptions
            {
                HttpHeaders = new ShareFileHttpHeaders
                {
                    ContentType = contentType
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

        //---------------------------------------------------------------------------------------------//
        // Stream-based overload for Azure Files (used by Functions)
        public async Task<string> UploadAsync(Stream content, string fileName, string contentType)
        {
            if (content == null) throw new ArgumentNullException(nameof(content));
            if (string.IsNullOrWhiteSpace(fileName)) throw new ArgumentException("Missing fileName", nameof(fileName));

            var ext = Path.GetExtension(fileName);
            if (!Allowed.Contains(ext))
                throw new ArgumentException($"File type {ext} is not allowed", nameof(fileName));

            if (!content.CanSeek)
            {
                var copy = new MemoryStream();
                await content.CopyToAsync(copy);
                copy.Position = 0;
                content = copy;
            }

            var directory = _shareClient.GetRootDirectoryClient();
            var safeName = CleanUp(fileName);
            var finalName = $"{Guid.NewGuid()}-{safeName}";
            var fileClient = directory.GetFileClient(finalName);

            await fileClient.CreateAsync(content.Length);

            const int chunk = 4 * 1024 * 1024;
            var buffer = new byte[chunk];
            long offset = 0;
            int read;
            while ((read = await content.ReadAsync(buffer, 0, buffer.Length)) > 0)
            {
                using var ms = new MemoryStream(buffer, 0, read, writable: false);
                await fileClient.UploadRangeAsync(new HttpRange(offset, read), ms);
                offset += read;
            }

            // Choose content type: prefer provided, then infer, else octet-stream
            if (string.IsNullOrWhiteSpace(contentType))
            {
                var provider = new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider();
                if (!provider.TryGetContentType(fileName, out contentType))
                    contentType = "application/octet-stream";
            }

            await fileClient.SetHttpHeadersAsync(new ShareFileSetHttpHeadersOptions
            {
                HttpHeaders = new ShareFileHttpHeaders
                {
                    ContentType = contentType
                }
            });
            
            return fileClient.Uri.ToString();
        }
    }
}

//------------------------------------------- END OF FILE ------------------------------------------//

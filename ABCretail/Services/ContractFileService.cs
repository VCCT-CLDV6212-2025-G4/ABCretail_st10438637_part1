using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;
using static System.Web.Razor.Parser.SyntaxConstants;

namespace ABCretail.Services
{
    public class ContractFileService
    {
        private readonly ShareClient _shareClient;
        private static readonly HashSet<string> Allowed = new(StringComparer.OrdinalIgnoreCase) { ".pdf", ".doc", ".docx", ".txt" };

        public ContractFileService(ShareServiceClient shareSvc, StorageNames names)
        {
            _shareClient = shareSvc.GetShareClient(names.FileShare);
            _shareClient.CreateIfNotExists();
        }
        //-------------------------------------------------------------------------------------------------//

        public async Task<string> UploadAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("File is null or empty", nameof(file));
            }

            var ext = Path.GetExtension(file.FileName);

            if (!Allowed.Contains(ext))
            {
                throw new ArgumentException($"File type {ext} is not allowed", nameof(file));
            }

            var safeName = cleanUp(file.FileName);
            var fileName = $"{Guid.NewGuid()}-{safeName}";
            var directory = _shareClient.GetRootDirectoryClient();
            var fileClient = directory.GetFileClient(fileName);

            using var stream = file.OpenReadStream();

            await fileClient.CreateAsync(stream.Length);
            await fileClient.UploadAsync(stream);

            return fileClient.Uri.ToString();
        }
        //-------------------------------------------------------------------------------------------------//

        public async Task<List<string>> ListFilesAsync()
        {
            var directory = _shareClient.GetRootDirectoryClient();
            var files = new List<string>();
            await foreach (ShareFileItem file in directory.GetFilesAndDirectoriesAsync())
            {
                if (!file.IsDirectory)
                {
                    files.Add(file.Name);
                }
            }
            return files;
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
//------------------------------------------- END OF FILE ------------------------------------------//
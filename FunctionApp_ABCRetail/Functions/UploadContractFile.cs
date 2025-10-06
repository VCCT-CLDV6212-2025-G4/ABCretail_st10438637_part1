using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using ABCretail.Services;                 
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace FunctionApp_ABCRetail.Funtions
{
    public class UploadContractFile
    {
        private readonly ContractFileService _files;
        public UploadContractFile(ContractFileService files) => _files = files;

        public record Payload(string FileName, string ContentType, string Base64);

        [FunctionName("UploadContractFile")]
        public async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "files/upload")]
            HttpRequest req,
            ILogger log)
        {
            try
            {
                using var reader = new StreamReader(req.Body);
                var json = await reader.ReadToEndAsync();
                var payload = JsonSerializer.Deserialize<Payload>(json);

                if (payload is null ||
                    string.IsNullOrWhiteSpace(payload.FileName) ||
                    string.IsNullOrWhiteSpace(payload.Base64))
                    return new BadRequestObjectResult("Missing FileName or Base64.");

                var bytes = Convert.FromBase64String(payload.Base64);
                await using var ms = new MemoryStream(bytes);

                // Use the stream overload you added earlier
                var url = await _files.UploadAsync(
                    ms,
                    payload.FileName,
                    string.IsNullOrWhiteSpace(payload.ContentType) ? "application/octet-stream" : payload.ContentType
                );

                return new OkObjectResult(new { url });
            }
            catch (FormatException)
            {
                return new BadRequestObjectResult("Base64 is invalid.");
            }
            catch (Exception ex)
            {
                log.LogError(ex, "UploadContractFile failed");
                return new ObjectResult("Internal error") { StatusCode = 500 };
            }
        }
    }
}

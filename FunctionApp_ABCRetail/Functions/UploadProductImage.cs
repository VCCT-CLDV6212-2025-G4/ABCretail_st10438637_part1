using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.Azure.WebJobs;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ABCretail.Services;
using System.Text.Json;
using Microsoft.AspNetCore.Http.Internal;

namespace FunctionApp_ABCRetail.Funtions
{
    public class UploadProductImage
    {
        private readonly ProductBlobService _blobs;

        // DI from your Startup.cs
        public UploadProductImage(ProductBlobService blobs) => _blobs = blobs;

        public record Payload(string FileName, string ContentType, string Base64);

        [FunctionName("UploadProductImage")]
        public async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "blob/upload")]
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

                // Adjusted to match the existing ProductBlobService.UploadAsync signature
                var formFile = new FormFile(ms, 0, ms.Length, "file", payload.FileName)
                {
                    Headers = new HeaderDictionary(),
                    ContentType = string.IsNullOrWhiteSpace(payload.ContentType)
                        ? "application/octet-stream"
                        : payload.ContentType
                };

                var url = await _blobs.UploadAsync(formFile);

                return new OkObjectResult(new { url });
            }
            catch (FormatException)
            {
                return new BadRequestObjectResult("Base64 is invalid.");
            }
            catch (Exception ex)
            {
                log.LogError(ex, "UploadProductImage failed");
                return new ObjectResult("Internal error") { StatusCode = 500 };
            }
        }
    }
}
//----------------------------------------- END OF FILE ------------------------------------------//
using System.Text.Json;
using M365AuditListener.Infrastructure.ApiKey;
using M365AuditListener.Infrastructure.Audit;
using M365AuditListener.Models;
using Microsoft.AspNetCore.Mvc;

namespace M365AuditListener.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class M365AuditController : ControllerBase
    {
        private readonly ManagementApiClient _managementApiClient;
        private readonly ILogger<M365AuditController> _logger;

        public M365AuditController(ManagementApiClient managementApiClient, ILogger<M365AuditController> logger)
        {
            _managementApiClient = managementApiClient;
            _logger = logger;
        }

        [ApiKey]
        [HttpGet]
        public IActionResult Get()
        {
            // Log headers
            foreach (var header in Request.Headers)
            {
                _logger.LogInformation("Header: {Name}={Value}", header.Key, string.Join(", ", header.Value.ToArray()));
            }
            return Ok("M365 Audit Listener is running.");
        }

        [ApiKey]
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] object? payload)
        {
            _logger.LogInformation("M365AuditController received a POST request.");
            try
            {
                // Check if it's a validation request (object with validationCode).  
                // When subscribing, M365 Audit sends this first to validate the webhook.
                if (payload is JsonElement jsonElement)
                {
                    if (jsonElement.ValueKind == JsonValueKind.Object &&
                        jsonElement.TryGetProperty("validationCode", out var validationCodeElement))
                    {
                        var validationCode = validationCodeElement.GetString();
                        _logger.LogInformation("Validation request received with code: {ValidationCode}", validationCode);
                        return Ok(new { validationCode = validationCode });
                    }

                }

                // Otherwise, validate it's an array of AuditTriggerContent
                if (payload is JsonElement arrayElement && arrayElement.ValueKind == JsonValueKind.Array)
                {
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var auditContent = JsonSerializer.Deserialize<AuditTriggerContent[]>(arrayElement.GetRawText(), options);
                    
                    if (auditContent != null && auditContent.Length > 0)
                    {
                        _logger.LogInformation("Received {Count} audit entries", auditContent.Length);
                        foreach (var content in auditContent)
                        {
                            _logger.LogInformation("AuditTrigger - ContentType: {ContentType}, ContentId: {ContentId}", content.ContentType, content.ContentId);
                            var auditData = await _managementApiClient.GetAuditContentAsync(content.ContentUri);
                            _logger.LogInformation("Fetched audit data: {AuditDataId}", content.ContentId);
                            var tempFilePath = Path.Combine(Path.GetTempPath(), $"audit_{content.ContentId}_{DateTime.Now:yyyyMMdd_HHmmss}.json");
                            await System.IO.File.WriteAllTextAsync(tempFilePath, auditData);
                            _logger.LogInformation("Audit data written to temp file: {FilePath}", tempFilePath);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while logging request");
            }
            return Ok();
        }
    }
}
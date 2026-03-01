using Azure.Security.KeyVault.Secrets;
using Microsoft.AspNetCore.Mvc;

namespace FixedIncome.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class HealthController : ControllerBase
{
    private readonly SecretClient? _secretClient;
    private readonly IConfiguration _configuration;

    public HealthController(SecretClient? secretClient, IConfiguration configuration)
    {
        _secretClient = secretClient;
        _configuration = configuration;
    }

    [HttpGet]
    public IActionResult Get()
    {
        var keyVaultStatus = "unavailable";
        var keyVaultUri = _configuration["KeyVaultUri"];

        if (!string.IsNullOrEmpty(keyVaultUri) && _secretClient != null)
        {
            try
            {
                _ = _secretClient.GetSecret("health-check");
                keyVaultStatus = "connected";
            }
            catch
            {
                keyVaultStatus = "unavailable";
            }
        }

        var response = new
        {
            status = "healthy",
            timestamp = DateTime.UtcNow.ToString("o"),
            version = "1.0.0",
            keyVault = keyVaultStatus
        };

        return Ok(response);
    }
}

using System.Net.Http.Headers;
using Azure.Core;
using Azure.Identity;

namespace M365AuditListener.Infrastructure.Audit;

public class ManagementApiClient
{
    private readonly string _tenantId;
    private readonly string _clientId;
    private readonly string _clientSecret;
    private readonly string[] _scopes;
    private string? _cachedToken;
    private DateTime _tokenExpiration;
    private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);
    private readonly HttpClient _httpClient = new HttpClient();

    public ManagementApiClient(string tenantId, string clientId, string clientSecret, string[] scopes)
    {
        _tenantId = tenantId ?? throw new ArgumentNullException(nameof(tenantId));
        _clientId = clientId ?? throw new ArgumentNullException(nameof(clientId));
        _clientSecret = clientSecret ?? throw new ArgumentNullException(nameof(clientSecret));
        _scopes = scopes ?? throw new ArgumentNullException(nameof(scopes));
        _tokenExpiration = DateTime.MinValue;
    }

    public async Task<string> GetAuditContentAsync(string contentUri, CancellationToken cancellationToken = default)
    {
        await ValidateHttpClientAsync(cancellationToken);
        var response = await _httpClient.GetAsync(contentUri, cancellationToken);
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        return content;
    }

    /// <summary>
    /// Validates if HTTP client have a valid authorization token.
    /// Acquires and caches tokens using the client credentials flow, refreshing when necessary.
    /// </summary>
    private async Task ValidateHttpClientAsync(CancellationToken cancellationToken = default)
    {
        if (IsTokenExpired())
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                if (IsTokenExpired())
                {
                    var credential = new ClientSecretCredential(_tenantId, _clientId, _clientSecret);

                    var tokenRequestContext = new TokenRequestContext(_scopes);
                    var tokenResult = await credential.GetTokenAsync(tokenRequestContext, cancellationToken);

                    _cachedToken = tokenResult.Token;
                    _tokenExpiration = tokenResult.ExpiresOn.UtcDateTime;
                    _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _cachedToken);
                }
            }
            finally
            {
                _semaphore.Release();
            }
        }
    }

    private bool IsTokenExpired()
    {
        return string.IsNullOrEmpty(_cachedToken) || DateTime.UtcNow.AddMinutes(5) > _tokenExpiration;
    }
}   

    
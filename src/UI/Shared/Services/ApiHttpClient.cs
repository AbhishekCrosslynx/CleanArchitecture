namespace Shared.Services;

/// <summary>
/// Typed HttpClient for API calls to the backend server.
/// This client is pre-configured with authentication and error handling.
/// </summary>
public class ApiHttpClient
{
    private readonly HttpClient _httpClient;

    public ApiHttpClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Gets the underlying HttpClient instance configured for API calls.
    /// Includes authentication headers and error handling.
    /// </summary>
    public HttpClient Client => _httpClient;
}

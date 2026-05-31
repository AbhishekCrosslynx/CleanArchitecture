using Microsoft.JSInterop;

namespace Shared.Authentication;

/// <summary>
/// In-memory cache for JWT token.
/// Provides fast, non-blocking access to authentication token.
/// Single source of truth for current session.
/// </summary>
public interface ITokenCache
{
    /// <summary>
    /// Get current token from memory (fast, non-blocking).
    /// Returns null if not authenticated.
    /// </summary>
    string? GetToken();

    /// <summary>
    /// Set token in memory cache and persist to localStorage.
    /// Call this on login/refresh.
    /// </summary>
    Task SetTokenAsync(string token);

    /// <summary>
    /// Updates ONLY the in-memory cache.
    /// Used for multi-tab synchronization.
    /// Does NOT touch browser storage.
    /// </summary>
    void SetCachedToken(string? token);

    /// <summary>
    /// Clear token from memory and localStorage.
    /// Call this on logout.
    /// </summary>
    Task ClearTokenAsync();

    /// <summary>
    /// Initialize cache from localStorage on app startup.
    /// Call this once in Program.cs or App.razor.
    /// </summary>
    Task InitializeAsync();

    /// <summary>
    /// Check if user is currently authenticated.
    /// </summary>
    bool IsAuthenticated { get; }
}

public sealed class TokenCache : ITokenCache, IDisposable
{
    private readonly IJSRuntime _jsRuntime;
    private string? _cachedToken;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public TokenCache(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public void Dispose()
    {
        _lock.Dispose();
    }

    public bool IsAuthenticated => !string.IsNullOrWhiteSpace(_cachedToken);

    /// <summary>
    /// Fast, synchronous read from memory.
    /// No localStorage access!
    /// </summary>
    public string? GetToken()
    {
        return _cachedToken;
    }

    /// <summary>
    /// Update memory cache and persist to localStorage.
    /// Thread-safe.
    /// Uses raw localStorage.setItem to avoid JSON serialization issues.
    /// </summary>
    public async Task SetTokenAsync(string token)
    {
        await _lock.WaitAsync();
        try
        {
            _cachedToken = token;
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", StorageKeys.AuthToken, token);
        }
        finally
        {
            _lock.Release();
        }
    }

    public void SetCachedToken(string? token)
    {
        _cachedToken = token;
    }

    /// <summary>
    /// Clear memory cache and localStorage.
    /// Thread-safe.
    /// Uses raw localStorage.removeItem to avoid JSON serialization issues.
    /// </summary>
    public async Task ClearTokenAsync()
    {
        await _lock.WaitAsync();
        try
        {
            _cachedToken = null;
            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", StorageKeys.AuthToken);
        }
        finally
        {
            _lock.Release();
        }
    }

    /// <summary>
    /// Load token from localStorage into memory cache.
    /// Call once at app startup.
    /// Uses raw localStorage.getItem to avoid JSON deserialization issues.
    /// </summary>
    public async Task InitializeAsync()
    {
        await _lock.WaitAsync();
        try
        {
            _cachedToken = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", StorageKeys.AuthToken);
        }
        finally
        {
            _lock.Release();
        }
    }
}

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;

namespace Shared.Authentication;

/// <summary>
/// Custom authentication state provider for JWT-based authentication.
/// Integrates with Blazor's built-in authorization system.
/// Works across all WebAssembly projects (Client, Operations, Test).
/// Supports multi-tab synchronization.
/// </summary>
public class CustomAuthenticationStateProvider : AuthenticationStateProvider, IAsyncDisposable
{
    private readonly ITokenCache _tokenCache;
    private readonly IJSRuntime _jsRuntime;
    private readonly JwtSecurityTokenHandler _jwtHandler = new();
    private IJSObjectReference? _authSyncModule;
    private DotNetObjectReference<CustomAuthenticationStateProvider>? _dotNetReference;
    private readonly NavigationManager _navigation;
    // Private flag for idempotency
    private bool _isDisposed;

    public CustomAuthenticationStateProvider(
        ITokenCache tokenCache,
        IJSRuntime jsRuntime,
        NavigationManager navigation)
    {
        _tokenCache = tokenCache;
        _jsRuntime = jsRuntime;
        _navigation = navigation;
    }

    /// <summary>
    /// Initialize authentication system: token cache and multi-tab synchronization.
    /// Call this once from App.razor or Program.cs on startup.
    /// </summary>
    public async Task InitializeAsync()
    {
        // First, load token from localStorage into memory cache
        await _tokenCache.InitializeAsync();

        // Then set up multi-tab synchronization
        try
        {
            _authSyncModule = await _jsRuntime.InvokeAsync<IJSObjectReference>(
                "import", "./_content/Shared/js/authSyncService.js");

            _dotNetReference = DotNetObjectReference.Create(this);
            await _authSyncModule.InvokeVoidAsync("initialize", _dotNetReference, StorageKeys.AuthToken);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to initialize auth sync: {ex.Message}");
        }
    }

    /// <summary>
    /// Called by JavaScript when auth state changes in another tab.
    /// </summary>
    [JSInvokable]
    public void OnStorageChanged(string? newToken)
    {
        if (string.IsNullOrWhiteSpace(newToken))
        {
            // Token removed - user logged out in another tab
            _tokenCache.SetCachedToken(null);
            NotifyAuthenticationStateChanged(Task.FromResult(CreateAnonymousState()));
            _navigation.NavigateTo("/");
        }
        else
        {
            // Token updated - user logged in or token refreshed in another tab
            _tokenCache.SetCachedToken(newToken);
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }
    }

    /// <summary>
    /// Gets the current authentication state by reading JWT from local storage.
    /// Called automatically by Blazor's authorization system.
    /// </summary>
    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        string? token = _tokenCache.GetToken();

        if (string.IsNullOrWhiteSpace(token))
        {
            return CreateAnonymousState();
        }

        try
        {
            JwtSecurityToken jwtToken = _jwtHandler.ReadJwtToken(token);
            // Validate token isn't expired
            if (jwtToken.ValidTo < DateTime.UtcNow)
            {
                // Token expired, clear it
                await _tokenCache.ClearTokenAsync();
                return CreateAnonymousState();
            }
            // Parse JWT token to extract claims
            IEnumerable<Claim> claims = jwtToken.Claims;
            var identity = new ClaimsIdentity(claims, "jwt");
            var user = new ClaimsPrincipal(identity);

            return new AuthenticationState(user);
        }
        catch
        {
            // Token is invalid, clear it
            await _tokenCache.ClearTokenAsync();
            return CreateAnonymousState();
        }
    }

    /// <summary>
    /// Call this after successful login to notify Blazor of authentication state change and Marks the user as authenticated.
    /// </summary>
    public async Task MarkUserAsAuthenticatedAsync(string token)
    {
        await _tokenCache.SetTokenAsync(token);

        JwtSecurityToken jwtToken = _jwtHandler.ReadJwtToken(token);
        IEnumerable<Claim> claims = jwtToken.Claims;
        var identity = new ClaimsIdentity(claims, "jwt");
        var user = new ClaimsPrincipal(identity);

        Task<AuthenticationState> authState = Task.FromResult(new AuthenticationState(user));
        NotifyAuthenticationStateChanged(authState);
    }

    /// <summary>
    /// Call this on logout to clear authentication state and marks the user as logged out.
    /// </summary>
    public async Task MarkUserAsLoggedOutAsync()
    {
        await _tokenCache.ClearTokenAsync();

        Task<AuthenticationState> authState = Task.FromResult(CreateAnonymousState());
        NotifyAuthenticationStateChanged(authState);
    }

    private static AuthenticationState CreateAnonymousState()
    {
        var anonymous = new ClaimsPrincipal(new ClaimsIdentity());
        return new AuthenticationState(anonymous);
    }

    public async ValueTask DisposeAsync()
    {
        // Flag to avoid double-disposal
        if (_isDisposed)
        {
            return;
        }

        _isDisposed = true;

        if (_authSyncModule is not null)
        {
            try
            {
                await _authSyncModule.InvokeVoidAsync("dispose");
                await _authSyncModule.DisposeAsync();
            }
            catch
            {
                // Ignore errors during disposal
            }
        }

        _dotNetReference?.Dispose();
    }
}

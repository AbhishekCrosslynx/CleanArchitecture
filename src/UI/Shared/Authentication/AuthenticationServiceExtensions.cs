using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Http;
using Shared.Services;
using Shared.Services.Api;
using Shared.State;

namespace Shared.Authentication;

/// <summary>
/// Extension methods for registering shared authentication services.
/// Use this in all WebAssembly projects (Client, Operations, Test) to avoid code duplication.
/// Requires AddCoreServices to be called first for Blazored.LocalStorage dependency.
/// </summary>
public static class AuthenticationServiceExtensions
{
    /// <summary>
    /// Registers all authentication-related services including:
    /// - CustomAuthenticationStateProvider
    /// - AuthService
    /// - HTTP client with authentication handlers
    /// Note: Requires Blazored.LocalStorage which should be registered via AddCoreServices.
    /// </summary>
    public static IServiceCollection AddSharedAuthentication(
        this IServiceCollection services,
        Uri apiBaseUrl,
        bool isDevelopment = false)
    {
        // Authorization core (enables [Authorize] attribute)
        services.AddAuthorizationCore();

        // Token cache (singleton - shared across all scopes)
        services.AddSingleton<ITokenCache, TokenCache>();

        // Custom authentication state provider
        services.AddScoped<CustomAuthenticationStateProvider>();
        services.AddScoped<AuthenticationStateProvider>(provider =>
            provider.GetRequiredService<CustomAuthenticationStateProvider>());

        // API services
        services.AddScoped<AuthService>();

        // ✅ TOGGLE BETWEEN MOCK AND REAL SERVICE
        // Development: Use mock data for rapid UI development
        // Production: Use real API
        //if (isDevelopment)
        //{
        //    services.AddScoped<ITodoService, MockTodoService>();
        //}
        //else
        //{
        services.AddScoped<ITodoService, TodoService>();
        //}

        // State containers (in-memory cache + change notifications)
        services.AddScoped<TodoState>();

        // HTTP message handlers
        services.AddTransient<AuthenticationHttpMessageHandler>();
        services.AddTransient(sp => new ErrorHandlingHttpMessageHandler(
            sp.GetRequiredService<ErrorNotificationService>(),
            sp.GetRequiredService<ILogger<ErrorHandlingHttpMessageHandler>>(),
            isDevelopment));

        // Typed HTTP client for API calls with authentication
        services.AddHttpClient<ApiHttpClient>(client =>
        {
            client.BaseAddress = apiBaseUrl;
        })
        .AddHttpMessageHandler<AuthenticationHttpMessageHandler>()
        .AddHttpMessageHandler<ErrorHandlingHttpMessageHandler>();

        return services;
    }
}

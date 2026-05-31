using Blazored.LocalStorage;
using Microsoft.Extensions.DependencyInjection;

namespace Shared.Extensions;

/// <summary>
/// Extension methods for registering core foundational services.
/// These are cross-cutting dependencies used by multiple feature areas.
/// Call this FIRST before other extension methods.
/// </summary>
public static class CoreServiceExtensions
{
    /// <summary>
    /// Registers core foundational services including:
    /// - Blazored LocalStorage (used by authentication, user preferences, etc.)
    /// </summary>
    public static IServiceCollection AddCoreServices(this IServiceCollection services)
    {
        // Local storage
        services.AddBlazoredLocalStorage();

        return services;
    }
}

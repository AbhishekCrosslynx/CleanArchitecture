using Microsoft.Extensions.DependencyInjection;
using MudBlazor;
using MudBlazor.Services;
using Shared.Services;
using Shared.Services.Notifications;
using Shared.Services.Portal;
using Shared.Services.UserPreferences;

namespace Shared.Extensions;

/// <summary>
/// Extension methods for registering shared UI services.
/// Use this in all WebAssembly projects (Client, Operations, Test) to avoid code duplication.
/// </summary>
public static class UIServiceExtensions
{
    /// <summary>
    /// Registers shared UI services including:
    /// - MudBlazor services
    /// - Toast notification service
    /// - Portal context
    /// - Layout service
    /// - User preferences service
    /// - Notification service
    /// </summary>
    public static IServiceCollection AddSharedUI(this IServiceCollection services)
    {
        services.AddMudServices(_snackbar =>
        {
            // Global runtime configuration
            _snackbar.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.TopRight;
            _snackbar.SnackbarConfiguration.PreventDuplicates = true;
            _snackbar.SnackbarConfiguration.NewestOnTop = true;
            //_snackbar.SnackbarConfiguration.ShowCloseIcon = true;
            _snackbar.SnackbarConfiguration.VisibleStateDuration = 4000;
            _snackbar.SnackbarConfiguration.HideTransitionDuration = 200;
            _snackbar.SnackbarConfiguration.ShowTransitionDuration = 200;
        });

        // Toast/Snackbar notification service (wraps ISnackbar)
        services.AddScoped<ToastService>();

        // Error notification service - SINGLETON so events work across scopes
        services.AddSingleton<ErrorNotificationService>();

        services.AddScoped<IPortalContext, PortalContext>();
        services.AddScoped<LayoutService>();
        services.AddScoped<IUserPreferencesService, UserPreferencesService>();
        services.AddScoped<INotificationService, InMemoryNotificationService>();

        return services;
    }
}

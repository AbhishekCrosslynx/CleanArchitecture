using MudBlazor;

namespace Shared.Services;

/// <summary>
/// Global toast/snackbar notification service.
/// Displays messages in MudBlazor snackbar notifications.
/// Can be injected into components and services to show user feedback.
/// </summary>
public class ToastService
{
    private readonly ISnackbar _snackbar;

    public ToastService(ISnackbar snackbar)
    {
        _snackbar = snackbar;
    }

    /// <summary>
    /// Show error message as a MudBlazor snackbar.
    /// Requires manual close (user must click X button).
    /// </summary>
    public void ShowError(string message)
    {
        _snackbar.Add(message, Severity.Error, config =>
        {
            config.RequireInteraction = true; // Must click close button
            config.VisibleStateDuration = int.MaxValue; // Never auto-hide
        });
    }

    /// <summary>
    /// Show success message as a MudBlazor snackbar.
    /// </summary>
    public void ShowSuccess(string message)
    {
        _snackbar.Add(message, Severity.Success, config =>
        {
            config.RequireInteraction = false;
        });
    }

    /// <summary>
    /// Show warning message as a MudBlazor snackbar.
    /// </summary>
    public void ShowWarning(string message)
    {
        _snackbar.Add(message, Severity.Warning, config =>
        {
        });
    }

    /// <summary>
    /// Show info message as a MudBlazor snackbar.
    /// </summary>
    public void ShowInfo(string message)
    {
        _snackbar.Add(message, Severity.Info, config =>
        {
        });
    }
}

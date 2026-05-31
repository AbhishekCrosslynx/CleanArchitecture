namespace Shared.Services;

/// <summary>
/// Centralized error notification service using event-based pattern.
/// The ErrorHandlingHttpMessageHandler raises events when errors occur.
/// UI components (like in MainLayout) subscribe to these events and show toasts.
/// This pattern works because events cross scope boundaries.
/// </summary>
public class ErrorNotificationService
{
    /// <summary>
    /// Event raised when an error occurs that should be shown to the user.
    /// </summary>
#pragma warning disable CA1003 // Action<string> is simpler than EventHandler for this use case
    public event Action<string>? OnError;

    /// <summary>
    /// Event raised when a success message should be shown to the user.
    /// </summary>
    public event Action<string>? OnSuccess;

    /// <summary>
    /// Event raised when a warning should be shown to the user.
    /// </summary>
    public event Action<string>? OnWarning;
#pragma warning restore CA1003

    /// <summary>
    /// Notify subscribers about an error.
    /// This is called from ErrorHandlingHttpMessageHandler.
    /// </summary>
    public void NotifyError(string message)
    {
        OnError?.Invoke(message);
    }

    /// <summary>
    /// Notify subscribers about a success.
    /// </summary>
    public void NotifySuccess(string message)
    {
        OnSuccess?.Invoke(message);
    }

    /// <summary>
    /// Notify subscribers about a warning.
    /// </summary>
    public void NotifyWarning(string message)
    {
        OnWarning?.Invoke(message);
    }
}

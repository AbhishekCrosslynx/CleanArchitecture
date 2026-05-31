using System.Net;
using Microsoft.Extensions.Logging;
using Shared.Services;

namespace Shared.Http;

/// <summary>
/// Global HTTP error handling interceptor.
/// Intercepts ALL HTTP responses and automatically shows error notifications
/// for non-success status codes (4xx, 5xx).
/// 
/// This DelegatingHandler is chained AFTER AuthenticationHttpMessageHandler,
/// so the flow is:
/// 1. AuthenticationHttpMessageHandler adds JWT token
/// 2. Request goes to API
/// 3. ErrorHandlingHttpMessageHandler checks response
/// 4. If error, raises event via ErrorNotificationService
/// 5. MainLayout (or other UI component) listens to event and shows toast
/// 
/// NO service or state container needs manual error handling!
/// </summary>
public class ErrorHandlingHttpMessageHandler : DelegatingHandler
{
    private readonly ErrorNotificationService _notifier;
    private readonly ILogger<ErrorHandlingHttpMessageHandler> _logger;
    private readonly bool _isDevelopment;

    public ErrorHandlingHttpMessageHandler(
        ErrorNotificationService notifier,
        ILogger<ErrorHandlingHttpMessageHandler> logger,
        bool isDevelopment = false)
    {
        _notifier = notifier;
        _logger = logger;
        _isDevelopment = isDevelopment;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogDebug(
                "HTTP Request: {Method} {Url}",
                request.Method,
                request.RequestUri);

            // Execute the request (passes through AuthenticationHttpMessageHandler first)
            HttpResponseMessage response = await base.SendAsync(request, cancellationToken);

            _logger.LogDebug(
                "HTTP Response: {StatusCode} from {Url}",
                (int)response.StatusCode,
                request.RequestUri);

            // Check if response is success (2xx)
            if (!response.IsSuccessStatusCode)
            {
                // Log and show user-friendly error message
                await HandleErrorResponseAsync(request, response, cancellationToken);

                // Still throw so services know the request failed
                // This exception will be caught by the next catch block, but we use a marker
                // to prevent showing the error twice
                throw new HttpRequestException(
                    $"HTTP {(int)response.StatusCode}",
                    null,
                    response.StatusCode);
            }

            // Success! Show success notification for write operations (POST, PUT, PATCH, DELETE)
            // But exclude authentication/navigation endpoints (login, register, logout)
            if (ShouldShowSuccessNotification(request))
            {
                string successMessage = request.Method.Method switch
                {
                    "POST" => "Created successfully",
                    "PUT" => "Updated successfully",
                    "PATCH" => "Updated successfully",
                    "DELETE" => "Deleted successfully",
                    _ => "Operation completed successfully"
                };

                _logger.LogInformation("Notifying success: {Message}", successMessage);
                _notifier.NotifySuccess(successMessage);
            }

            return response;
        }
        catch (HttpRequestException ex) when (ex.StatusCode.HasValue)
        {
            // HTTP error response (4xx, 5xx)
            // Error already shown via HandleErrorResponseAsync
            // Just re-throw without showing again
            throw;
        }
#pragma warning disable S2139 // We're showing error to user and logging it
        catch (HttpRequestException ex)
#pragma warning restore S2139
        {
            // Network-level error (connection refused, DNS failure, etc.)
            // This happens BEFORE we get a response, so HandleErrorResponseAsync was never called
            _logger.LogError(
                ex,
                "Network connection error: {Method} {Url}",
                request.Method,
                request.RequestUri);

            string message = _isDevelopment
                ? $"Cannot connect to server: {ex.Message}"
                : "Cannot connect to server. Please try again later.";

            _logger.LogInformation("Notifying error: {Message}", message);
            _notifier.NotifyError(message);
            throw;
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            // Request timed out (not user-cancelled)
            _logger.LogWarning(
                ex,
                "HTTP Timeout: {Method} {Url}",
                request.Method,
                request.RequestUri);

            _logger.LogInformation("Notifying error: Request timed out");
            _notifier.NotifyError("Request timed out. Please try again.");
            throw new HttpRequestException("Request timed out", ex, HttpStatusCode.RequestTimeout);
        }
        catch (Exception ex)
        {
            // Unexpected errors
            _logger.LogError(
                ex,
                "Unexpected error: {Method} {Url} - {Message}",
                request.Method,
                request.RequestUri,
                ex.Message);

            string message = _isDevelopment
                ? $"Unexpected error: {ex.Message}"
                : "An unexpected error occurred. Please try again.";

            _logger.LogInformation("Notifying error: {Message}", message);
            _notifier.NotifyError(message);
            throw new HttpRequestException(message, ex);
        }
    }

    /// <summary>
    /// Show user-friendly error message based on HTTP status code.
    /// </summary>
    private async Task HandleErrorResponseAsync(
        HttpRequestMessage request,
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        string? errorDetail = null;

        // Try to read error message from response body (if API returns one)
        try
        {
            errorDetail = await response.Content.ReadAsStringAsync(cancellationToken);
            if (string.IsNullOrWhiteSpace(errorDetail) || errorDetail.Length > 200)
            {
                errorDetail = null; // Ignore empty or huge responses
            }
        }
        catch
        {
            // Ignore - use default message
        }

        _logger.LogWarning(
            "HTTP {StatusCode} for {Method} {Url}. Response: {Response}",
            (int)response.StatusCode,
            request.Method,
            request.RequestUri,
            errorDetail ?? "(empty)");

        // Get user-friendly message based on status code
        string message = response.StatusCode switch
        {
            // 4xx Client Errors
            HttpStatusCode.BadRequest => GetMessage(
                devMessage: errorDetail ?? $"Bad Request (400): {request.RequestUri?.PathAndQuery}",
                prodMessage: "Invalid request. Please check your input."),

            HttpStatusCode.Unauthorized => GetMessage(
                devMessage: $"Unauthorized (401): {request.RequestUri?.PathAndQuery}",
                prodMessage: "Please log in to continue."),

            HttpStatusCode.Forbidden => GetMessage(
                devMessage: $"Forbidden (403): {request.RequestUri?.PathAndQuery}",
                prodMessage: "You don't have permission to perform this action."),

            HttpStatusCode.NotFound => GetMessage(
                devMessage: $"Not Found (404): {request.RequestUri?.PathAndQuery}",
                prodMessage: "The requested resource was not found."),

            HttpStatusCode.Conflict => GetMessage(
                devMessage: errorDetail ?? $"Conflict (409): {request.RequestUri?.PathAndQuery}",
                prodMessage: "This operation conflicts with existing data."),

            HttpStatusCode.UnprocessableEntity => GetMessage(
                devMessage: errorDetail ?? $"Validation Failed (422): {request.RequestUri?.PathAndQuery}",
                prodMessage: "Validation failed. Please check your input."),

            // 5xx Server Errors
            HttpStatusCode.InternalServerError => GetMessage(
                devMessage: $"Internal Server Error (500): {request.RequestUri?.PathAndQuery}",
                prodMessage: "Server error. Please try again later."),

            HttpStatusCode.BadGateway => GetMessage(
                devMessage: $"Bad Gateway (502): {request.RequestUri?.PathAndQuery}",
                prodMessage: "Server is temporarily unavailable. Please try again."),

            HttpStatusCode.ServiceUnavailable => GetMessage(
                devMessage: $"Service Unavailable (503): {request.RequestUri?.PathAndQuery}",
                prodMessage: "Service is under maintenance. Please try again later."),

            HttpStatusCode.GatewayTimeout => GetMessage(
                devMessage: $"Gateway Timeout (504): {request.RequestUri?.PathAndQuery}",
                prodMessage: "Server timed out. Please try again."),

            // Default
            _ => GetMessage(
                devMessage: $"HTTP {(int)response.StatusCode}: {request.RequestUri?.PathAndQuery}",
                prodMessage: "Request failed. Please try again.")
        };

        _logger.LogInformation("Notifying error: {Message}", message);
        _notifier.NotifyError(message);
    }

    /// <summary>
    /// Determines if a success notification should be shown for this request.
    /// Excludes authentication/navigation endpoints and read-only operations.
    /// </summary>
    private static bool ShouldShowSuccessNotification(HttpRequestMessage request)
    {
        // Only show for write operations (POST, PUT, PATCH, DELETE)
        if (request.Method == HttpMethod.Get || 
            request.Method == HttpMethod.Head || 
            request.Method == HttpMethod.Options)
        {
            return false;
        }

        string? path = request.RequestUri?.PathAndQuery.ToUpperInvariant();
        if (string.IsNullOrEmpty(path))
        {
            return false;
        }

        // Exclude authentication/session endpoints
        string[] excludedPaths =
        [
            "/LOGIN",
            "/LOGOUT",
            "/REGISTER",
            "/REFRESH",
            "/TOKEN",
            "/AUTHENTICATE",
            "/SIGNIN",
            "/SIGNOUT",
            "/AUTH/",
        ];

        return !excludedPaths.Any(excluded => path.Contains(excluded));
    }

    /// <summary>
    /// Returns development or production message based on environment.
    /// </summary>
    private string GetMessage(string devMessage, string prodMessage)
    {
        return _isDevelopment ? devMessage : prodMessage;
    }
}

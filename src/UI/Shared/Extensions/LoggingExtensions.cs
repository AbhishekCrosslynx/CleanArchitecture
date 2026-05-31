using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Shared.Extensions;

public static class LoggingExtensions
{
    public static IServiceCollection AddSharedLogging(
        this IServiceCollection services,
        ILoggingBuilder logging,
        bool isDevelopment)
    {
        // Don't clear providers - Blazor WASM has console logging by default
        // logging.ClearProviders();

        // Set minimum log level
        logging.SetMinimumLevel(
            isDevelopment
                ? LogLevel.Information  // Changed from Debug - Debug is too verbose
                : LogLevel.Warning);

        // Reduce framework noise
        logging.AddFilter("Microsoft.AspNetCore", LogLevel.Warning);
        logging.AddFilter("Microsoft.Extensions", LogLevel.Warning);
        logging.AddFilter("System.Net.Http", LogLevel.Information); // Changed to Information to see HTTP logs

        // Your application namespaces - show all logs
        logging.AddFilter("Shared", isDevelopment ? LogLevel.Debug : LogLevel.Information);
        logging.AddFilter("Client", isDevelopment ? LogLevel.Debug : LogLevel.Information);
        logging.AddFilter("Operations", isDevelopment ? LogLevel.Debug : LogLevel.Information);
        logging.AddFilter("Test", isDevelopment ? LogLevel.Debug : LogLevel.Information);

        return services;
    }
}

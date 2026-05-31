using Client;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Shared.Authentication;
using Shared.Extensions;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Logging
builder.Services.AddSharedLogging(
    builder.Logging,
    builder.HostEnvironment.IsDevelopment());

// Register services in dependency order
builder.Services.AddCoreServices();

var apiUrl = new Uri(builder.Configuration["ApiBaseUrl"]
    ?? throw new InvalidOperationException("Configuration error: 'ApiBaseUrl' is not set."));
builder.Services.AddSharedAuthentication(apiUrl, builder.HostEnvironment.IsDevelopment());

builder.Services.AddSharedUI();

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

WebAssemblyHost app = builder.Build();

// Initialize authentication before rendering starts
// This ensures token is loaded from localStorage before any components check auth state
CustomAuthenticationStateProvider authProvider = app.Services.GetRequiredService<CustomAuthenticationStateProvider>();
await authProvider.InitializeAsync();

await app.RunAsync();

# Multi-Endpoint HttpClient Architecture Guide

## Question 1: Do We Need Backwards Compatibility?

### Current Status:
**YES, you still need it** - `TodoService.cs` is using direct `HttpClient` injection:

```csharp
public class TodoService
{
    public TodoService(HttpClient httpClient)  // ← Still using direct injection!
    {
        _httpClient = httpClient;
    }
}
```

### Options:

#### Option A: Keep Backwards Compatibility ✅ (Current)
**Pro:** TodoService keeps working  
**Con:** Technical debt

#### Option B: Remove It & Update TodoService ⭐ (Recommended)
**Pro:** Clean architecture, type-safe  
**Con:** Need to update TodoService (5 minutes)

---

## Question 2: How to Handle Multiple API Endpoints?

### Scenario:
You have 3 different API backends:
```
Main API:  https://webapi.dev.localhost:5001/
Demo1 API: https://demo1-api.example.com/
Demo2 API: https://demo2-api.example.com/
```

---

## 🎯 Solution: Multiple Typed HttpClients

### Architecture Pattern:

```
┌─────────────────────────────────────────────────────┐
│                   DI Container                       │
├─────────────────────────────────────────────────────┤
│                                                      │
│  ApiHttpClient        → Main Backend API            │
│  Demo1ApiClient       → Demo1 API                   │
│  Demo2ApiClient       → Demo2 API                   │
│  StaticContentClient  → Local wwwroot files         │
│                                                      │
└─────────────────────────────────────────────────────┘
                        ↓
┌─────────────────────────────────────────────────────┐
│              Service Layer                           │
├─────────────────────────────────────────────────────┤
│                                                      │
│  AuthService         uses ApiHttpClient             │
│  TodoService         uses ApiHttpClient             │
│  Demo1Service        uses Demo1ApiClient            │
│  Demo2Service        uses Demo2ApiClient            │
│  ReportService       uses ApiHttpClient + Demo1     │
│                                                      │
└─────────────────────────────────────────────────────┘
```

---

## 📁 Step-by-Step Implementation

### Step 1: Create Typed Client Classes

```csharp
// src/UI/Shared/Services/ApiHttpClient.cs (Already exists)
public class ApiHttpClient
{
    private readonly HttpClient _httpClient;

    public ApiHttpClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public HttpClient Client => _httpClient;
}

// src/UI/Shared/Services/Demo1ApiClient.cs (NEW)
public class Demo1ApiClient
{
    private readonly HttpClient _httpClient;

    public Demo1ApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public HttpClient Client => _httpClient;
}

// src/UI/Shared/Services/Demo2ApiClient.cs (NEW)
public class Demo2ApiClient
{
    private readonly HttpClient _httpClient;

    public Demo2ApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public HttpClient Client => _httpClient;
}
```

---

### Step 2: Update appsettings.json

```json
{
  "ApiBaseUrl": "https://webapi.dev.localhost:5001/",
  "Demo1ApiUrl": "https://demo1-api.example.com/",
  "Demo2ApiUrl": "https://demo2-api.example.com/"
}
```

---

### Step 3: Register All Clients in Program.cs

```csharp
// src/UI/Client/Program.cs
using Shared.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddCoreServices();

// Get all API URLs from configuration
string mainApiUrl = builder.Configuration["ApiBaseUrl"]!;
string demo1ApiUrl = builder.Configuration["Demo1ApiUrl"]!;
string demo2ApiUrl = builder.Configuration["Demo2ApiUrl"]!;

// Register main API with authentication
builder.Services.AddSharedAuthentication(mainApiUrl);

// Register Demo1 API client
builder.Services.AddHttpClient<Demo1ApiClient>(client =>
{
    client.BaseAddress = new Uri(demo1ApiUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});

// Register Demo2 API client with custom headers
builder.Services.AddHttpClient<Demo2ApiClient>(client =>
{
    client.BaseAddress = new Uri(demo2ApiUrl);
    client.DefaultRequestHeaders.Add("X-Custom-Header", "Demo2");
});

// Static content client
builder.Services.AddHttpClient<AssetsHttpClient>(client =>
{
    client.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress);
});

builder.Services.AddSharedUI();

await builder.Build().RunAsync();
```

---

### Step 4: Use Multiple Clients in Services

#### Example 1: Service Using One Client

```csharp
// src/UI/Shared/Services/Api/Demo1Service.cs
public class Demo1Service
{
    private readonly HttpClient _httpClient;

    public Demo1Service(Demo1ApiClient demo1Client)
    {
        _httpClient = demo1Client.Client;
    }

    public async Task<List<ReportData>> GetReportsAsync()
    {
        // Calls: https://demo1-api.example.com/api/reports
        return await _httpClient.GetFromJsonAsync<List<ReportData>>("/api/reports");
    }
}
```

#### Example 2: Service Using Multiple Clients

```csharp
// src/UI/Shared/Services/Api/AggregateService.cs
public class AggregateService
{
    private readonly HttpClient _mainApi;
    private readonly HttpClient _demo1Api;
    private readonly HttpClient _demo2Api;

    public AggregateService(
        ApiHttpClient mainApi,
        Demo1ApiClient demo1Api,
        Demo2ApiClient demo2Api)
    {
        _mainApi = mainApi.Client;
        _demo1Api = demo1Api.Client;
        _demo2Api = demo2Api.Client;
    }

    public async Task<DashboardData> GetDashboardDataAsync()
    {
        // Call multiple APIs in parallel
        var userTask = _mainApi.GetFromJsonAsync<User>("/api/users/me");
        var reportsTask = _demo1Api.GetFromJsonAsync<List<Report>>("/api/reports");
        var analyticsTask = _demo2Api.GetFromJsonAsync<Analytics>("/api/analytics");

        await Task.WhenAll(userTask, reportsTask, analyticsTask);

        return new DashboardData
        {
            User = userTask.Result,
            Reports = reportsTask.Result,
            Analytics = analyticsTask.Result
        };
    }
}
```

---

### Step 5: Use in Blazor Components

```razor
@page "/dashboard"
@inject ApiHttpClient MainApi
@inject Demo1ApiClient Demo1Api
@inject Demo2ApiClient Demo2Api

<h3>Multi-API Dashboard</h3>

@if (isLoading)
{
    <MudProgressCircular Indeterminate="true" />
}
else
{
    <MudGrid>
        <MudItem xs="12" md="4">
            <MudCard>
                <MudCardHeader>Main API Data</MudCardHeader>
                <MudCardContent>@mainData</MudCardContent>
            </MudCard>
        </MudItem>

        <MudItem xs="12" md="4">
            <MudCard>
                <MudCardHeader>Demo1 API Data</MudCardHeader>
                <MudCardContent>@demo1Data</MudCardContent>
            </MudCard>
        </MudItem>

        <MudItem xs="12" md="4">
            <MudCard>
                <MudCardHeader>Demo2 API Data</MudCardHeader>
                <MudCardContent>@demo2Data</MudCardContent>
            </MudCard>
        </MudItem>
    </MudGrid>
}

@code {
    private bool isLoading = true;
    private string mainData = "";
    private string demo1Data = "";
    private string demo2Data = "";

    protected override async Task OnInitializedAsync()
    {
        // Call all three APIs
        var task1 = MainApi.Client.GetFromJsonAsync<DataResponse>("/api/data");
        var task2 = Demo1Api.Client.GetFromJsonAsync<DataResponse>("/api/data");
        var task3 = Demo2Api.Client.GetFromJsonAsync<DataResponse>("/api/data");

        await Task.WhenAll(task1, task2, task3);

        mainData = task1.Result?.Value ?? "No data";
        demo1Data = task2.Result?.Value ?? "No data";
        demo2Data = task3.Result?.Value ?? "No data";

        isLoading = false;
    }
}
```

---

## 🎨 Advanced: Client Factory Pattern

For even more flexibility, create a factory:

```csharp
public interface IApiClientFactory
{
    HttpClient GetClient(ApiEndpoint endpoint);
}

public enum ApiEndpoint
{
    Main,
    Demo1,
    Demo2
}

public class ApiClientFactory : IApiClientFactory
{
    private readonly ApiHttpClient _mainApi;
    private readonly Demo1ApiClient _demo1Api;
    private readonly Demo2ApiClient _demo2Api;

    public ApiClientFactory(
        ApiHttpClient mainApi,
        Demo1ApiClient demo1Api,
        Demo2ApiClient demo2Api)
    {
        _mainApi = mainApi;
        _demo1Api = demo1Api;
        _demo2Api = demo2Api;
    }

    public HttpClient GetClient(ApiEndpoint endpoint) => endpoint switch
    {
        ApiEndpoint.Main => _mainApi.Client,
        ApiEndpoint.Demo1 => _demo1Api.Client,
        ApiEndpoint.Demo2 => _demo2Api.Client,
        _ => throw new ArgumentException($"Unknown endpoint: {endpoint}")
    };
}

// Usage in service:
public class FlexibleService
{
    private readonly IApiClientFactory _clientFactory;

    public FlexibleService(IApiClientFactory clientFactory)
    {
        _clientFactory = clientFactory;
    }

    public async Task<T> GetDataAsync<T>(ApiEndpoint endpoint, string path)
    {
        var client = _clientFactory.GetClient(endpoint);
        return await client.GetFromJsonAsync<T>(path);
    }
}
```

---

## 📊 Comparison Table

| Approach | Pros | Cons | Use Case |
|----------|------|------|----------|
| **Single Default HttpClient** | Simple | ❌ Only 1 endpoint | Small apps |
| **Named HttpClients** | Multiple endpoints | ❌ String-based, error-prone | Legacy code |
| **Typed HttpClients** ⭐ | Type-safe, clear, scalable | Need wrapper classes | **Recommended** |
| **Client Factory** | Very flexible, dynamic | More complex | Advanced scenarios |

---

## ✅ Recommended Setup for Your Project

### Configuration:
```json
{
  "ApiBaseUrl": "https://webapi.dev.localhost:5001/",
  "Demo1ApiUrl": "https://demo1-api.example.com/",
  "Demo2ApiUrl": "https://demo2-api.example.com/"
}
```

### Registration:
```csharp
// Main API (with auth)
builder.Services.AddSharedAuthentication(builder.Configuration["ApiBaseUrl"]!);

// Demo1 API (no auth)
builder.Services.AddHttpClient<Demo1ApiClient>(client =>
    client.BaseAddress = new Uri(builder.Configuration["Demo1ApiUrl"]!));

// Demo2 API (with custom header)
builder.Services.AddHttpClient<Demo2ApiClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Demo2ApiUrl"]!);
    client.DefaultRequestHeaders.Add("X-API-Key", "your-key");
});

// Static content
builder.Services.AddHttpClient<AssetsHttpClient>(client =>
    client.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress));
```

### Usage:
```csharp
// Inject what you need
public class MyService
{
    public MyService(
        ApiHttpClient mainApi,          // Main backend
        Demo1ApiClient demo1Api,        // Demo1 backend
        Demo2ApiClient demo2Api)        // Demo2 backend
    {
        // Use the ones you need
    }
}
```

---

## 🎓 Summary

### Question 1: Need Backwards Compatibility?
**Answer:** Yes, but only temporarily. Update `TodoService` to use `ApiHttpClient`, then remove it.

### Question 2: Multiple Endpoints?
**Answer:** Use multiple typed HttpClients - one per endpoint. Clean, type-safe, scalable!

**Best Practice:** 
- ✅ One typed client per API endpoint
- ✅ Clear naming (`ApiHttpClient`, `Demo1ApiClient`, etc.)
- ✅ Register in Program.cs
- ✅ Inject only what you need in each service

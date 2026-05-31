# Migration Guide: API Client to Typed HttpClient

## ✅ What Changed

### Before (Direct HttpClient Injection)
```csharp
// Registration
services.AddHttpClient("Api", client => { ... })
    .AddHttpMessageHandler<AuthHandler>();

services.AddScoped<HttpClient>(sp => 
    sp.GetRequiredService<IHttpClientFactory>().CreateClient("Api"));

// Usage in AuthService
public class AuthService
{
    public AuthService(HttpClient httpClient)  // ❌ Generic
    {
        _httpClient = httpClient;
    }
}

// Usage in components
@inject HttpClient Http  // ❌ Which client is this?
```

### After (Typed HttpClient) ⭐
```csharp
// New wrapper class
public class ApiHttpClient
{
    private readonly HttpClient _httpClient;

    public ApiHttpClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public HttpClient Client => _httpClient;
}

// Registration
services.AddHttpClient<ApiHttpClient>(client => { ... })
    .AddHttpMessageHandler<AuthHandler>();

// Backwards compatibility (temporary)
services.AddScoped<HttpClient>(sp => 
    sp.GetRequiredService<ApiHttpClient>().Client);

// Usage in AuthService
public class AuthService
{
    public AuthService(ApiHttpClient apiClient)  // ✅ Type-safe
    {
        _httpClient = apiClient.Client;
    }
}

// Usage in components
@inject ApiHttpClient Api  // ✅ Clear intent
```

---

## 📁 Files Changed

### 1. New File: `src/UI/Shared/Services/ApiHttpClient.cs` ✨
```csharp
namespace Shared.Services;

/// <summary>
/// Typed HttpClient for API calls to the backend server.
/// This client is pre-configured with authentication and error handling.
/// </summary>
public class ApiHttpClient
{
    private readonly HttpClient _httpClient;

    public ApiHttpClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public HttpClient Client => _httpClient;
}
```

### 2. Updated: `src/UI/Shared/Authentication/AuthenticationServiceExtensions.cs`
```diff
- // HTTP client with authentication for API calls
- services.AddHttpClient("Api", client =>
+ // Typed HTTP client for API calls with authentication
+ services.AddHttpClient<Services.ApiHttpClient>(client =>
  {
      client.BaseAddress = new Uri(apiBaseUrl);
  })
  .AddHttpMessageHandler<AuthenticationHttpMessageHandler>()
  .AddHttpMessageHandler<ErrorHandlingHttpMessageHandler>();

- // Default HttpClient for API calls (backwards compatibility)
- services.AddScoped(sp =>
-     sp.GetRequiredService<IHttpClientFactory>()
-         .CreateClient("Api"));
+ // Default HttpClient for backwards compatibility
+ // TODO: Remove after migrating all direct HttpClient injections
+ services.AddScoped<HttpClient>(sp =>
+     sp.GetRequiredService<Services.ApiHttpClient>().Client);
```

### 3. Updated: `src/UI/Shared/Services/Api/AuthService.cs`
```diff
  public class AuthService
  {
      private readonly HttpClient _httpClient;

-     public AuthService(HttpClient httpClient)
+     public AuthService(ApiHttpClient apiClient)
      {
-         _httpClient = httpClient;
+         _httpClient = apiClient.Client;
      }
  }
```

---

## 🎯 Benefits Gained

| Benefit | Before | After |
|---------|--------|-------|
| **Type Safety** | ❌ Generic `HttpClient` | ✅ `ApiHttpClient` type |
| **IntelliSense** | ⚠️ Limited | ✅ Full support |
| **Clear Intent** | ❌ Unclear which client | ✅ Name shows purpose |
| **Extensibility** | ❌ Can't add methods | ✅ Can add helpers |
| **Testability** | ⚠️ Mock generic client | ✅ Mock typed client |
| **Multiple Clients** | ❌ Only 1 default | ✅ Multiple typed clients |

---

## 🔄 Backwards Compatibility

The old approach still works during migration:

```csharp
// This still works (uses backwards compatibility registration)
@inject HttpClient Http
await Http.GetAsync("/api/users");
```

But you should migrate to:

```csharp
// New approach (recommended)
@inject ApiHttpClient Api
await Api.Client.GetAsync("/api/users");
```

---

## 📝 Migration Checklist

For any file using `@inject HttpClient Http`:

1. ✅ Change injection:
   ```diff
   - @inject HttpClient Http
   + @inject ApiHttpClient Api
   ```

2. ✅ Update usage:
   ```diff
   - await Http.GetAsync("/api/users")
   + await Api.Client.GetAsync("/api/users")
   ```

3. ✅ Test the component

---

## 🎓 Summary

**What you gained:**
- ✅ Two typed clients: `ApiHttpClient` and `AssetsHttpClient`
- ✅ Type safety and clear intent
- ✅ Backwards compatibility maintained
- ✅ Future-proof architecture

**Next steps:**
- Gradually migrate `@inject HttpClient` to `@inject ApiHttpClient`
- Eventually remove backwards compatibility registration
- Enjoy cleaner, type-safe code! 🎉

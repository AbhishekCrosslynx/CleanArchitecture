# 🔧 Fix: 401 Unauthorized - Token Not Attached to Todos Endpoint

## 🐛 Problem

The todos endpoint was returning **401 Unauthorized** even after successful login because the JWT token was **not being attached** to HTTP requests.

### Console Behavior
- ✅ Login worked (token stored in localStorage)
- ❌ Todos API call returned 401
- ❌ Authorization header missing from HTTP requests

---

## 🔍 Root Cause

The `TokenCache` service was registered as **`Scoped`** instead of **`Singleton`**:

```csharp
// ❌ WRONG - Creates separate instances per scope
services.AddScoped<ITokenCache, TokenCache>();
```

### Why This Caused 401 Errors

In Blazor WebAssembly, different service scopes can create **separate instances** of scoped services:

```
┌─────────────────────────────────────────────────────────┐
│ Scope 1: AuthenticationStateProvider                   │
│  └─> ITokenCache instance #1                           │
│      └─> _cachedToken = "eyJhbGc..."  ✅ Has token     │
└─────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────┐
│ Scope 2: AuthenticationHttpMessageHandler              │
│  └─> ITokenCache instance #2                           │
│      └─> _cachedToken = null  ❌ No token!             │
└─────────────────────────────────────────────────────────┘
```

**What happened:**
1. User logs in → Token stored in `TokenCache` instance #1
2. HTTP request triggered → Uses `TokenCache` instance #2 (empty!)
3. `GetToken()` returns `null`
4. No Authorization header added
5. API returns 401 Unauthorized

---

## ✅ Solution

Change `TokenCache` registration from **`Scoped`** to **`Singleton`**:

```csharp
// ✅ CORRECT - Single shared instance across entire application
services.AddSingleton<ITokenCache, TokenCache>();
```

### File Changed
**`src/UI/Shared/Authentication/AuthenticationServiceExtensions.cs`**

```diff
  // Authorization core (enables [Authorize] attribute)
  services.AddAuthorizationCore();

- // Token cache (singleton)
- services.AddScoped<ITokenCache, TokenCache>();
+ // Token cache (singleton - shared across all scopes)
+ services.AddSingleton<ITokenCache, TokenCache>();

  // Custom authentication state provider
  services.AddScoped<CustomAuthenticationStateProvider>();
```

---

## 🎯 Why Singleton is Correct

### Authentication Token Cache Requirements

| Requirement | Scoped ❌ | Singleton ✅ |
|------------|-----------|--------------|
| **Single source of truth** | No (multiple instances) | Yes (one instance) |
| **Shared across scopes** | No | Yes |
| **Thread-safe** | Not guaranteed | Yes (uses `SemaphoreSlim`) |
| **Performance** | Slower (multiple instances) | Faster (one instance) |
| **Memory usage** | Higher (duplicate cache) | Lower (single cache) |

### Service Lifetime Best Practices

```csharp
// ✅ Singleton: Shared state, thread-safe cache
services.AddSingleton<ITokenCache, TokenCache>();

// ✅ Scoped: Per-request/per-scope state
services.AddScoped<CustomAuthenticationStateProvider>();
services.AddScoped<TodoState>();

// ✅ Transient: Stateless, created on-demand
services.AddTransient<AuthenticationHttpMessageHandler>();
```

---

## 🧪 Verification

After the fix, the flow works correctly:

```
┌─────────────────────────────────────────────────────────┐
│ Singleton TokenCache (shared everywhere)                │
│  └─> _cachedToken = "eyJhbGc..."  ✅                    │
└─────────────────────────────────────────────────────────┘
		 ↑                           ↑
		 │                           │
		 │                           │
┌────────┴────────┐         ┌────────┴────────┐
│ AuthStateProvider│         │ HTTP Handler    │
│ SetTokenAsync()  │         │ GetToken() ✅   │
└──────────────────┘         └─────────────────┘
									 │
									 ↓
							 Authorization: Bearer eyJhbGc...
									 │
									 ↓
							 ✅ 200 OK - Todos retrieved
```

### Test Steps
1. ✅ Login with valid credentials
2. ✅ Token stored in singleton cache
3. ✅ Navigate to /todos page
4. ✅ HTTP handler reads token from same cache instance
5. ✅ Authorization header attached
6. ✅ API returns 200 OK with todos data

---

## 📚 Related Concepts

### Why Not Scoped for Token Cache?

**Scoped services** are meant for:
- ✅ Per-request state (e.g., `DbContext` in ASP.NET Core)
- ✅ Component-specific state (e.g., `TodoState` for a page)
- ✅ State that should be isolated between different parts of the app

**Singleton services** are meant for:
- ✅ **Shared state** across the entire application
- ✅ **Performance-critical** caching (avoid re-initialization)
- ✅ **Thread-safe** services that coordinate access to shared resources

The `TokenCache` is a **shared, thread-safe, performance-critical cache**, so it must be a **singleton**.

---

## 🚀 Performance Impact

### Before (Scoped)
- ❌ Multiple `TokenCache` instances created
- ❌ Token loaded from localStorage multiple times
- ❌ Memory waste (duplicate cached token)
- ❌ Unpredictable behavior (race conditions possible)

### After (Singleton)
- ✅ Single `TokenCache` instance
- ✅ Token loaded from localStorage **once** at startup
- ✅ Minimal memory footprint
- ✅ Consistent behavior across all HTTP requests

---

## 🎓 Key Takeaways

1. **Token cache must be a singleton** to share state across all HTTP requests
2. **Scoped services create new instances** per scope, which breaks token sharing
3. **Thread-safety is critical** for singleton services (already implemented via `SemaphoreSlim`)
4. **Service lifetime matters** - choose based on state sharing requirements

---

## ✅ Status

**Fixed:** Token now correctly attached to all API requests after login.

**Build Status:** ✅ Successful

**Test Coverage:** Manual verification - all todos API calls now include `Authorization: Bearer <token>` header.

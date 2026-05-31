# Toast/Snackbar Not Showing - Solution

## Problem

When HTTP errors occur (like 404, 401), the snackbar/toast isn't showing even though the global `ErrorHandlingHttpMessageHandler` is configured.

## Root Causes

### 1. **Scope Issue** (FIXED ✅)
- `ISnackbar` from MudBlazor is scoped to the Blazor component tree
- `DelegatingHandler` runs in HttpClient pipeline (different scope)
- Creating a new scope with `CreateScope()` doesn't share the same `ISnackbar`

**Solution:** Use event-based pattern
- `ErrorHandlingHttpMessageHandler` raises events via `ErrorNotificationService` (singleton)
- `MainLayout` subscribes to events and shows toasts using its scoped `ISnackbar`
- Events work across scope boundaries ✅

### 2. **Component Catching Exceptions** (YOUR CURRENT ISSUE ⚠️)
- Components like `LoginFormFluent` catch HTTP exceptions locally
- They show their own error messages (MudAlert)
- The global handler ALSO shows a snackbar
- Result: Double error messages OR snackbar being hidden

## Current Architecture

```
HTTP Request Flow:
┌─────────────────────────────────────────────────────────────┐
│ 1. Component calls AuthService.LoginAsync()                 │
│    ↓                                                         │
│ 2. AuthService uses HttpClient                              │
│    ↓                                                         │
│ 3. AuthenticationHttpMessageHandler adds JWT token          │
│    ↓                                                         │
│ 4. Request sent to API                                      │
│    ↓                                                         │
│ 5. API returns 401/404/500                                  │
│    ↓                                                         │
│ 6. ErrorHandlingHttpMessageHandler:                         │
│    - Logs the error                                         │
│    - Raises ErrorNotificationService.OnError event          │
│    - Throws HttpRequestException                            │
│    ↓                                                         │
│ 7. MainLayout.ShowError() subscribes to event:             │
│    - Receives error message                                 │
│    - Calls ToastService.ShowError()                        │
│    - Shows MudSnackbar 🎯                                   │
│    ↓                                                         │
│ 8. Component's catch block:                                 │
│    - Catches the exception                                  │
│    - Sets errorMessage = "..."                             │
│    - Shows MudAlert ⚠️                                      │
│    ↓                                                         │
│ Result: Both snackbar AND alert shown!                      │
└─────────────────────────────────────────────────────────────┘
```

## Solutions

### Option 1: ✅ Remove Local Error Handling (Recommended)

Let the global handler show ALL errors via snackbar.

**Before:**
```csharp
try
{
	string token = await AuthService.LoginAsync(loginRequest);
	await AuthStateProvider.MarkUserAsAuthenticatedAsync(token);
	Navigation.NavigateTo("/dashboard");
}
catch (AuthenticationException ex)
{
	Logger.LogWarning(ex, "Login failed");
	errorMessage = "Invalid email or password.";  // ❌ Duplicate error
}
catch (Exception ex)
{
	Logger.LogError(ex, "Unexpected error");
	errorMessage = "Unexpected error.";  // ❌ Duplicate error
}
finally
{
	isLoading = false;
}
```

**After:**
```csharp
try
{
	string token = await AuthService.LoginAsync(loginRequest);
	await AuthStateProvider.MarkUserAsAuthenticatedAsync(token);
	Navigation.NavigateTo("/dashboard");
}
finally
{
	isLoading = false;  // Always stop loading, even on error
}

// ✅ Global handler shows snackbar automatically!
// ✅ No duplicate error messages
```

Remove the `MudAlert` and `errorMessage` from the component entirely.

---

### Option 2: Keep Local Error Handling (Disable Global)

Show errors only in the component, not via snackbar.

**Configure specific services to NOT show global errors:**

```csharp
// In AuthService.cs
public async Task<string> LoginAsync(LoginUserRequest request)
{
	try
	{
		HttpResponseMessage response = await _httpClient.PostAsJsonAsync(AuthRoutes.Login, request);
		response.EnsureSuccessStatusCode();  // Throw if error
		string token = await response.Content.ReadAsStringAsync();
		return token.Trim('"');
	}
	catch (HttpRequestException ex)
	{
		// Re-throw as AuthenticationException so component can catch it
		throw new AuthenticationException("Login failed", ex);
	}
}
```

**In component:**
```csharp
catch (AuthenticationException ex)
{
	// Show error in component, global handler won't interfere
	errorMessage = "Invalid email or password.";
}
```

**Problem:** Global handler already showed snackbar before exception reaches component.

---

### Option 3: 🎯 Hybrid Approach (Best)

- Global handler shows snackbar for ALL HTTP errors
- Component catches exceptions to stop loading spinner
- Remove duplicate error display from component

**Component code:**
```csharp
isLoading = true;

try
{
	var loginRequest = new LoginUserRequest(loginModel.Email, loginModel.Password);
	string token = await AuthService.LoginAsync(loginRequest);
	await AuthStateProvider.MarkUserAsAuthenticatedAsync(token);

	loginModel = new LoginModel();

	string redirectUrl = GetPostLoginRedirectUrl();
	Navigation.NavigateTo(redirectUrl);
}
catch (HttpRequestException)
{
	// Error already shown by global handler via snackbar
	// Just stop loading
}
finally
{
	isLoading = false;
}
```

**Remove from markup:**
```razor
<!-- ❌ REMOVE THIS -->
@if (!string.IsNullOrEmpty(errorMessage))
{
	<MudAlert Severity="MudSeverity.Error" Class="mb-4">
		@errorMessage
	</MudAlert>
}
```

---

## Why Snackbar Might Not Show

### 1. Snackbar Not Configured
Check `MainLayout.razor`:
```razor
<MudSnackbarProvider />
```

### 2. Event Not Subscribed
Check `MainLayout.razor.cs`:
```csharp
protected override void OnInitialized()
{
	ErrorNotifier.OnError += ShowError;  // ✅ Must be present
	base.OnInitialized();
}

private void ShowError(string message)
{
	InvokeAsync(() =>
	{
		ToastService.ShowError(message);  // ✅ Shows snackbar
		StateHasChanged();
	});
}

public void Dispose()
{
	ErrorNotifier.OnError -= ShowError;  // ✅ Unsubscribe
}
```

### 3. ErrorNotificationService Not Registered
Check `UIServiceExtensions.cs`:
```csharp
// Must be SINGLETON (not Scoped)
services.AddSingleton<ErrorNotificationService>();  // ✅
```

### 4. Handler Not Raising Event
Check `ErrorHandlingHttpMessageHandler.cs`:
```csharp
private void ShowError(string message)
{
	_logger.LogInformation("Notifying error: {Message}", message);
	_notifier.NotifyError(message);  // ✅ Raises event
}
```

### 5. Snackbar Hidden Behind UI
Check MudBlazor config in `UIServiceExtensions.cs`:
```csharp
services.AddMudServices(config =>
{
	config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.TopRight;
	config.SnackbarConfiguration.PreventDuplicates = true;
	config.SnackbarConfiguration.NewestOnTop = true;
	config.SnackbarConfiguration.VisibleStateDuration = 5000;  // 5 seconds
	config.SnackbarConfiguration.ShowCloseIcon = true;
});
```

---

## Testing the Fix

### 1. Add Console Logging

**In ErrorHandlingHttpMessageHandler:**
```csharp
private void ShowError(string message)
{
	Console.WriteLine($"[Handler] Showing error: {message}");  // Debug
	_logger.LogInformation("Notifying error: {Message}", message);
	_notifier.NotifyError(message);
}
```

**In MainLayout.razor.cs:**
```csharp
private void ShowError(string message)
{
	Console.WriteLine($"[MainLayout] Received error event: {message}");  // Debug
	InvokeAsync(() =>
	{
		Console.WriteLine($"[MainLayout] Showing toast: {message}");  // Debug
		ToastService.ShowError(message);
		StateHasChanged();
	});
}
```

### 2. Trigger a 404 Error
Navigate to a non-existent API endpoint:
```csharp
await Http.GetAsync("/api/nonexistent");
```

### 3. Check Browser Console
You should see:
```
[Handler] Showing error: The requested resource was not found.
[MainLayout] Received error event: The requested resource was not found.
[MainLayout] Showing toast: The requested resource was not found.
```

### 4. Check Top-Right Corner
Snackbar should appear with error message.

---

## Recommended Fix for LoginFormFluent

```razor
@page "/login-fluent"
@using FluentValidation
@using System.Security.Authentication
@using MudSeverity = MudBlazor.Severity
@using SharedContracts.DTOs.Users.Requests

@inject CustomAuthenticationStateProvider AuthStateProvider
@inject AuthService AuthService
@inject NavigationManager Navigation
@inject ILogger<LoginFormFluent> Logger

<MudPaper Elevation="3" Class="pa-6" Style="max-width: 500px; margin: 0 auto;">
	<AuthorizeView>
		<Authorized Context="authState">
			<!-- ... existing authorized content ... -->
		</Authorized>

		<NotAuthorized>
			<MudText Typo="Typo.h5" Class="mb-4">Login (FluentValidation)</MudText>

			<!-- ❌ REMOVE THIS - global handler shows errors -->
			@* @if (!string.IsNullOrEmpty(errorMessage))
			{
				<MudAlert Severity="MudSeverity.Error" Class="mb-4">
					@errorMessage
				</MudAlert>
			} *@

			<MudForm @ref="form" Model="@loginModel" Validation="@(validator.ValidateValue)" ValidationDelay="0">
				<!-- ... form fields ... -->

				<MudButton ButtonType="ButtonType.Submit"
						   Variant="Variant.Filled"
						   Color="Color.Primary"
						   FullWidth="true"
						   Disabled="@isLoading"
						   OnClick="Login"
						   Class="mb-2">
					@if (isLoading)
					{
						<MudProgressCircular Size="Size.Small" Indeterminate="true" Class="mr-2" />
						<span>Logging in...</span>
					}
					else
					{
						<span>Login</span>
					}
				</MudButton>
			</MudForm>
		</NotAuthorized>
	</AuthorizeView>
</MudPaper>

@code {
	private LoginModel loginModel = new();
	private LoginModelValidator validator = new();
	private MudForm form = null!;
	// private string? errorMessage;  // ❌ REMOVE - not needed
	private bool isLoading;

	[SupplyParameterFromQuery(Name = "returnUrl")]
	public string? ReturnUrl { get; set; }

	private async Task Login()
	{
		await form.ValidateAsync();

		if (!form.IsValid)
		{
			return;
		}

		isLoading = true;

		try
		{
			var loginRequest = new LoginUserRequest(loginModel.Email, loginModel.Password);
			string token = await AuthService.LoginAsync(loginRequest);
			await AuthStateProvider.MarkUserAsAuthenticatedAsync(token);

			loginModel = new LoginModel();

			string redirectUrl = GetPostLoginRedirectUrl();
			Navigation.NavigateTo(redirectUrl);
		}
		catch (HttpRequestException)
		{
			// Error already shown by global ErrorHandlingHttpMessageHandler via snackbar
			// Just log for debugging
			Logger.LogDebug("Login failed - error shown via global handler");
		}
		finally
		{
			isLoading = false;
		}
	}

	// ... rest of code ...
}
```

---

## Summary

✅ **Global error handler** → Shows snackbars for ALL HTTP errors  
✅ **Event-based pattern** → Works across scopes  
✅ **MainLayout subscription** → Displays toasts in UI  
❌ **Component error alerts** → Remove to avoid duplicates  

**Final result:** Clean, consistent error notifications via snackbar for all HTTP errors! 🎉

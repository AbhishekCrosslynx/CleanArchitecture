# Authentication Multi-Tab Sync & Smart Redirects

## ✅ Implemented Solutions

### 1. Multi-Tab Synchronization
**Problem:** Logout in one tab doesn't update other tabs  
**Solution:** JavaScript Storage Event API + Blazor JSInterop

**How it works:**
- When you logout in Tab 1, it removes `authToken` from localStorage
- Browser fires `storage` event to **all other tabs** (not the current one)
- JavaScript module (`authSyncService.js`) catches this event
- Calls back into Blazor via `OnStorageChanged()`
- Blazor updates `AuthenticationState` → all components re-render
- Tab 2 sees user is logged out instantly!

---

### 2. Smart Login Redirects
**Problem:** Login from homepage redirects back to homepage  
**Solution:** Intelligent redirect logic

**Redirect Rules:**
```
User at:           After Login → Redirects to:
─────────────────────────────────────────────────
/                  →  /dashboard
/login             →  /dashboard
/home              →  /dashboard
/register          →  /dashboard
/dashboard         →  /dashboard (stays)
/admin/users       →  /admin/users (returns to page)
/reports/monthly   →  /reports/monthly (returns to page)
```

---

## 🎯 Usage Examples

### Example 1: Simple Login Button (Homepage)
```razor
<!-- On homepage or any public page -->
<LoginButton>
    Log In
</LoginButton>
```
**Result:** After login → redirects to `/dashboard`

---

### Example 2: Login Button with Specific Redirect
```razor
<!-- User wants to access specific page -->
<LoginButton RedirectTo="/reports/monthly" Color="Color.Secondary">
    View Reports (Login Required)
</LoginButton>
```
**Result:** After login → redirects to `/reports/monthly`

---

### Example 3: Protect a Page (Auto-Redirect)
```razor
@page "/dashboard"
@attribute [Authorize]

<h3>Dashboard</h3>
```
**Flow:**
1. Unauthenticated user visits `/dashboard`
2. `<AuthorizeRouteView>` detects no auth
3. `<RedirectToLogin />` redirects to `/login?returnUrl=%2Fdashboard`
4. User logs in
5. Smart redirect sees returnUrl = "/dashboard" (not public page)
6. Redirects back to `/dashboard` ✅

---

### Example 4: Manual Login Link
```razor
<a href="/login?returnUrl=/admin/settings">
    Login to manage settings
</a>
```
**Result:** After login → redirects to `/admin/settings`

---

### Example 5: Show Different UI Based on Auth
```razor
<AuthorizeView>
    <Authorized>
        <MudButton Href="/dashboard">Go to Dashboard</MudButton>
    </Authorized>
    <NotAuthorized>
        <LoginButton Color="Color.Primary">
            Login to Access Dashboard
        </LoginButton>
    </NotAuthorized>
</AuthorizeView>
```

---

## 🧪 Testing Multi-Tab Sync

### Test Scenario 1: Logout Propagation
1. Open Tab 1: `http://localhost:5000/dashboard` (logged in)
2. Open Tab 2: `http://localhost:5000/login` (logged in)
3. In Tab 2: Click "Logout"
4. **Expected:** Tab 1 immediately redirects to login (without refresh!)

### Test Scenario 2: Login Propagation
1. Open Tab 1: `http://localhost:5000/login` (not logged in)
2. Open Tab 2: `http://localhost:5000/dashboard` (shows login redirect)
3. In Tab 1: Login successfully
4. **Expected:** Tab 2 immediately shows dashboard (without refresh!)

### Test Scenario 3: Token Expiration
1. Login and let JWT expire (or manually delete token from DevTools)
2. Try to access protected page
3. **Expected:** Auto-redirects to login, clears expired token

---

## 🔍 How to Debug

### Check JavaScript Console
```javascript
// Should see these messages:
"Auth sync service initialized"
"Auth token changed in another tab: null" // on logout
"Auth token changed in another tab: eyJhbGc..." // on login
```

### Check localStorage
```javascript
// In browser DevTools > Application > Local Storage
localStorage.getItem('authToken') // Should match across tabs
```

### Check Blazor Auth State
```razor
<AuthorizeView>
    <Authorized>
        User: @context.User.Identity?.Name
    </Authorized>
    <NotAuthorized>
        Not logged in
    </NotAuthorized>
</AuthorizeView>
```

---

## ⚙️ Customization

### Change Default Post-Login Page
In `LoginForm.razor`:
```csharp
private string GetPostLoginRedirectUrl()
{
    if (string.IsNullOrWhiteSpace(ReturnUrl))
    {
        return "/dashboard"; // ← Change this to your preferred default
    }
    // ... rest of logic
}
```

### Add More Public Pages
```csharp
string[] publicPages = { 
    "", "login", "register", "home", "index",
    "about", "contact", "pricing" // ← Add more here
};
```

### Disable Smart Redirect (Honor All ReturnUrls)
```csharp
private string GetPostLoginRedirectUrl()
{
    return string.IsNullOrWhiteSpace(ReturnUrl) 
        ? "/dashboard" 
        : Uri.UnescapeDataString(ReturnUrl);
}
```

---

## 🛡️ Security Notes

1. **ReturnUrl Validation:** The current implementation allows any relative URL. For production, consider validating the returnUrl against a whitelist:

```csharp
private bool IsValidReturnUrl(string url)
{
    if (string.IsNullOrWhiteSpace(url)) return false;

    // Must be relative (prevent open redirects)
    if (url.StartsWith("http://") || url.StartsWith("https://")) return false;

    // Must start with /
    if (!url.StartsWith("/")) return false;

    return true;
}
```

2. **JWT Expiration:** Tokens are validated on every page load. Expired tokens are automatically removed.

3. **Multi-Tab Race Condition:** The storage event ensures eventual consistency. All tabs will sync within milliseconds.

---

## 📊 Architecture Diagram

```
┌─────────────┐     ┌─────────────┐
│   Tab 1     │     │   Tab 2     │
│ /dashboard  │     │   /login    │
└──────┬──────┘     └──────┬──────┘
       │                   │
       │  Logout clicked   │
       │         ╔═════════╩═════════╗
       │         ║  localStorage     ║
       │         ║  authToken = null ║
       │         ╚═════════╦═════════╝
       │                   │
       │  ┌────────────────┴──────────┐
       │  │ Browser fires 'storage'   │
       │  │ event to OTHER tabs       │
       │  └────────────────┬──────────┘
       │                   │
       ▼                   ▼
┌──────────────┐    ┌──────────────┐
│ authSync.js  │    │ (current tab │
│ OnStorage    │    │  no event)   │
│ Changed()    │    └──────────────┘
└──────┬───────┘
       │
       ▼
┌────────────────────────────┐
│ CustomAuthStateProvider    │
│ NotifyAuthChanged()        │
└────────────┬───────────────┘
             │
             ▼
   ┌─────────────────────┐
   │ All Components      │
   │ Re-render           │
   │ → Shows login page  │
   └─────────────────────┘
```

---

## 🚀 What's Next?

1. **Token Refresh:** Implement automatic token refresh before expiration
2. **Remember Me:** Store "remember me" preference
3. **Session Timeout Warning:** Show countdown before auto-logout
4. **OAuth Integration:** Add Google/Microsoft login
5. **Role-based Redirects:** Admin users → admin dashboard, regular users → user dashboard


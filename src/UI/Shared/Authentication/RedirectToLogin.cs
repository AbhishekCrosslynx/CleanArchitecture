using Microsoft.AspNetCore.Components;

namespace Shared.Authentication;

/// <summary>
/// Component that redirects unauthenticated users to the login page.
/// Use this in the NotAuthorized section of AuthorizeRouteView.
/// </summary>
public class RedirectToLogin : ComponentBase
{
    [Inject]
    protected NavigationManager Navigation { get; set; } = default!;

    protected override void OnInitialized()
    {
        // Save the URL user was trying to access
        string returnUrl = Navigation.Uri;
        // Redirect to login with return URL
        Navigation.NavigateTo($"/login?returnUrl={Uri.EscapeDataString(returnUrl)}");
    }
}

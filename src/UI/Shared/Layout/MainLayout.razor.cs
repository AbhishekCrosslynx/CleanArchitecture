using Microsoft.AspNetCore.Components;
using MudBlazor;
using Shared.Services;

namespace Shared.Layout;

public partial class MainLayout : LayoutComponentBase, IDisposable
{
    private MudThemeProvider _mudThemeProvider;

    [Inject]
    private LayoutService LayoutService { get; set; }

    [Inject]
    private ErrorNotificationService ErrorNotifier { get; set; } = default!;

    [Inject]
    private ToastService ToastService { get; set; } = default!;


    protected override void OnInitialized()
    {
        LayoutService.MajorUpdateOccurred += OnMajorUpdateOccured;
        ErrorNotifier.OnError += ShowError;
        ErrorNotifier.OnSuccess += ShowSuccess;
        base.OnInitialized();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            bool dark = await _mudThemeProvider.GetSystemDarkModeAsync();

            LayoutService.UpdateDarkModeState(dark);

            await LayoutService.ApplyUserPreferencesAsync();

            await _mudThemeProvider.WatchSystemDarkModeAsync(LayoutService.OnSystemModeChangedAsync);

            StateHasChanged();
        }

        await base.OnAfterRenderAsync(firstRender);
    }

    private void ShowError(string message)
    {
        InvokeAsync(() =>
        {
            ToastService.ShowError(message);
            StateHasChanged();
        });
    }

    private void ShowSuccess(string message)
    {
        InvokeAsync(() =>
        {
            ToastService.ShowSuccess(message);
            StateHasChanged();
        });
    }

    private void OnMajorUpdateOccured(object? sender, EventArgs e) => StateHasChanged();

    public void Dispose()
    {
        LayoutService.MajorUpdateOccurred -= OnMajorUpdateOccured;
        ErrorNotifier.OnError -= ShowError;
        ErrorNotifier.OnSuccess -= ShowSuccess;
    }
}

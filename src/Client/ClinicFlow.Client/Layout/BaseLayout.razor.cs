using Blazored.LocalStorage;
using Clinic.Client.Common;
using Clinic.Client.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Clinic.Shared.Abstractions;
using MudBlazor;
using Clinic.Client.Layout.Themes;

namespace Clinic.Client.Layout;

public partial class BaseLayout
{
    private MudThemeProvider? _mudThemeProvider;

    public bool IsDarkMode { get; set; }

    [Inject] private ThemeService? ThemeService { get; set; }
    [Inject] private ILocalStorageService LocalStorage { get; set; } = default!;
    [Inject] private ISnackbar ToastService { get; set; } = default!;
    [Inject] private IStoreContext StoreContext { get; set; } = default!;
    [Inject] private IJSRuntime JSRuntime { get; set; } = default!;

    protected override async Task OnInitializedAsync()
    {
        if (ThemeService is not null)
        {
            await ThemeService.LoadSettingsAsync();
            ThemeService.OnToggleMode += OnToggleMode;
            ThemeService.OnPaletteChanged += OnPaletteChanged;
            IsDarkMode = ThemeService.IsDarkMode;
        }

        await base.OnInitializedAsync();
    }

    public void OnPaletteChanged(object? sender, EventArgs e)
    {
        StateHasChanged();
    }

    public void OnToggleMode(object? sender, EventArgs e)
    {
        IsDarkMode = ThemeService?.IsDarkMode ?? false;
        StateHasChanged();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            // Dismiss the WASM loading splash screen (no-op if splash doesn't exist)
            await JSRuntime.InvokeVoidAsync("Clinic.removeSplash");

            await LoadTheme();
            StateHasChanged();
        }

        await base.OnAfterRenderAsync(firstRender);
    }

    private async Task LoadTheme()
    {
        if (ThemeService is null || _mudThemeProvider is null) return;

        // 1. Try to load saved dark mode preference from local storage
        var savedDarkMode = await LocalStorage.GetItemAsStringAsync(LocalStorageKeys.IsDarkMode);

        bool isDark;
        if (string.IsNullOrEmpty(savedDarkMode))
        {
            // Default to light mode (white mode in blue)
            isDark = false;
            await ThemeService.SetDarkModeAsync(isDark, saveToStorage: false);
        }
        else
        {
            // Use saved preference
            bool.TryParse(savedDarkMode, out isDark);
            await ThemeService.SetDarkModeAsync(isDark, saveToStorage: true);
        }

        var savedPalette = await LocalStorage.GetItemAsStringAsync(LocalStorageKeys.SelectedPalette);
        if (!string.IsNullOrEmpty(savedPalette) && ColorPalettes.Palettes.ContainsKey(savedPalette))
        {
            await ThemeService.SetPaletteAsync(savedPalette!);
        }

        IsDarkMode = ThemeService.IsDarkMode;
        StateHasChanged();
    }
}

using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.Stores;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace Clinic.Client.Layout.Components;

public partial class StoreSwitcher : ComponentBase
{
    [Inject] private IStoreService StoreService { get; set; } = default!;
    [Inject] private IStoreContext StoreContext { get; set; } = default!;
    [Inject] private NavigationManager Navigation { get; set; } = default!;
    [Inject] private AuthenticationStateProvider AuthenticationStateProvider { get; set; } = default!;

    [Parameter] public EventCallback<bool> OnMultipleStoresChanged { get; set; }

    private List<GetStoreResponse> _stores = [];
    private Guid? _activeStoreId;
    private bool _isAuthenticated;

    protected override async Task OnInitializedAsync()
    {
        var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
        _isAuthenticated = authState.User.Identity?.IsAuthenticated ?? false;

        if (_isAuthenticated)
        {
            try
            {
                _stores = await StoreService.GetMyStoresAsync();
                _activeStoreId = StoreContext.GetStoreId();

                if (_stores.Count == 1)
                {
                    var singleStoreId = _stores.First().Id;
                    if (_activeStoreId != singleStoreId)
                    {
                        StoreContext.SetStoreId(singleStoreId);
                        _activeStoreId = singleStoreId;
                        Navigation.NavigateTo(Navigation.Uri, forceLoad: true);
                    }
                }

                if (OnMultipleStoresChanged.HasDelegate)
                {
                    await OnMultipleStoresChanged.InvokeAsync(_stores.Count > 1);
                }
            }
            catch
            {
                _stores = [];
                if (OnMultipleStoresChanged.HasDelegate)
                {
                    await OnMultipleStoresChanged.InvokeAsync(false);
                }
            }
        }
        else
        {
            if (OnMultipleStoresChanged.HasDelegate)
            {
                await OnMultipleStoresChanged.InvokeAsync(false);
            }
        }

        await base.OnInitializedAsync();
    }

    private void OnStoreChanged(Guid? newStoreId)
    {
        if (_activeStoreId != newStoreId)
        {
            StoreContext.SetStoreId(newStoreId);
            _activeStoreId = newStoreId;
            Navigation.NavigateTo(Navigation.Uri, forceLoad: true);
        }
    }
}

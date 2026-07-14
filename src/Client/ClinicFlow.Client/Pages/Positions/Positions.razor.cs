using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.Positions;
using Clinic.Shared.Routes;
using MudBlazor;

namespace Clinic.Client.Pages.Positions;

public partial class Positions
{
    private List<PositionResponse> _items = [];
    private bool _isLoading = true;

    protected override async Task OnInitializedAsync()
    {
        await LoadDataAsync();
        await base.OnInitializedAsync();
    }

    private async Task LoadDataAsync()
    {
        _isLoading = true;
        await SendRequestAsync<IPositionService, List<PositionResponse>>(
            action: (service, ct) => service.GetAllAsync(ct),
            afterSend: (response) => _items = response,
            onFailure: () => _items = []);
        _isLoading = false;
    }

    private async Task OpenCreateDialog()
    {
        var parameters = new DialogParameters();
        var dialog = await DialogService.ShowAsync<PositionEditor>("سمت جدید", parameters);
        var result = await dialog.Result;
        if (result is { Canceled: false })
            await LoadDataAsync();
    }

    private async Task OpenEditDialog(PositionResponse item)
    {
        var parameters = new DialogParameters { { "PositionId", item.Id } };
        var dialog = await DialogService.ShowAsync<PositionEditor>("ویرایش سمت", parameters);
        var result = await dialog.Result;
        if (result is { Canceled: false })
            await LoadDataAsync();
    }

    private async Task DeleteItem(PositionResponse item)
    {
        var confirm = await DialogService.ShowMessageBox("حذف", "آیا از حذف این سمت مطمئن هستید؟", "بله", "خیر");
        if (confirm == true)
        {
            await SendRequestAsync<IPositionService, PositionResponse>(
                action: (service, ct) => service.GetByIdAsync(item.Id, ct),
                afterSend: async (_) =>
                {
                    await SendRequestAsync<IPositionService, PositionResponse>(
                        action: (service, ct) => service.DeleteAsync(item.Id, ct),
                        afterSend: async (_) => await LoadDataAsync());
                });
        }
    }
}

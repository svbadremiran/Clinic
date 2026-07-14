using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.CashOperations;
using Clinic.Shared.Routes;
using MudBlazor;

namespace Clinic.Client.Pages.CashOperations;

public partial class CashOperations
{
    private List<CashOperationResponse> _items = [];
    private bool _isLoading = true;

    protected override async Task OnInitializedAsync()
    {
        await LoadDataAsync();
        await base.OnInitializedAsync();
    }

    private async Task LoadDataAsync()
    {
        _isLoading = true;
        await SendRequestAsync<ICashOperationService, List<CashOperationResponse>>(
            action: (service, ct) => service.GetAllAsync(ct),
            afterSend: (response) => _items = response,
            onFailure: () => _items = []);
        _isLoading = false;
    }

    private async Task OpenCreateDialog()
    {
        var dialog = await DialogService.ShowAsync<CashOperationEditor>("عملیات جدید");
        var result = await dialog.Result;
        if (result is { Canceled: false })
            await LoadDataAsync();
    }

    private async Task OpenEditDialog(CashOperationResponse item)
    {
        var parameters = new DialogParameters { { "CashOperationId", item.Id } };
        var dialog = await DialogService.ShowAsync<CashOperationEditor>("ویرایش عملیات", parameters);
        var result = await dialog.Result;
        if (result is { Canceled: false })
            await LoadDataAsync();
    }

    private async Task DeleteItem(CashOperationResponse item)
    {
        var confirm = await DialogService.ShowMessageBox("حذف", "آیا از حذف این عملیات مطمئن هستید؟", "بله", "خیر");
        if (confirm == true)
        {
            await SendRequestAsync<ICashOperationService, CashOperationResponse>(
                action: (service, ct) => service.DeleteAsync(item.Id, ct),
                afterSend: async (_) => await LoadDataAsync());
        }
    }
}

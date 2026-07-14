using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.Invoices;
using Clinic.Shared.Routes;
using MudBlazor;

namespace Clinic.Client.Pages.Invoices;

public partial class Invoices
{
    private List<InvoiceResponse> _items = [];
    private bool _isLoading = true;

    protected override async Task OnInitializedAsync()
    {
        await LoadDataAsync();
        await base.OnInitializedAsync();
    }

    private async Task LoadDataAsync()
    {
        _isLoading = true;
        await SendRequestAsync<IInvoiceService, List<InvoiceResponse>>(
            action: (service, ct) => service.GetAllAsync(ct),
            afterSend: (response) => _items = response,
            onFailure: () => _items = []);
        _isLoading = false;
    }

    private async Task OpenCreateDialog()
    {
        var dialog = await DialogService.ShowAsync<InvoiceEditor>("فاکتور جدید");
        var result = await dialog.Result;
        if (result is { Canceled: false })
            await LoadDataAsync();
    }

    private async Task OpenEditDialog(InvoiceResponse item)
    {
        var parameters = new DialogParameters { { "InvoiceId", item.Id } };
        var dialog = await DialogService.ShowAsync<InvoiceEditor>("ویرایش فاکتور", parameters);
        var result = await dialog.Result;
        if (result is { Canceled: false })
            await LoadDataAsync();
    }

    private async Task DeleteItem(InvoiceResponse item)
    {
        var confirm = await DialogService.ShowMessageBox("حذف", "آیا از حذف این فاکتور مطمئن هستید؟", "بله", "خیر");
        if (confirm == true)
        {
            await SendRequestAsync<IInvoiceService, InvoiceResponse>(
                action: (service, ct) => service.DeleteAsync(item.Id, ct),
                afterSend: async (_) => await LoadDataAsync());
        }
    }
}

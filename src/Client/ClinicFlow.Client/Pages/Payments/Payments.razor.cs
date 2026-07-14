using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.Payments;
using Clinic.Shared.Routes;
using MudBlazor;

namespace Clinic.Client.Pages.Payments;

public partial class Payments
{
    private List<PaymentResponse> _items = [];
    private bool _isLoading = true;

    protected override async Task OnInitializedAsync()
    {
        await LoadDataAsync();
        await base.OnInitializedAsync();
    }

    private async Task LoadDataAsync()
    {
        _isLoading = true;
        await SendRequestAsync<IPaymentService, List<PaymentResponse>>(
            action: (service, ct) => service.GetAllAsync(ct),
            afterSend: (response) => _items = response,
            onFailure: () => _items = []);
        _isLoading = false;
    }

    private async Task OpenCreateDialog()
    {
        var dialog = await DialogService.ShowAsync<PaymentEditor>("پرداختی جدید");
        var result = await dialog.Result;
        if (result is { Canceled: false })
            await LoadDataAsync();
    }

    private async Task OpenEditDialog(PaymentResponse item)
    {
        var parameters = new DialogParameters { { "PaymentId", item.Id } };
        var dialog = await DialogService.ShowAsync<PaymentEditor>("ویرایش پرداختی", parameters);
        var result = await dialog.Result;
        if (result is { Canceled: false })
            await LoadDataAsync();
    }

    private async Task DeleteItem(PaymentResponse item)
    {
        var confirm = await DialogService.ShowMessageBox("حذف", "آیا از حذف این پرداختی مطمئن هستید؟", "بله", "خیر");
        if (confirm == true)
        {
            await SendRequestAsync<IPaymentService, PaymentResponse>(
                action: (service, ct) => service.DeleteAsync(item.Id, ct),
                afterSend: async (_) => await LoadDataAsync());
        }
    }
}

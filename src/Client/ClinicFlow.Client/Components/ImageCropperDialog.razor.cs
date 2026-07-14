using Cropper.Blazor.Components;
using Cropper.Blazor.Models;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Clinic.Client.Components;

public partial class ImageCropperDialog : AppComponentBase
{
    [Parameter] public string ImageSrc { get; set; } = string.Empty;
    [Parameter] public decimal? AspectRatio { get; set; } = 1m; // Default aspect ratio (1:1)

    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = default!;

    private CropperComponent? _cropper;
    private Options _options = new();

    protected override void OnInitialized()
    {
        _options = new Options
        {
            AspectRatio = AspectRatio,
            ViewMode = ViewMode.Vm1,
            DragMode = "crop" // Set as string as expected by Cropper.Blazor
        };
        base.OnInitialized();
    }

    private void Cancel() => MudDialog.Cancel();

    private async Task CropAndConfirm()
    {
        if (_cropper == null)
        {
            AddErrorToast("ابزار برش تصویر بارگذاری نشده است.");
            return;
        }

        try
        {
#pragma warning disable CS0618
            var croppedBase64 = await _cropper.GetCroppedCanvasDataURLAsync(new GetCroppedCanvasOptions());
#pragma warning restore CS0618

            if (string.IsNullOrEmpty(croppedBase64))
            {
                AddErrorToast("برش تصویر ناموفق بود.");
                return;
            }

            MudDialog.Close(DialogResult.Ok(croppedBase64));
        }
        catch (Exception ex)
        {
            AddErrorToast("خطا در برش تصویر: " + ex.Message);
        }
    }
}

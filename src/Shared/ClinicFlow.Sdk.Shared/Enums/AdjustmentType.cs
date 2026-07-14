using System.ComponentModel.DataAnnotations;

namespace Clinic.Sdk.Shared.Enums;

public enum AdjustmentType
{
    [Display(Name = "موجودی اولیه")]
    OpeningStock,

    [Display(Name = "ضایعات")]
    Waste,

    [Display(Name = "شکستگی")]
    Breakage,

    [Display(Name = "تاریخ گذشته")]
    Expired,

    [Display(Name = "اصلاح موجودی")]
    InventoryCorrection
}

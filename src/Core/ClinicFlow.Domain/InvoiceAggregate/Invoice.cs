using Clinic.Domain.ActivityAggregate;
using Clinic.Domain.InsuranceAggregate;
using Clinic.Domain.PositionAggregate;
using Clinic.Domain.StaffAggregate;
using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.InvoiceAggregate;

public class Invoice : EntityBase<InvoiceId>
{
    private Invoice() { }

    private Invoice(
        int dayId,
        int insuranceId,
        int referralType,
        string user,
        int quantity,
        decimal materialCost,
        decimal totalCost,
        decimal insuranceDeduction,
        decimal paidAmount,
        DateTime saveTime,
        int groupId,
        int? positionId,
        int? activityGroupId,
        bool isPrinted,
        int discount,
        string? notes,
        int cardNumber,
        decimal cardAmount)
    {
        Id = InvoiceId.CreateOne();
        DayId = dayId;
        InsuranceId = insuranceId;
        ReferralType = referralType;
        User = user;
        Quantity = quantity;
        MaterialCost = materialCost;
        TotalCost = totalCost;
        InsuranceDeduction = insuranceDeduction;
        PaidAmount = paidAmount;
        SaveTime = saveTime;
        GroupId = groupId;
        PositionId = positionId;
        ActivityGroupId = activityGroupId;
        IsPrinted = isPrinted;
        Discount = discount;
        Notes = notes;
        CardNumber = cardNumber;
        CardAmount = cardAmount;
    }

    public static Invoice Create(
        int dayId, int insuranceId, int referralType, string user, int quantity,
        decimal materialCost, decimal totalCost, decimal insuranceDeduction,
        decimal paidAmount, DateTime saveTime, int groupId, int? positionId,
        int? activityGroupId, bool isPrinted, int discount, string? notes,
        int cardNumber, decimal cardAmount)
        => new(dayId, insuranceId, referralType, user, quantity, materialCost, totalCost,
             insuranceDeduction, paidAmount, saveTime, groupId, positionId, activityGroupId,
             isPrinted, discount, notes, cardNumber, cardAmount);

    public int DayId { get; private set; }
    public int InsuranceId { get; private set; }
    public int ReferralType { get; private set; }
    public string User { get; private set; } = string.Empty;
    public int Quantity { get; private set; }
    public decimal MaterialCost { get; private set; }
    public decimal TotalCost { get; private set; }
    public decimal InsuranceDeduction { get; private set; }
    public decimal PaidAmount { get; private set; }
    public DateTime SaveTime { get; private set; }
    public int GroupId { get; private set; }
    public int? PositionId { get; private set; }
    public int? ActivityGroupId { get; private set; }
    public bool IsPrinted { get; private set; }
    public int Discount { get; private set; }
    public string? Notes { get; private set; }
    public int CardNumber { get; private set; }
    public decimal CardAmount { get; private set; }
}
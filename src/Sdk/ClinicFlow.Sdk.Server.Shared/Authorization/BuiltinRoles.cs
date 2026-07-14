namespace Clinic.Sdk.Server.Shared.Authorization;

public static class BuiltinRoles
{
    public static readonly string[] Roles = [Administrators, Owner, Manager, Employee, Customer];

    public const string Administrators = "Administrators";
    public const string Owner = "Owner";
    public const string Manager = "Manager";
    public const string Employee = "Employee";
    public const string Customer = "Customer";
}
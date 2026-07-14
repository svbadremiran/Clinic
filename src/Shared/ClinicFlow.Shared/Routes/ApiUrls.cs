using Clinic.Sdk.Shared.Extensions;

namespace Clinic.Shared.Routes;

public static class ApiUrls
{
    private static string BuildUrl(params string[] segments) => string.Join("/", segments);

    public static class Accounts
    {
        public static string PerformExternalLogin() => BuildUrl(ApiRoutes.Accounts.Base, ApiRoutes.Accounts.PerformExternalLogin);
        public static string Logout(string? returnUrl) =>
            BuildUrl(ApiRoutes.Accounts.Base, ApiRoutes.Accounts.Logout).AppendQueryString(new { returnUrl });
        public static string Login(string? returnUrl) =>
            BuildUrl(ApiRoutes.Accounts.Base, ApiRoutes.Accounts.Login).AppendQueryString(new { returnUrl });
        public static string AuthState() =>
            BuildUrl(ApiRoutes.Accounts.Base, ApiRoutes.Accounts.AuthState);
    }

    public static class UserAccounts
    {
        public static string GetCurrentUser() =>
            BuildUrl(ApiRoutes.UserAccounts.Base, ApiRoutes.UserAccounts.GetCurrentUser);
        public static string UpdateFullName() =>
            BuildUrl(ApiRoutes.UserAccounts.Base, ApiRoutes.UserAccounts.UpdateFullName);
        public static string UpdatePhoneNumber() =>
            BuildUrl(ApiRoutes.UserAccounts.Base, ApiRoutes.UserAccounts.UpdatePhoneNumber);
        public static string SendVerificationToken() =>
            BuildUrl(ApiRoutes.UserAccounts.Base, ApiRoutes.UserAccounts.SendVerificationToken);
        public static string UpdateEmail() =>
            BuildUrl(ApiRoutes.UserAccounts.Base, ApiRoutes.UserAccounts.UpdateEmail);
        public static string UpdatePassword() =>
            BuildUrl(ApiRoutes.UserAccounts.Base, ApiRoutes.UserAccounts.UpdatePassword);
        public static string Get2FaStatus() =>
            BuildUrl(ApiRoutes.UserAccounts.Base, ApiRoutes.UserAccounts.Get2FaStatus);
        public static string ForgetDevice() =>
            BuildUrl(ApiRoutes.UserAccounts.Base, ApiRoutes.UserAccounts.ForgetDevice);
        public static string Disable2Fa() =>
            BuildUrl(ApiRoutes.UserAccounts.Base, ApiRoutes.UserAccounts.Disable2Fa);
        public static string GetAuthenticatorKey() =>
            BuildUrl(ApiRoutes.UserAccounts.Base, ApiRoutes.UserAccounts.GetAuthenticatorKey);
        public static string Enable2Fa() =>
            BuildUrl(ApiRoutes.UserAccounts.Base, ApiRoutes.UserAccounts.Enable2Fa);
        public static string GetExternalProviders() =>
            BuildUrl(ApiRoutes.UserAccounts.Base, ApiRoutes.UserAccounts.GetExternalProviders);
        public static string ExternalLogin(string provider) =>
            BuildUrl(ApiRoutes.UserAccounts.Base, ApiRoutes.UserAccounts.ExternalLogin).AppendQueryString(new { provider });
        public static string GetPasskeys() =>
            BuildUrl(ApiRoutes.UserAccounts.Base, ApiRoutes.UserAccounts.GetPasskeys);
        public static string GetPasskeyCreationOptions() =>
            BuildUrl(ApiRoutes.UserAccounts.Base, ApiRoutes.UserAccounts.GetPasskeyCreationOptions);
        public static string GetPasskeyRequestOptions(string? username) =>
            BuildUrl(ApiRoutes.UserAccounts.Base, ApiRoutes.UserAccounts.GetPasskeyRequestOptions).AppendQueryString(new { username });
        public static string AddPasskey() =>
            BuildUrl(ApiRoutes.UserAccounts.Base, ApiRoutes.UserAccounts.AddPasskey);
        public static string RemovePasskey(string credentialId) =>
            BuildUrl(ApiRoutes.UserAccounts.Base, ApiRoutes.UserAccounts.RemovePasskey)
                .FormatRoute(new { credentialId });
        public static string GetAccountsList(Clinic.Sdk.Server.Shared.Data.RequestFilter filter) =>
            BuildUrl(ApiRoutes.UserAccounts.Base, ApiRoutes.UserAccounts.GetAccountsList)
                .AppendQueryString(filter);
        public static string LockUser(Guid id) =>
            BuildUrl(ApiRoutes.UserAccounts.Base, ApiRoutes.UserAccounts.LockUser)
                .FormatRoute(new { id });
        public static string UnlockUser(Guid id) =>
            BuildUrl(ApiRoutes.UserAccounts.Base, ApiRoutes.UserAccounts.UnlockUser)
                .FormatRoute(new { id });
        public static string CreateAccount() =>
            BuildUrl(ApiRoutes.UserAccounts.Base, ApiRoutes.UserAccounts.CreateAccount);
        public static string UpdateAccount(Guid id) =>
            BuildUrl(ApiRoutes.UserAccounts.Base, ApiRoutes.UserAccounts.UpdateAccount)
                .FormatRoute(new { id });
        public static string DeleteAccount(Guid id) =>
            BuildUrl(ApiRoutes.UserAccounts.Base, ApiRoutes.UserAccounts.DeleteAccount)
                .FormatRoute(new { id });
    }

    public static class Positions
    {
        public static string GetList() => BuildUrl(ApiRoutes.Positions.Base, ApiRoutes.Positions.GetList);
        public static string Get(Guid id) => BuildUrl(ApiRoutes.Positions.Base, ApiRoutes.Positions.Get).FormatRoute(new { id });
        public static string Create() => BuildUrl(ApiRoutes.Positions.Base, ApiRoutes.Positions.Create);
        public static string Update(Guid id) => BuildUrl(ApiRoutes.Positions.Base, ApiRoutes.Positions.Update).FormatRoute(new { id });
        public static string Delete(Guid id) => BuildUrl(ApiRoutes.Positions.Base, ApiRoutes.Positions.Delete).FormatRoute(new { id });
    }

    public static class StaffMembers
    {
        public static string GetList() => BuildUrl(ApiRoutes.Staff.Base, ApiRoutes.Staff.GetList);
        public static string Get(Guid id) => BuildUrl(ApiRoutes.Staff.Base, ApiRoutes.Staff.Get).FormatRoute(new { id });
        public static string Create() => BuildUrl(ApiRoutes.Staff.Base, ApiRoutes.Staff.Create);
        public static string Update(Guid id) => BuildUrl(ApiRoutes.Staff.Base, ApiRoutes.Staff.Update).FormatRoute(new { id });
        public static string Delete(Guid id) => BuildUrl(ApiRoutes.Staff.Base, ApiRoutes.Staff.Delete).FormatRoute(new { id });
    }

    public static class Shifts
    {
        public static string GetList() => BuildUrl(ApiRoutes.Shifts.Base, ApiRoutes.Shifts.GetList);
        public static string Get(Guid id) => BuildUrl(ApiRoutes.Shifts.Base, ApiRoutes.Shifts.Get).FormatRoute(new { id });
        public static string Create() => BuildUrl(ApiRoutes.Shifts.Base, ApiRoutes.Shifts.Create);
        public static string Update(Guid id) => BuildUrl(ApiRoutes.Shifts.Base, ApiRoutes.Shifts.Update).FormatRoute(new { id });
        public static string Delete(Guid id) => BuildUrl(ApiRoutes.Shifts.Base, ApiRoutes.Shifts.Delete).FormatRoute(new { id });
    }

    public static class ActivityGroups
    {
        public static string GetList() => BuildUrl(ApiRoutes.ActivityGroups.Base, ApiRoutes.ActivityGroups.GetList);
        public static string Get(Guid id) => BuildUrl(ApiRoutes.ActivityGroups.Base, ApiRoutes.ActivityGroups.Get).FormatRoute(new { id });
        public static string Create() => BuildUrl(ApiRoutes.ActivityGroups.Base, ApiRoutes.ActivityGroups.Create);
        public static string Update(Guid id) => BuildUrl(ApiRoutes.ActivityGroups.Base, ApiRoutes.ActivityGroups.Update).FormatRoute(new { id });
        public static string Delete(Guid id) => BuildUrl(ApiRoutes.ActivityGroups.Base, ApiRoutes.ActivityGroups.Delete).FormatRoute(new { id });
    }

    public static class Activities
    {
        public static string GetList() => BuildUrl(ApiRoutes.Activities.Base, ApiRoutes.Activities.GetList);
        public static string Get(Guid id) => BuildUrl(ApiRoutes.Activities.Base, ApiRoutes.Activities.Get).FormatRoute(new { id });
        public static string Create() => BuildUrl(ApiRoutes.Activities.Base, ApiRoutes.Activities.Create);
        public static string Update(Guid id) => BuildUrl(ApiRoutes.Activities.Base, ApiRoutes.Activities.Update).FormatRoute(new { id });
        public static string Delete(Guid id) => BuildUrl(ApiRoutes.Activities.Base, ApiRoutes.Activities.Delete).FormatRoute(new { id });
    }

    public static class Insurances
    {
        public static string GetList() => BuildUrl(ApiRoutes.Insurances.Base, ApiRoutes.Insurances.GetList);
        public static string Get(Guid id) => BuildUrl(ApiRoutes.Insurances.Base, ApiRoutes.Insurances.Get).FormatRoute(new { id });
        public static string Create() => BuildUrl(ApiRoutes.Insurances.Base, ApiRoutes.Insurances.Create);
        public static string Update(Guid id) => BuildUrl(ApiRoutes.Insurances.Base, ApiRoutes.Insurances.Update).FormatRoute(new { id });
        public static string Delete(Guid id) => BuildUrl(ApiRoutes.Insurances.Base, ApiRoutes.Insurances.Delete).FormatRoute(new { id });
    }

    public static class Invoices
    {
        public static string GetList() => BuildUrl(ApiRoutes.Invoices.Base, ApiRoutes.Invoices.GetList);
        public static string Get(Guid id) => BuildUrl(ApiRoutes.Invoices.Base, ApiRoutes.Invoices.Get).FormatRoute(new { id });
        public static string Create() => BuildUrl(ApiRoutes.Invoices.Base, ApiRoutes.Invoices.Create);
        public static string Update(Guid id) => BuildUrl(ApiRoutes.Invoices.Base, ApiRoutes.Invoices.Update).FormatRoute(new { id });
        public static string Delete(Guid id) => BuildUrl(ApiRoutes.Invoices.Base, ApiRoutes.Invoices.Delete).FormatRoute(new { id });
    }

    public static class InvoiceDetails
    {
        public static string GetByInvoice(Guid invoiceId) => BuildUrl(ApiRoutes.InvoiceDetails.Base, ApiRoutes.InvoiceDetails.GetByInvoice).FormatRoute(new { invoiceId });
        public static string Create() => BuildUrl(ApiRoutes.InvoiceDetails.Base, ApiRoutes.InvoiceDetails.Create);
        public static string Update(Guid id) => BuildUrl(ApiRoutes.InvoiceDetails.Base, ApiRoutes.InvoiceDetails.Update).FormatRoute(new { id });
        public static string Delete(Guid id) => BuildUrl(ApiRoutes.InvoiceDetails.Base, ApiRoutes.InvoiceDetails.Delete).FormatRoute(new { id });
    }

    public static class Payments
    {
        public static string GetList() => BuildUrl(ApiRoutes.Payments.Base, ApiRoutes.Payments.GetList);
        public static string Get(Guid id) => BuildUrl(ApiRoutes.Payments.Base, ApiRoutes.Payments.Get).FormatRoute(new { id });
        public static string Create() => BuildUrl(ApiRoutes.Payments.Base, ApiRoutes.Payments.Create);
        public static string Update(Guid id) => BuildUrl(ApiRoutes.Payments.Base, ApiRoutes.Payments.Update).FormatRoute(new { id });
        public static string Delete(Guid id) => BuildUrl(ApiRoutes.Payments.Base, ApiRoutes.Payments.Delete).FormatRoute(new { id });
        public static string GetByStaff(Guid staffId) => BuildUrl(ApiRoutes.Payments.Base, ApiRoutes.Payments.GetByStaff).FormatRoute(new { staffId });
    }

    public static class CashOperations
    {
        public static string GetList() => BuildUrl(ApiRoutes.CashOperations.Base, ApiRoutes.CashOperations.GetList);
        public static string Get(Guid id) => BuildUrl(ApiRoutes.CashOperations.Base, ApiRoutes.CashOperations.Get).FormatRoute(new { id });
        public static string Create() => BuildUrl(ApiRoutes.CashOperations.Base, ApiRoutes.CashOperations.Create);
        public static string Update(Guid id) => BuildUrl(ApiRoutes.CashOperations.Base, ApiRoutes.CashOperations.Update).FormatRoute(new { id });
        public static string Delete(Guid id) => BuildUrl(ApiRoutes.CashOperations.Base, ApiRoutes.CashOperations.Delete).FormatRoute(new { id });
    }

    public static class PositionRates
    {
        public static string Get(Guid workId, Guid sematId, Guid shiftId) => BuildUrl(ApiRoutes.PositionRates.Base, ApiRoutes.PositionRates.Get).FormatRoute(new { workId, sematId, shiftId });
        public static string Create() => BuildUrl(ApiRoutes.PositionRates.Base, ApiRoutes.PositionRates.Create);
        public static string Update(Guid workId, Guid sematId, Guid shiftId) => BuildUrl(ApiRoutes.PositionRates.Base, ApiRoutes.PositionRates.Update).FormatRoute(new { workId, sematId, shiftId });
        public static string Delete(Guid workId, Guid sematId, Guid shiftId) => BuildUrl(ApiRoutes.PositionRates.Base, ApiRoutes.PositionRates.Delete).FormatRoute(new { workId, sematId, shiftId });
    }
}

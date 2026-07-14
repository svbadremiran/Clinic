namespace Clinic.Shared.Routes;

public static class ApiRoutes
{
    public class Accounts
    {
        public const string Base = "/api/Account";
        public const string Login = "Login";
        public const string Logout = "Logout";
        public const string PerformExternalLogin = "PerformExternalLogin";
        public const string AuthState = "auth-state";
    }

    public class UserAccounts
    {
        public const string Base = "/api/user-accounts";
        public const string GetCurrentUser = "current-user";
        public const string UpdateFullName = "full-name";
        public const string UpdatePhoneNumber = "phone-number";
        public const string SendVerificationToken = "send-verification-token";
        public const string UpdateEmail = "email";
        public const string UpdatePassword = "password";
        public const string Get2FaStatus = "2fa";
        public const string ForgetDevice = "2fa/forget-device";
        public const string Disable2Fa = "2fa/disable";
        public const string GetAuthenticatorKey = "authenticator-key";
        public const string Enable2Fa = "2fa/enable";
        public const string GetExternalProviders = "external-providers";
        public const string ExternalLogin = "external-login";
        public const string ExternalLoginCallback = "external-login-callback";
        public const string GetPasskeys = "passkeys";
        public const string GetPasskeyCreationOptions = "passkeys/creation-options";
        public const string GetPasskeyRequestOptions = "passkeys/request-options";
        public const string AddPasskey = "passkeys/add";
        public const string RemovePasskey = "passkeys/{credentialId}/remove";
        public const string GetAccountsList = "list";
        public const string LockUser = "{id}/lock-user";
        public const string UnlockUser = "{id}/unlock-user";
        public const string CreateAccount = "user";
        public const string UpdateAccount = "user/{id}";
        public const string DeleteAccount = "user/{id}";
    }

    public class Positions
    {
        public const string Base = "/api/positions";
        public const string Create = "";
        public const string Update = "{id}";
        public const string Delete = "{id}";
        public const string Get = "{id}";
        public const string GetList = "";
    }

    public class Staff
    {
        public const string Base = "/api/staff";
        public const string Create = "";
        public const string Update = "{id}";
        public const string Delete = "{id}";
        public const string Get = "{id}";
        public const string GetList = "";
    }

    public class Shifts
    {
        public const string Base = "/api/shifts";
        public const string Create = "";
        public const string Update = "{id}";
        public const string Delete = "{id}";
        public const string Get = "{id}";
        public const string GetList = "";
    }

    public class ActivityGroups
    {
        public const string Base = "/api/activity-groups";
        public const string Create = "";
        public const string Update = "{id}";
        public const string Delete = "{id}";
        public const string Get = "{id}";
        public const string GetList = "";
    }

    public class Activities
    {
        public const string Base = "/api/activities";
        public const string Create = "";
        public const string Update = "{id}";
        public const string Delete = "{id}";
        public const string Get = "{id}";
        public const string GetList = "";
    }

    public class Insurances
    {
        public const string Base = "/api/insurances";
        public const string Create = "";
        public const string Update = "{id}";
        public const string Delete = "{id}";
        public const string Get = "{id}";
        public const string GetList = "";
    }

    public class Invoices
    {
        public const string Base = "/api/invoices";
        public const string Create = "";
        public const string Update = "{id}";
        public const string Delete = "{id}";
        public const string Get = "{id}";
        public const string GetList = "";
    }

    public class InvoiceDetails
    {
        public const string Base = "/api/invoice-details";
        public const string Create = "";
        public const string Update = "{id}";
        public const string Delete = "{id}";
        public const string Get = "{id}";
        public const string GetByInvoice = "by-invoice/{invoiceId}";
    }

    public class Payments
    {
        public const string Base = "/api/payments";
        public const string Create = "";
        public const string Update = "{id}";
        public const string Delete = "{id}";
        public const string Get = "{id}";
        public const string GetList = "";
        public const string GetByStaff = "staff/{staffId}";
    }

    public class CashOperations
    {
        public const string Base = "/api/cash-operations";
        public const string Create = "";
        public const string Update = "{id}";
        public const string Delete = "{id}";
        public const string Get = "{id}";
        public const string GetList = "";
    }

    public class PositionRates
    {
        public const string Base = "/api/position-rates";
        public const string Create = "";
        public const string Update = "{workId}/{sematId}/{shiftId}";
        public const string Delete = "{workId}/{sematId}/{shiftId}";
        public const string Get = "{workId}/{sematId}/{shiftId}";
    }

    public class Health
    {
        public const string Base = "/health";
    }
}

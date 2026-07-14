namespace Clinic.Shared.Routes;

public static class ClientRoutes
{
    public static class General
    {
        public const string NotFound = "/not-found";
    }

    public static class Home
    {
        public const string Index = "/";
    }

    public static class Accounts
    {
        public const string Prefix = "/Account";
        public const string AccessDenied = $"{Prefix}/AccessDenied";
        public const string ExternalLogin = $"{Prefix}/ExternalLogin";
        public const string Login = $"{Prefix}/Login";
        public const string Lockout = $"{Prefix}/Lockout";
        public const string ForgotPassword = $"{Prefix}/ForgotPassword";
    }

    public static class UserAccounts
    {
        private const string Prefix = "user-accounts";
        public const string Index = $"{Prefix}";
        public const string ExternalLogins = $"{Prefix}/external-logins";
        public const string Passkeys = $"{Prefix}/passkeys";
        public const string EnableAuthenticator = $"{Prefix}/enable-authenticator";
        public const string GenerateRecoveryCodes = $"{Prefix}/generate-recovery-codes";
        public const string ResetAuthenticator = $"{Prefix}/reset-authenticator";
        public const string TwoFactorAuthentication = $"{Prefix}/two-factor-authentication";
        public const string AccountsList = $"{Prefix}/list";
    }

    public static class Positions
    {
        public const string Index = "/positions";
    }

    public static class Staff
    {
        public const string Index = "/staff";
    }

    public static class Shifts
    {
        public const string Index = "/shifts";
    }

    public static class ActivityGroups
    {
        public const string Index = "/activity-groups";
    }

    public static class Activities
    {
        public const string Index = "/activities";
    }

    public static class Insurances
    {
        public const string Index = "/insurances";
    }

    public static class Invoices
    {
        public const string Index = "/invoices";
    }

    public static class Payments
    {
        public const string Index = "/payments";
    }

    public static class CashOperations
    {
        public const string Index = "/cash-operations";
    }
}

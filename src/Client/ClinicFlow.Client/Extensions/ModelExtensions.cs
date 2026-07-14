using Clinic.Sdk.Server.Shared.Authorization;
using Clinic.Sdk.Server.Shared.Extensions;
using System.Linq.Expressions;

namespace Clinic.Client.Extensions;

public static class ModelExtensions
{
    public static string GetDisplayName<TProperty>(this object model, Expression<Func<TProperty>> expression)
    {
        return expression.GetDisplayName();
    }

    extension(string roleName)
    {
        public string GetRoleName()
        {
            return roleName switch
            {
                BuiltinRoles.Administrators => "مدیر سیستم",
                BuiltinRoles.Owner => "مالک فروشگاه",
                BuiltinRoles.Manager => "مدیر فروشگاه",
                BuiltinRoles.Employee => "کارمند فروشگاه",
                BuiltinRoles.Customer => "دامدار / مشتری",
                _ => roleName
            };
        }

        public string GetInitialsWithPeriods()
        {
            if (string.IsNullOrWhiteSpace(roleName))
                return string.Empty;

            var parts = roleName.Trim().Split([' ', '\t'], StringSplitOptions.RemoveEmptyEntries);
            var initials = parts.Select(p => p[0]);
            return string.Join(".", initials);
        }
    }
}

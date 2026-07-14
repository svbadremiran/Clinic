using Clinic.Sdk.Server.Shared.Authorization;

namespace Clinic.Shared.Authorization;

public class AppPolicyProvider : IApplicationPolicyProvider
{
    public string Category => "Clinic";
    public IEnumerable<PolicyDefinition> GetPolicies()
    {
        yield return PolicyDefinition.Build(AppPolicies.Tests.View, "دسترسی مشاهده تست");
    }
}
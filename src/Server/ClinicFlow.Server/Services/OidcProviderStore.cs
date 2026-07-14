using Clinic.Server.Common;
using Clinic.Sdk.Shared.Attributes;
using Microsoft.Extensions.Options;

namespace Clinic.Server.Services;

[SingletonService]
internal sealed class OidcProviderStore(IOptions<List<OidcDescriptor>> options)
{
    public IReadOnlyList<OidcDescriptor> GetAll() => options.Value;
}

using Clinic.Sdk.Server.Shared.Exceptions;

namespace Clinic.Sdk.Server.Application.Exceptions;

public class UnauthorizedException(string message) : ApplicationOperationException(message)
{
    public UnauthorizedException() : this("Unauthorized.")
    {
        
    }
}


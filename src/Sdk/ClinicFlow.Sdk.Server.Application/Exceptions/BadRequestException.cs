using Clinic.Sdk.Server.Shared.Exceptions;

namespace Clinic.Sdk.Server.Application.Exceptions;

public class BadRequestException(string message) : ApplicationOperationException(message)
{
    public BadRequestException() : this("Bad request.")
    {

    }
}


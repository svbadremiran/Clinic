namespace Clinic.Sdk.Server.Shared.Exceptions;

public class NotFoundException(string message) : ApplicationOperationException(message)
{
    public NotFoundException() : this("Not found.")
    {
        
    }
}

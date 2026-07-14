using System.Collections.Generic;

namespace Clinic.Sdk.Shared.Exceptions;

internal class ValidationProblemDetails
{
    public Dictionary<string, string[]> Errors { get; set; } = new();
}

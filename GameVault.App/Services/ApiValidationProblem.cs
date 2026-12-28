using System;
using System.Collections.Generic;
using System.Text;

namespace GameVault.App.Services
{
    /// <summary>
    /// The part of a 400 response (ProblemDetails) that the app needs. The keys of Errors are the error codes.
    /// </summary>
    public record ApiValidationProblem(Dictionary<string, string[]>? Errors);
    
}

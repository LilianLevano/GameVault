using System;
using System.Collections.Generic;
using System.Text;

namespace GameVault.App.Services
{
    /// <summary>
    /// The part of an error response that tells two errors with the same status code apart
    /// </summary>
    public record ApiProblem(string? Title);
}

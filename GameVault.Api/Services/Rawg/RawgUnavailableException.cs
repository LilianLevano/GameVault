namespace GameVault.Api.Services.Rawg
{
    /// <summary>
    /// Thrown when RAWG cannot answer
    /// The Controller turns it into a 503 ProblemDetails
    /// </summary>
    public class RawgUnavailableException(Exception? innerException = null) : Exception("Rawg is unavailable", innerException)
    {
    }
}

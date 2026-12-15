namespace GameVault.Models;

/// <summary>
/// Response of the API health-check endpoint, used to verify app-to-API communication.
/// </summary>
public record PingResponse(string Message, DateTime ServerTime);
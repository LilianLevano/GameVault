namespace GameVault.Models
{
    /// <summary>
    /// Token returned after a succesfull login, to be sent in the Authorization Header.
    /// </summary>
    public record AuthResponse(string Token, DateTime ExpiredAt);
}

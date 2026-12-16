using System.ComponentModel.DataAnnotations;


namespace GameVault.Models
{
    /// <summary>
    /// Credentials sent by the app to log in.
    /// </summary>
    public record LoginRequest(
        [Required, EmailAddress] string Email,
        [Required] string Password);
}

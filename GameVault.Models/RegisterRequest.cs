using System.ComponentModel.DataAnnotations;


namespace GameVault.Models
{
    /// <summary>
    /// Data sent by the app to create an account.
    /// </summary>
    public record RegisterRequest(
        [Required, MaxLength(100)] string FirstName,
        [Required, MaxLength(100)] string LastName,
        [Required, EmailAddress, MaxLength(256)] string Email,
        [Required] string Password);
}

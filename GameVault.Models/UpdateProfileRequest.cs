using System.ComponentModel.DataAnnotations;

namespace GameVault.Models
{
    /// <summary>
    /// Data sent by the app to change the profile of the logged-in user
    /// The email is also the suer name used to log in
    /// </summary>
    public record UpdateProfileRequest(
       [Required, MaxLength(100)] string FirstName,
       [Required, MaxLength(100)] string LastName,
       [Required, EmailAddress, MaxLength(256)] string Email);

}

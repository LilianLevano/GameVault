using System.ComponentModel.DataAnnotations;

namespace GameVault.Models
{
    /// <summary>
    /// Data sent by the app to change the password of the logged-in user.
    /// </summary>
    public record ChangePasswordRequest(
        [Required] string CurrentPassword,
        [Required] string NewPassword);
}
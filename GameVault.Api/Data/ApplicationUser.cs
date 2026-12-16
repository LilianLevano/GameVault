using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace GameVault.Api.Data
{
    /// <summary>
    /// Application user managed by ASP .NET Core Identity, extended with profile data.
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        [MaxLength(100)]
        public required string FirstName { get; set; }

        [MaxLength(100)]
        public required string LastName { get; set; }
    }
}

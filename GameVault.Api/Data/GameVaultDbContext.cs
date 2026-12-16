using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GameVault.Api.Data
{
    /// <summary>
    /// EF Core database context, including the ASP .NET Core Identity tables.
    /// </summary>
    public class GameVaultDbContext(DbContextOptions<GameVaultDbContext> options)
        : IdentityDbContext<ApplicationUser>(options)
    {
    }
}

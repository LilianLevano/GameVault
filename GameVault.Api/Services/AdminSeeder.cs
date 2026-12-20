using GameVault.Api.Data;
using GameVault.Api.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace GameVault.Api.Services
{
    /// <summary>
    /// Creates the Admin role and the first admin account at startup, if they do not exist yet.
    /// </summary>
    public class AdminSeeder(
        RoleManager<IdentityRole> roleManager,
        UserManager<ApplicationUser> userManager,
        IOptions<AdminSeedOptions> adminOptions,
        ILogger<AdminSeeder> logger)
    {
        private readonly AdminSeedOptions _admin = adminOptions.Value;

        public async Task SeedAsync()
        {
            if (!await roleManager.RoleExistsAsync(AppRoles.Admin))
            {
                await roleManager.CreateAsync(new IdentityRole(AppRoles.Admin));
                logger.LogInformation("Role {Role} created", AppRoles.Admin);
            }

            // Without an email and a password in the configuration, no admin account is created
            if (string.IsNullOrWhiteSpace(_admin.Email) || string.IsNullOrWhiteSpace(_admin.Password))
            {
                logger.LogWarning("AdminSeed:Email or AdminSeed:Password is missing, no admin account created");
                return;
            }

            // The admin account was already created on a previous start
            if (await userManager.FindByEmailAsync(_admin.Email) is not null)
            {
                return;
            }

            var admin = new ApplicationUser
            {
                UserName = _admin.Email,
                Email = _admin.Email,
                FirstName = _admin.FirstName,
                LastName = _admin.LastName
            };

            var result = await userManager.CreateAsync(admin, _admin.Password);

            if (!result.Succeeded)
            {
                // For example a password that does not follow the password rules
                foreach (var error in result.Errors)
                {
                    logger.LogError("Admin account not created: {Error}", error.Description);
                }

                return;
            }

            await userManager.AddToRoleAsync(admin, AppRoles.Admin);
            logger.LogInformation("Admin account {Email} created with role {Role}", admin.Email, AppRoles.Admin);
        }
    }
}
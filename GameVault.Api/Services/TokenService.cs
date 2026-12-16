using System.Security.Claims;
using GameVault.Api.Data;
using GameVault.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace GameVault.Api.Services
{

    /// <summary>
    /// Created the signed JWT returned to the app after a succesful login.
    /// </summary>
    public class TokenService(IConfiguration configuration, UserManager<ApplicationUser> userManager)
    {
        public async Task<AuthResponse> CreateTokenAsync(ApplicationUser user)
        {
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id),
                new(JwtRegisteredClaimNames.Email, user.Email!),
                new(JwtRegisteredClaimNames.GivenName, user.FirstName),
                new(JwtRegisteredClaimNames.FamilyName, user.LastName),

            };

            var roles = await userManager.GetRolesAsync(user);
            claims.AddRange(roles.Select(role => new Claim("role", role)));

            var key = new SymmetricSecurityKey(Convert.FromBase64String(configuration["Jwt:Key"]!));

            var expiresAt = DateTime.UtcNow.AddHours(configuration.GetValue<double>("Jwt:ExpirationHours"));

            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Issuer = configuration["Jwt:Issuer"],
                Audience = configuration["Jwt:Audience"],
                Expires = expiresAt,
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            };

            return new AuthResponse(new JsonWebTokenHandler().CreateToken(descriptor), expiresAt);
        }
    }
}

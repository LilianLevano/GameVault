using System.Security.Claims;
using GameVault.Api.Data;
using GameVault.Api.Options;
using GameVault.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace GameVault.Api.Services
{
    /// <summary>
    /// Creates the signed JWT returned to the app after a successful login. 
    /// </summary>

    public class TokenService(IOptions<JwtOptions> jwtOptions, UserManager<ApplicationUser> userManager)
    {
        private readonly JwtOptions _jwt = jwtOptions.Value;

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

            var key = new SymmetricSecurityKey(Convert.FromBase64String(_jwt.Key));

            var expiresAt = DateTime.UtcNow.AddHours(_jwt.ExpirationHours);

            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Issuer = _jwt.Issuer,
                Audience = _jwt.Audience,
                Expires = expiresAt,
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            };

            return new AuthResponse(new JsonWebTokenHandler().CreateToken(descriptor), expiresAt);
        }

    }
}
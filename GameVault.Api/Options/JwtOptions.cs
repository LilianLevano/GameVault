using System.ComponentModel.DataAnnotations;

namespace GameVault.Api.Options
{
    /// <summary>
    /// JWT settings, bound from the "Jwt" configuration section.
    /// The key comes from user-secrets, never from appsettings.json
    /// </summary>
    public class JwtOptions
    {
        public const string SectionName = "Jwt";

        // Base64 string of at least 32 bytes, min. for HS256
        [Required, MinLength(44)]
        public string Key { get; set; } = string.Empty;

        [Required]
        public string Issuer { get; set; } = string.Empty;

        [Required]
        public string Audience { get; set; } = string.Empty;

        [Range(1, 24)]
        public int ExpirationHours { get; set; }
    }
}

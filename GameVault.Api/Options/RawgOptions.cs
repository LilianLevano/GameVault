using System.ComponentModel.DataAnnotations;

namespace GameVault.Api.Options
{
    /// <summary>
    /// RAWG API settings, bound from the "Rawg" configuration section.
    /// The API key comes from user-secrets
    /// </summary>
    public class RawgOptions
    {
        public const string SectionName = "Rawg";

        // Must end with "/" so that relative paths are added after "/api/"
        [Required, Url]
        public string BaseUrl { get; set; } = string.Empty;

        [Required]
        public string ApiKey { get; set; } = string.Empty;

        // How long a game stays fresh in the Games table before it is fetched again from RAWG
        [Range(1, 365)]
        public int CacheDays { get; set; }
    }
}

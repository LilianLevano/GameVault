namespace GameVault.Api.Options
{
    /// <summary>
    /// First admin account created at startup, bound from "AdminSeed" configuration section
    /// The password comes from user-secrets, never from appsettings
    /// </summary>
    public class AdminSeedOptions
    {
        public const string SectionName = "AdminSeed";

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;
    }
}

namespace GameVault.Api.Options
{
    /// <summary>
    /// Demo account created at startup, bound from "DemoSeed" configuration section
    /// The password comes from user-secrets, never from appsettings
    /// </summary>
    public class DemoSeedOptions
    {
        public const string SectionName = "DemoSeed";

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;
    }
}
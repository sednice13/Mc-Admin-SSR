namespace SSR_Admin.Configuration;

public class AdminBootstrapOptions
{
    public const string SectionName = "AdminBootstrap";

    public string Username { get; set; } = "admin";
    public string Email { get; set; } = "admin@example.com";
    public string Password { get; set; } = "admin123456789abc";
}

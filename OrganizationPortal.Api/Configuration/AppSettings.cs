namespace OrganizationPortal.Api.Configuration;

public class AppSettings
{
    public string SecretKey { get; set; } = string.Empty;
    public int JwtExpiryMinutes { get; set; } = 60;
}

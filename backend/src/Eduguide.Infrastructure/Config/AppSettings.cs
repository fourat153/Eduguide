namespace Eduguide.Infrastructure.Config;

/// <summary>Strongly-typed equivalent of app/config.py's Settings — bound from appsettings.json.</summary>
public class AppSettings
{
    public const string SectionName = "App";

    public string AppName { get; set; } = "Eduguide";
    public string Environment { get; set; } = "development";
    public bool Debug { get; set; } = true;

    public string DatabaseUrl { get; set; } = null!;

    public string CorsOrigins { get; set; } = "http://localhost:3000";

    /// <summary>URL of the frontend, used to build links inside transactional emails.</summary>
    public string FrontendUrl { get; set; } = "http://localhost:3000";

    // JWT / authentication
    public string SecretKey { get; set; } = "change-me-in-production";
    public string Algorithm { get; set; } = "HS256";
    public int AccessTokenExpireMinutes { get; set; } = 60 * 24;

    /// <summary>How long (in hours) an email confirmation code stays valid.</summary>
    public int ConfirmationCodeExpireHours { get; set; } = 24;

    // Email / SMTP. When MailUsername is empty the email service becomes a no-op
    // (it logs the message instead of sending it) so local dev never crashes.
    public string MailUsername { get; set; } = "";
    public string MailPassword { get; set; } = "";
    public string MailFrom { get; set; } = "no-reply@eduguide.app";
    public string MailFromName { get; set; } = "Eduguide";
    public string MailServer { get; set; } = "smtp.gmail.com";
    public int MailPort { get; set; } = 587;
    public bool MailStartTls { get; set; } = true;
    public bool MailSslTls { get; set; } = false;

    public string[] CorsOriginsList =>
        CorsOrigins.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    public bool MailEnabled => !string.IsNullOrEmpty(MailUsername) && !string.IsNullOrEmpty(MailPassword);
}

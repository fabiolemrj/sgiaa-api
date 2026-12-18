namespace SGIAA.Application.Options;

public class EmailApiOptions
{
    public const string SectionName = "EmailApi";

    public string Provider { get; set; } = "Smtp";
    public string ApiKey { get; set; } = string.Empty;
    public string From { get; set; } = string.Empty;
    public string FromName { get; set; } = "SGIAA";
    public int TimeoutSeconds { get; set; } = 30;
}

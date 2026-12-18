using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SGIAA.Application.Options;

namespace SGIAA.Infrastructure.Comunicacao;

public class ResendEmailSender : HttpEmailSenderBase
{
    private const string Endpoint = "https://api.resend.com/emails";

    public ResendEmailSender(
        HttpClient httpClient,
        IOptions<EmailApiOptions> apiOptions,
        IOptions<EmailOptions> smtpOptions,
        ILogger<ResendEmailSender> logger)
        : base(httpClient, apiOptions, smtpOptions, logger)
    {
    }

    protected override string NomeProvedor => "Resend";
    protected override string UrlEnvio => Endpoint;

    protected override object MontarPayload(
        string remetente,
        string destinatario,
        string assunto,
        string corpo,
        IReadOnlyList<string>? copias)
    {
        var payload = new Dictionary<string, object?>
        {
            ["from"] = NomeRemetenteFormatado(),
            ["to"] = new[] { destinatario },
            ["subject"] = assunto,
            ["text"] = corpo
        };

        if (copias is { Count: > 0 })
        {
            payload["cc"] = copias.ToArray();
        }

        return payload;
    }
}

using System.Net.Mail;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SGIAA.Application.Options;

namespace SGIAA.Infrastructure.Comunicacao;

public class SendGridEmailSender : HttpEmailSenderBase
{
    private const string Endpoint = "https://api.sendgrid.com/v3/mail/send";

    public SendGridEmailSender(
        HttpClient httpClient,
        IOptions<EmailApiOptions> apiOptions,
        IOptions<EmailOptions> smtpOptions,
        ILogger<SendGridEmailSender> logger)
        : base(httpClient, apiOptions, smtpOptions, logger)
    {
    }

    protected override string NomeProvedor => "SendGrid";
    protected override string UrlEnvio => Endpoint;

    protected override object MontarPayload(
        string remetente,
        string destinatario,
        string assunto,
        string corpo,
        string corpoHtml)
    {
        var endereco = MailAddress.TryCreate(remetente, out var parsed)
            ? parsed
            : null;
        var emailRemetente = endereco?.Address ?? remetente;
        var nome = endereco is not null && !string.IsNullOrWhiteSpace(endereco.DisplayName)
            ? endereco.DisplayName
            : string.IsNullOrWhiteSpace(FromName) ? null : FromName;

        return new
        {
            personalizations = new[]
            {
                new { to = new[] { new { email = destinatario } } }
            },
            from = new { email = emailRemetente, name = nome },
            subject = assunto,
            content = new[]
            {
                new { type = "text/plain", value = corpo },
                new { type = "text/html", value = corpoHtml }
            }
        };
    }
}

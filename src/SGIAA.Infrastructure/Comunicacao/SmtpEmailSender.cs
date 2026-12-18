using System.Net;
using System.Net.Mail;
using System.Text;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SGIAA.Application.Contracts.Comunicacao;
using SGIAA.Application.Options;

namespace SGIAA.Infrastructure.Comunicacao;

public class SmtpEmailSender : IEmailSender
{
    private const int LimiteDetalheFalha = 1000;

    private readonly EmailOptions _options;
    private readonly ILogger<SmtpEmailSender> _logger;

    public SmtpEmailSender(IOptions<EmailOptions> options, ILogger<SmtpEmailSender> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public async Task<EmailSendResult> EnviarAsync(
        string destinatario,
        string assunto,
        string corpo,
        IReadOnlyList<string>? copias = null,
        CancellationToken ct = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(_options.Host) || string.IsNullOrWhiteSpace(_options.From))
            {
                throw new InvalidOperationException("Serviço de e-mail não configurado (SMTP:Host/SMTP:From).");
            }

            using var mensagem = new MailMessage();
            mensagem.From = new MailAddress(_options.From.Trim());
            mensagem.To.Add(new MailAddress(destinatario.Trim()));
            if (copias is not null)
            {
                foreach (var copia in copias)
                {
                    mensagem.CC.Add(new MailAddress(copia.Trim()));
                }
            }
            mensagem.Subject = assunto.Trim();
            mensagem.Body = corpo;
            mensagem.BodyEncoding = Encoding.UTF8;
            mensagem.SubjectEncoding = Encoding.UTF8;

            using var cliente = new SmtpClient(_options.Host.Trim(), _options.Port)
            {
                EnableSsl = _options.EnableSsl,
                Timeout = (_options.TimeoutSeconds > 0 ? _options.TimeoutSeconds : 30) * 1000
            };

            if (!string.IsNullOrWhiteSpace(_options.User))
            {
                cliente.Credentials = new NetworkCredential(_options.User, _options.Password);
            }

            await cliente.SendMailAsync(mensagem, ct);
            return new EmailSendResult(true);
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            _logger.LogError(
                ex,
                "Falha ao enviar e-mail para {Destinatario} via {Host}:{Port}.",
                destinatario,
                _options.Host,
                _options.Port);
            return new EmailSendResult(false, ObterDetalheFalha(ex));
        }
    }

    private string ObterDetalheFalha(Exception ex)
    {
        var partes = new List<string> { $"SMTP {_options.Host}:{_options.Port}" };
        for (var atual = ex; atual is not null; atual = atual.InnerException)
        {
            var mensagem = atual.Message?.Trim();
            if (!string.IsNullOrWhiteSpace(mensagem) && !partes.Contains(mensagem))
            {
                partes.Add(mensagem);
            }
        }

        if (ex is SmtpException smtp)
        {
            partes.Add($"StatusCode={smtp.StatusCode}");
        }

        var detalhe = string.Join(" | ", partes);
        return detalhe.Length <= LimiteDetalheFalha
            ? detalhe
            : detalhe[..LimiteDetalheFalha];
    }
}

using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SGIAA.Application.Contracts.Comunicacao;
using SGIAA.Application.Options;
using SGIAA.Application.Comunicacao;

namespace SGIAA.Infrastructure.Comunicacao;

public abstract class HttpEmailSenderBase : IEmailSender
{
    protected const int LimiteDetalheFalha = 1000;

    private readonly HttpClient _httpClient;
    private readonly EmailApiOptions _apiOptions;
    private readonly EmailOptions _smtpOptions;
    private readonly ILogger _logger;

    protected HttpEmailSenderBase(
        HttpClient httpClient,
        IOptions<EmailApiOptions> apiOptions,
        IOptions<EmailOptions> smtpOptions,
        ILogger logger)
    {
        _httpClient = httpClient;
        _apiOptions = apiOptions.Value;
        _smtpOptions = smtpOptions.Value;
        _logger = logger;
    }

    protected abstract string NomeProvedor { get; }
    protected abstract string UrlEnvio { get; }

    protected abstract object MontarPayload(
        string remetente,
        string destinatario,
        string assunto,
        string corpo,
        string corpoHtml);

    protected string FromName => _apiOptions.FromName?.Trim() ?? string.Empty;

    public async Task<EmailSendResult> EnviarAsync(
        string destinatario,
        string assunto,
        string corpo,
        CancellationToken ct = default)
    {
        try
        {
            var apiKey = _apiOptions.ApiKey?.Trim();
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException(
                    $"Provedor de e-mail {NomeProvedor} não configurado (EmailApi:ApiKey).");
            }

            var remetente = ResolverRemetente();
            if (string.IsNullOrWhiteSpace(remetente))
            {
                throw new InvalidOperationException(
                    "Serviço de e-mail não configurado (EmailApi:From/SMTP:From).");
            }

            using var request = new HttpRequestMessage(HttpMethod.Post, UrlEnvio);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            var corpoHtml = EmailHtmlFormatter.Formatar(corpo);
            var payload = MontarPayload(remetente, destinatario.Trim(), assunto.Trim(), corpo, corpoHtml);
            request.Content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json");

            using var response = await _httpClient.SendAsync(request, ct);
            var respostaCorpo = await response.Content.ReadAsStringAsync(ct);

            if (!response.IsSuccessStatusCode)
            {
                var erro = Truncar(
                    $"{NomeProvedor} HTTP {(int)response.StatusCode} ({response.ReasonPhrase}): {respostaCorpo}");
                _logger.LogError(
                    "Falha ao enviar e-mail para {Destinatario} via {Provedor} (HTTP {StatusCode}): {Resposta}",
                    destinatario,
                    NomeProvedor,
                    (int)response.StatusCode,
                    respostaCorpo);
                return new EmailSendResult(false, erro);
            }

            return new EmailSendResult(true);
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            _logger.LogError(
                ex,
                "Falha ao enviar e-mail para {Destinatario} via {Provedor}.",
                destinatario,
                NomeProvedor);
            return new EmailSendResult(false, ObterDetalheFalha(ex));
        }
    }

    private string ResolverRemetente()
    {
        var from = !string.IsNullOrWhiteSpace(_apiOptions.From)
            ? _apiOptions.From
            : _smtpOptions.From;
        return from?.Trim() ?? string.Empty;
    }

    private string ObterDetalheFalha(Exception ex)
    {
        var partes = new List<string> { NomeProvedor };
        for (var atual = ex; atual is not null; atual = atual.InnerException)
        {
            var mensagem = atual.Message?.Trim();
            if (!string.IsNullOrWhiteSpace(mensagem) && !partes.Contains(mensagem))
            {
                partes.Add(mensagem);
            }
        }

        return Truncar(string.Join(" | ", partes));
    }

    protected static string Truncar(string valor)
        => valor.Length <= LimiteDetalheFalha ? valor : valor[..LimiteDetalheFalha];

    protected string NomeRemetenteFormatado()
    {
        var from = ResolverRemetente();
        var nome = _apiOptions.FromName?.Trim();
        if (string.IsNullOrWhiteSpace(nome) || from.Contains('<'))
        {
            return from;
        }

        return $"{nome} <{from}>";
    }
}

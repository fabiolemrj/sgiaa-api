using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using SGIAA.Application.Options;
using SGIAA.Infrastructure.Comunicacao;

namespace SGIAA.Infrastructure.Tests;

public class EmailHttpSendersTests
{
    private sealed class FakeHttpMessageHandler : HttpMessageHandler
    {
        private readonly HttpStatusCode _status;
        private readonly string _responseBody;

        public FakeHttpMessageHandler(HttpStatusCode status, string responseBody)
        {
            _status = status;
            _responseBody = responseBody;
        }

        public HttpRequestMessage? UltimaRequisicao { get; private set; }
        public string? UltimoCorpo { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            UltimaRequisicao = request;
            UltimoCorpo = request.Content is null
                ? null
                : await request.Content.ReadAsStringAsync(cancellationToken);

            return new HttpResponseMessage(_status)
            {
                Content = new StringContent(_responseBody, Encoding.UTF8, "application/json")
            };
        }
    }

    private static EmailOptions SemSmtp() => new();

    private static EmailApiOptions ApiOptions(string provider, string apiKey = "chave-teste") => new()
    {
        Provider = provider,
        ApiKey = apiKey,
        From = "sgiaa@agilium.com.br",
        FromName = "SGIAA"
    };

    [Fact]
    public async Task Resend_EnviaRequisicaoComPayloadEsperado()
    {
        var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, "{\"id\":\"abc\"}");
        var sender = new ResendEmailSender(
            new HttpClient(handler),
            Options.Create(ApiOptions("Resend")),
            Options.Create(SemSmtp()),
            NullLogger<ResendEmailSender>.Instance);

        var resultado = await sender.EnviarAsync("destino@exemplo.com", "Assunto teste", "Corpo teste");

        Assert.True(resultado.Sucesso);
        Assert.Equal(HttpMethod.Post, handler.UltimaRequisicao!.Method);
        Assert.Equal("https://api.resend.com/emails", handler.UltimaRequisicao.RequestUri!.ToString());
        Assert.Equal("Bearer", handler.UltimaRequisicao.Headers.Authorization!.Scheme);
        Assert.Equal("chave-teste", handler.UltimaRequisicao.Headers.Authorization.Parameter);

        using var payload = JsonDocument.Parse(handler.UltimoCorpo!);
        Assert.Equal("SGIAA <sgiaa@agilium.com.br>", payload.RootElement.GetProperty("from").GetString());
        Assert.Equal("destino@exemplo.com", payload.RootElement.GetProperty("to")[0].GetString());
        Assert.Equal("Assunto teste", payload.RootElement.GetProperty("subject").GetString());
        Assert.Equal("Corpo teste", payload.RootElement.GetProperty("text").GetString());
        Assert.False(payload.RootElement.TryGetProperty("html", out _));
    }

    [Fact]
    public async Task Resend_ComCopias_IncluiCcNoPayload()
    {
        var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, "{\"id\":\"abc\"}");
        var sender = new ResendEmailSender(
            new HttpClient(handler),
            Options.Create(ApiOptions("Resend")),
            Options.Create(SemSmtp()),
            NullLogger<ResendEmailSender>.Instance);

        var resultado = await sender.EnviarAsync(
            "destino@exemplo.com",
            "Assunto",
            "Corpo",
            new[] { "copia1@exemplo.com", "copia2@exemplo.com" });

        Assert.True(resultado.Sucesso);
        using var payload = JsonDocument.Parse(handler.UltimoCorpo!);
        var cc = payload.RootElement.GetProperty("cc");
        Assert.Equal(2, cc.GetArrayLength());
        Assert.Equal("copia1@exemplo.com", cc[0].GetString());
        Assert.Equal("copia2@exemplo.com", cc[1].GetString());
    }

    [Fact]
    public async Task Resend_QuandoApiRetornaErro_RetornaDetalhe()
    {
        var handler = new FakeHttpMessageHandler(
            HttpStatusCode.UnprocessableEntity,
            "{\"message\":\"The from address is not verified\"}");
        var sender = new ResendEmailSender(
            new HttpClient(handler),
            Options.Create(ApiOptions("Resend")),
            Options.Create(SemSmtp()),
            NullLogger<ResendEmailSender>.Instance);

        var resultado = await sender.EnviarAsync("destino@exemplo.com", "Assunto", "Corpo");

        Assert.False(resultado.Sucesso);
        Assert.Contains("Resend HTTP 422", resultado.DetalheFalha);
        Assert.Contains("The from address is not verified", resultado.DetalheFalha);
    }

    [Fact]
    public async Task Resend_SemApiKey_RetornaFalhaDeConfiguracao()
    {
        var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, "{}");
        var sender = new ResendEmailSender(
            new HttpClient(handler),
            Options.Create(ApiOptions("Resend", apiKey: "")),
            Options.Create(SemSmtp()),
            NullLogger<ResendEmailSender>.Instance);

        var resultado = await sender.EnviarAsync("destino@exemplo.com", "Assunto", "Corpo");

        Assert.False(resultado.Sucesso);
        Assert.Contains("EmailApi:ApiKey", resultado.DetalheFalha);
        Assert.Null(handler.UltimaRequisicao);
    }

    [Fact]
    public async Task SendGrid_EnviaRequisicaoComPayloadEsperado()
    {
        var handler = new FakeHttpMessageHandler(HttpStatusCode.Accepted, "");
        var sender = new SendGridEmailSender(
            new HttpClient(handler),
            Options.Create(ApiOptions("SendGrid")),
            Options.Create(SemSmtp()),
            NullLogger<SendGridEmailSender>.Instance);

        var resultado = await sender.EnviarAsync("destino@exemplo.com", "Assunto teste", "Corpo teste");

        Assert.True(resultado.Sucesso);
        Assert.Equal("https://api.sendgrid.com/v3/mail/send", handler.UltimaRequisicao!.RequestUri!.ToString());
        Assert.Equal("chave-teste", handler.UltimaRequisicao.Headers.Authorization!.Parameter);

        using var payload = JsonDocument.Parse(handler.UltimoCorpo!);
        Assert.Equal("sgiaa@agilium.com.br", payload.RootElement.GetProperty("from").GetProperty("email").GetString());
        Assert.Equal("SGIAA", payload.RootElement.GetProperty("from").GetProperty("name").GetString());
        Assert.Equal(
            "destino@exemplo.com",
            payload.RootElement.GetProperty("personalizations")[0].GetProperty("to")[0].GetProperty("email").GetString());
        var conteudo = payload.RootElement.GetProperty("content");
        Assert.Equal(1, conteudo.GetArrayLength());
        Assert.Equal("text/plain", conteudo[0].GetProperty("type").GetString());
        Assert.Equal("Corpo teste", conteudo[0].GetProperty("value").GetString());
    }

    [Fact]
    public async Task SendGrid_ComCopias_IncluiCcNaPersonalizacao()
    {
        var handler = new FakeHttpMessageHandler(HttpStatusCode.Accepted, "");
        var sender = new SendGridEmailSender(
            new HttpClient(handler),
            Options.Create(ApiOptions("SendGrid")),
            Options.Create(SemSmtp()),
            NullLogger<SendGridEmailSender>.Instance);

        var resultado = await sender.EnviarAsync(
            "destino@exemplo.com",
            "Assunto",
            "Corpo",
            new[] { "copia1@exemplo.com", "copia2@exemplo.com" });

        Assert.True(resultado.Sucesso);
        using var payload = JsonDocument.Parse(handler.UltimoCorpo!);
        var cc = payload.RootElement.GetProperty("personalizations")[0].GetProperty("cc");
        Assert.Equal(2, cc.GetArrayLength());
        Assert.Equal("copia1@exemplo.com", cc[0].GetProperty("email").GetString());
        Assert.Equal("copia2@exemplo.com", cc[1].GetProperty("email").GetString());
    }

    [Fact]
    public async Task SendGrid_QuandoApiRetornaErro_RetornaDetalhe()
    {
        var handler = new FakeHttpMessageHandler(
            HttpStatusCode.Unauthorized,
            "{\"errors\":[{\"message\":\"The provided authorization grant is invalid\"}]}");
        var sender = new SendGridEmailSender(
            new HttpClient(handler),
            Options.Create(ApiOptions("SendGrid")),
            Options.Create(SemSmtp()),
            NullLogger<SendGridEmailSender>.Instance);

        var resultado = await sender.EnviarAsync("destino@exemplo.com", "Assunto", "Corpo");

        Assert.False(resultado.Sucesso);
        Assert.Contains("SendGrid HTTP 401", resultado.DetalheFalha);
        Assert.Contains("authorization grant is invalid", resultado.DetalheFalha);
    }
}

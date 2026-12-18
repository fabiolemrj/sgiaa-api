using SGIAA.Application.Comunicacao;

namespace SGIAA.Application.Tests;

public class EmailHtmlFormatterTests
{
    [Fact]
    public void Formatar_ConverteCamposEmTabelaEPreservaParagrafos()
    {
        var corpo = "Olá, João.\n\nCurso: Técnico em Informática\nDias da semana: Segunda-feira e Quarta-feira\n\nAtenciosamente,\nSistema SGIAA";

        var html = EmailHtmlFormatter.Formatar(corpo);

        Assert.Contains("<p style=\"margin:0 0 14px;\">Olá, João.</p>", html);
        Assert.Contains("<table role=\"presentation\"", html);
        Assert.Contains(">Curso</td>", html);
        Assert.Contains(">Técnico em Informática</td>", html);
        Assert.Contains(">Dias da semana</td>", html);
        Assert.Contains(">Segunda-feira e Quarta-feira</td>", html);
        Assert.Contains("Atenciosamente,<br>Sistema SGIAA", html);
    }

    [Fact]
    public void Formatar_EscapaConteudoHtmlDoCorpo()
    {
        var html = EmailHtmlFormatter.Formatar("Observações: <script>alert('x')</script>");

        Assert.DoesNotContain("<script>", html);
        Assert.Contains("&lt;script&gt;", html);
    }

    [Fact]
    public void Formatar_CorpoVazio_RetornaDocumentoValido()
    {
        var html = EmailHtmlFormatter.Formatar(string.Empty);

        Assert.StartsWith("<!DOCTYPE html>", html);
        Assert.Contains("max-width:600px", html);
    }
}

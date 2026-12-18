using System.Text;
using System.Text.Encodings.Web;
using System.Text.Unicode;

namespace SGIAA.Application.Comunicacao;

public static class EmailHtmlFormatter
{
    private const string Fonte = "Arial, Helvetica, sans-serif";
    private static readonly HtmlEncoder Encoder = HtmlEncoder.Create(UnicodeRanges.All);

    public static string Formatar(string corpo)
    {
        var linhas = (corpo ?? string.Empty)
            .Replace("\r\n", "\n")
            .Replace('\r', '\n')
            .Split('\n');

        var conteudo = new StringBuilder();
        var paragrafo = new List<string>();
        var emTabela = false;

        void FecharParagrafo()
        {
            if (paragrafo.Count == 0)
            {
                return;
            }

            var texto = string.Join("<br>", paragrafo.Select(Encoder.Encode));
            conteudo.Append($"<p style=\"margin:0 0 14px;\">{texto}</p>");
            paragrafo.Clear();
        }

        void FecharTabela()
        {
            if (!emTabela)
            {
                return;
            }

            conteudo.Append("</table>");
            emTabela = false;
        }

        foreach (var linhaOriginal in linhas)
        {
            var linha = linhaOriginal.TrimEnd();
            if (string.IsNullOrWhiteSpace(linha))
            {
                FecharParagrafo();
                FecharTabela();
                continue;
            }

            if (TrySepararCampo(linha.Trim(), out var rotulo, out var valor))
            {
                FecharParagrafo();
                if (!emTabela)
                {
                    conteudo.Append(
                        "<table role=\"presentation\" style=\"width:100%;border-collapse:collapse;margin:0 0 18px;font-size:14px;\">");
                    emTabela = true;
                }

                conteudo.Append("<tr>");
                conteudo.Append(
                    $"<td style=\"padding:6px 14px 6px 0;color:#6b7280;vertical-align:top;white-space:nowrap;border-bottom:1px solid #f1f3f5;\">{Encoder.Encode(rotulo)}</td>");
                conteudo.Append(
                    $"<td style=\"padding:6px 0;color:#333333;vertical-align:top;border-bottom:1px solid #f1f3f5;\">{Encoder.Encode(valor)}</td>");
                conteudo.Append("</tr>");
            }
            else
            {
                FecharTabela();
                paragrafo.Add(linha.Trim());
            }
        }

        FecharParagrafo();
        FecharTabela();

        return $$"""
            <!DOCTYPE html>
            <html lang="pt-BR">
            <head>
            <meta charset="utf-8">
            <meta name="viewport" content="width=device-width, initial-scale=1">
            </head>
            <body style="margin:0;padding:24px;background-color:#f6f7f9;font-family:{{Fonte}};color:#333333;font-size:14px;line-height:1.5;">
            <div style="max-width:600px;margin:0 auto;background-color:#ffffff;border:1px solid #e5e7eb;border-radius:6px;padding:28px 32px;">
            {{conteudo}}
            </div>
            </body>
            </html>
            """;
    }

    private static bool TrySepararCampo(string linha, out string rotulo, out string valor)
    {
        rotulo = string.Empty;
        valor = string.Empty;

        var indice = linha.IndexOf(':');
        if (indice <= 0 || indice > 40 || indice + 1 >= linha.Length || linha[indice + 1] != ' ')
        {
            return false;
        }

        var candidato = linha[..indice].Trim();
        if (candidato.Length == 0 ||
            !candidato.All(c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c)))
        {
            return false;
        }

        rotulo = candidato;
        valor = linha[(indice + 1)..].Trim();
        return valor.Length > 0;
    }
}

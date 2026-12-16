using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using SGIAA.Api.Models;

namespace SGIAA.Api.Controllers;

[ApiController]
[Route("api/v1/sistema")]
[AllowAnonymous]
public class SistemaController : ControllerBase
{
    private const string NomeSistema = "SGIAA";
    private const string DescricaoSistema = "Sistema de Gestão de Instrutores e Agenda Acadêmica";
    private const string TitularPadrao = "Fabio Leite";

    private readonly IConfiguration _configuracao;
    private readonly IHostEnvironment _ambiente;

    public SistemaController(IConfiguration configuracao, IHostEnvironment ambiente)
    {
        _configuracao = configuracao;
        _ambiente = ambiente;
    }

    [HttpGet("informacoes")]
    public ActionResult<SistemaInformacoesResponse> ObterInformacoes()
    {
        var versaoApi = ObterVersao(typeof(SistemaController).Assembly);
        var titular = _configuracao["Sistema:DireitosAutorais:Titular"]?.Trim();
        if (string.IsNullOrWhiteSpace(titular))
        {
            titular = TitularPadrao;
        }

        var ano = int.TryParse(_configuracao["Sistema:DireitosAutorais:Ano"], out var anoConfigurado)
            && anoConfigurado > 0
                ? anoConfigurado
                : DateTime.UtcNow.Year;

        var repositorio = _configuracao["Sistema:RepositorioUrl"]?.Trim();
        if (string.IsNullOrWhiteSpace(repositorio))
        {
            repositorio = null;
        }

        var tecnologias = new List<TecnologiaInformacoesResponse>
        {
            new("API ASP.NET Core", versaoApi),
            new("ASP.NET Core", ObterVersao(typeof(ControllerBase).Assembly)),
            new("Runtime .NET", RuntimeInformation.FrameworkDescription.Replace(".NET ", string.Empty, StringComparison.Ordinal))
        };

        var resposta = new SistemaInformacoesResponse(
            NomeSistema,
            DescricaoSistema,
            versaoApi,
            _ambiente.EnvironmentName,
            new LicencaInformacoesResponse(
                "GNU Affero General Public License v3.0",
                "AGPL-3.0",
                "https://www.gnu.org/licenses/agpl-3.0.html",
                "Software livre: permite usar, estudar, modificar e distribuir o sistema nos termos da AGPL-3.0, exigindo a disponibilização do código-fonte correspondente a usuários que interajam com a versão modificada por rede."),
            new DireitosAutoraisInformacoesResponse(
                titular,
                ano,
                $"Copyright © {ano} {titular}. Licenciado sob a GNU Affero General Public License v3.0."),
            repositorio,
            tecnologias);

        return Ok(resposta);
    }

    private static string ObterVersao(Assembly assembly)
    {
        var informacional = assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion;

        if (!string.IsNullOrWhiteSpace(informacional))
        {
            var indiceMetadados = informacional.IndexOf('+');
            return indiceMetadados >= 0 ? informacional[..indiceMetadados] : informacional;
        }

        var versao = assembly.GetName().Version;
        return versao is null ? "1.0.0" : $"{versao.Major}.{versao.Minor}.{versao.Build}";
    }
}

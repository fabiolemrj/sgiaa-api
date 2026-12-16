namespace SGIAA.Api.Models;

public sealed record SistemaInformacoesResponse(
    string Nome,
    string Descricao,
    string VersaoApi,
    string Ambiente,
    LicencaInformacoesResponse Licenca,
    DireitosAutoraisInformacoesResponse DireitosAutorais,
    string? RepositorioUrl,
    IReadOnlyList<TecnologiaInformacoesResponse> Tecnologias);

public sealed record LicencaInformacoesResponse(
    string Nome,
    string Identificador,
    string Url,
    string Resumo);

public sealed record DireitosAutoraisInformacoesResponse(
    string Titular,
    int Ano,
    string Texto);

public sealed record TecnologiaInformacoesResponse(
    string Nome,
    string Versao);

namespace SGIAA.Application.Common;

/// <summary>Resposta paginada padronizada para listagens da API.</summary>
public record ResultadoPaginado<T>(
    IReadOnlyList<T> Itens,
    int Pagina,
    int TamanhoPagina,
    int TotalItens,
    int TotalPaginas);

using SGIAA.Application.Auditoria.Dtos;
using SGIAA.Application.Common;
using SGIAA.Application.Contracts.Audit;
using SGIAA.Application.Exceptions;

namespace SGIAA.Application.Auditoria;

public class AuditoriaConsultaService : IAuditoriaConsultaService
{
    public const int TamanhoPaginaPadrao = 20;
    public const int TamanhoPaginaMaximo = 100;

    private readonly IAuditoriaConsultaRepository _repository;

    public AuditoriaConsultaService(IAuditoriaConsultaRepository repository)
        => _repository = repository;

    public async Task<ResultadoPaginado<AuditoriaEventoResponse>> ListarAsync(
        ConsultarAuditoriaRequest request,
        CancellationToken ct = default)
    {
        var pagina = request.Pagina <= 0 ? 1 : request.Pagina;
        var tamanhoPagina = request.TamanhoPagina <= 0
            ? TamanhoPaginaPadrao
            : Math.Min(request.TamanhoPagina, TamanhoPaginaMaximo);

        if (request.DataInicio.HasValue && request.DataFim.HasValue
            && request.DataInicio.Value > request.DataFim.Value)
        {
            throw new ValidacaoException("Data inicial não pode ser posterior à data final.");
        }

        var filtro = new AuditoriaFiltro(
            Normalizar(request.Modulo),
            Normalizar(request.Operacao),
            request.UsuarioId,
            Normalizar(request.Entidade),
            Normalizar(request.RegistroId),
            Normalizar(request.Resultado),
            request.Origem,
            request.DataInicio,
            request.DataFim);

        var (itens, totalItens) = await _repository.ListarAsync(filtro, pagina, tamanhoPagina, ct);

        var totalPaginas = totalItens == 0
            ? 0
            : (int)Math.Ceiling(totalItens / (double)tamanhoPagina);

        return new ResultadoPaginado<AuditoriaEventoResponse>(
            itens.Select(AuditoriaEventoResponse.De).ToList(),
            pagina,
            tamanhoPagina,
            totalItens,
            totalPaginas);
    }

    private static string? Normalizar(string? valor)
        => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}

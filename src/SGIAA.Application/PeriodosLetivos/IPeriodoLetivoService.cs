using SGIAA.Application.PeriodosLetivos.Dtos;

namespace SGIAA.Application.PeriodosLetivos;

public interface IPeriodoLetivoService
{
    Task<PeriodoLetivoResponse?> ObterPorIdAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<PeriodoLetivoResponse>> ListarAsync(CancellationToken ct = default);

    Task<PeriodoLetivoResponse> CriarAsync(CriarPeriodoLetivoRequest request, CancellationToken ct = default);

    Task AtualizarAsync(int id, AtualizarPeriodoLetivoRequest request, CancellationToken ct = default);

    Task InativarAsync(int id, CancellationToken ct = default);
}

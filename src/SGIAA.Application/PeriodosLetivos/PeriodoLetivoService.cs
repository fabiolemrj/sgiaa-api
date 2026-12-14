using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Application.PeriodosLetivos.Dtos;
using SGIAA.Domain.Turmas;

namespace SGIAA.Application.PeriodosLetivos;

public class PeriodoLetivoService : IPeriodoLetivoService
{
    private readonly IRepository<PeriodoLetivo> _periodos;

    public PeriodoLetivoService(IRepository<PeriodoLetivo> periodos) => _periodos = periodos;

    public async Task<PeriodoLetivoResponse?> ObterPorIdAsync(int id, CancellationToken ct = default)
    {
        var periodo = await _periodos.ObterPorIdAsync(id, ct);
        return periodo is null ? null : PeriodoLetivoResponse.De(periodo);
    }

    public async Task<IReadOnlyList<PeriodoLetivoResponse>> ListarAsync(CancellationToken ct = default)
        => (await _periodos.ListarAsync(ct)).Select(PeriodoLetivoResponse.De).ToList();

    public async Task<PeriodoLetivoResponse> CriarAsync(CriarPeriodoLetivoRequest request, CancellationToken ct = default)
    {
        var periodo = new PeriodoLetivo(request.Nome, request.DataInicial, request.DataFinal);
        await _periodos.AdicionarAsync(periodo, ct);
        return PeriodoLetivoResponse.De(periodo);
    }

    public async Task AtualizarAsync(int id, AtualizarPeriodoLetivoRequest request, CancellationToken ct = default)
    {
        var periodo = await _periodos.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Período letivo");

        periodo.Atualizar(request.Nome, request.DataInicial, request.DataFinal);
        await _periodos.SalvarAsync(ct);
    }

    public async Task InativarAsync(int id, CancellationToken ct = default)
    {
        var periodo = await _periodos.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Período letivo");

        periodo.Inativar();
        await _periodos.SalvarAsync(ct);
    }
}

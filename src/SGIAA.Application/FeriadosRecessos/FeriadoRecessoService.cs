using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Application.FeriadosRecessos.Dtos;
using SGIAA.Domain.Calendario;

namespace SGIAA.Application.FeriadosRecessos;

public class FeriadoRecessoService : IFeriadoRecessoService
{
    private readonly IRepository<FeriadoRecesso> _feriados;

    public FeriadoRecessoService(IRepository<FeriadoRecesso> feriados) => _feriados = feriados;

    public async Task<FeriadoRecessoResponse?> ObterPorIdAsync(int id, CancellationToken ct = default)
    {
        var feriado = await _feriados.ObterPorIdAsync(id, ct);
        return feriado is null ? null : FeriadoRecessoResponse.De(feriado);
    }

    public async Task<IReadOnlyList<FeriadoRecessoResponse>> ListarAsync(CancellationToken ct = default)
        => (await _feriados.ListarAsync(ct)).Select(FeriadoRecessoResponse.De).ToList();

    public async Task<FeriadoRecessoResponse> CriarAsync(CriarFeriadoRecessoRequest request, CancellationToken ct = default)
    {
        var feriado = new FeriadoRecesso(request.Nome, request.DataInicio, request.DataFim, request.Descricao);
        await _feriados.AdicionarAsync(feriado, ct);
        return FeriadoRecessoResponse.De(feriado);
    }

    public async Task AtualizarAsync(int id, AtualizarFeriadoRecessoRequest request, CancellationToken ct = default)
    {
        var feriado = await _feriados.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Feriado/recesso");

        feriado.Atualizar(request.Nome, request.DataInicio, request.DataFim, request.Descricao);
        await _feriados.SalvarAsync(ct);
    }

    public async Task RemoverAsync(int id, CancellationToken ct = default)
    {
        var feriado = await _feriados.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Feriado/recesso");

        await _feriados.RemoverAsync(feriado, ct);
    }
}

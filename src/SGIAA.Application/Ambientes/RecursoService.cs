using SGIAA.Application.Ambientes.Dtos;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Domain.Ambientes;

namespace SGIAA.Application.Ambientes;

public class RecursoService : IRecursoService
{
    private readonly IRepository<Recurso> _recursos;

    public RecursoService(IRepository<Recurso> recursos) => _recursos = recursos;

    public async Task<IReadOnlyList<RecursoResponse>> ListarAsync(CancellationToken ct = default)
        => (await _recursos.ListarAsync(ct)).Select(RecursoResponse.De).ToList();

    public async Task<RecursoResponse?> ObterPorIdAsync(int id, CancellationToken ct = default)
    {
        var recurso = await _recursos.ObterPorIdAsync(id, ct);
        return recurso is null ? null : RecursoResponse.De(recurso);
    }

    public async Task<RecursoResponse> CriarAsync(CriarRecursoRequest request, CancellationToken ct = default)
    {
        var recurso = new Recurso(request.Nome);
        await _recursos.AdicionarAsync(recurso, ct);
        return RecursoResponse.De(recurso);
    }

    public async Task AtualizarAsync(int id, AtualizarRecursoRequest request, CancellationToken ct = default)
    {
        var recurso = await _recursos.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Recurso");

        recurso.Atualizar(request.Nome);
        await _recursos.SalvarAsync(ct);
    }

    public async Task RemoverAsync(int id, CancellationToken ct = default)
    {
        var recurso = await _recursos.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Recurso");

        await _recursos.RemoverAsync(recurso, ct);
    }
}

using SGIAA.Application.Ambientes.Dtos;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Domain.Ambientes;

namespace SGIAA.Application.Ambientes;

public class AmbienteService : IAmbienteService
{
    private readonly IRepository<Ambiente> _ambientes;

    public AmbienteService(IRepository<Ambiente> ambientes) => _ambientes = ambientes;

    public async Task<AmbienteResponse?> ObterPorIdAsync(int id, CancellationToken ct = default)
    {
        var ambiente = await _ambientes.ObterPorIdAsync(id, ct);
        return ambiente is null ? null : AmbienteResponse.De(ambiente);
    }

    public async Task<IReadOnlyList<AmbienteResponse>> ListarAsync(CancellationToken ct = default)
        => (await _ambientes.ListarAsync(ct)).Select(AmbienteResponse.De).ToList();

    public async Task<AmbienteResponse> CriarAsync(CriarAmbienteRequest request, CancellationToken ct = default)
    {
        var ambiente = new Ambiente(request.Nome, request.CapacidadeMaxima, request.Descricao);
        await _ambientes.AdicionarAsync(ambiente, ct);
        return AmbienteResponse.De(ambiente);
    }

    public async Task AtualizarAsync(int id, AtualizarAmbienteRequest request, CancellationToken ct = default)
    {
        var ambiente = await _ambientes.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Ambiente");

        ambiente.Atualizar(request.Nome, request.CapacidadeMaxima, request.Descricao);
        await _ambientes.SalvarAsync(ct);
    }

    public async Task InativarAsync(int id, CancellationToken ct = default)
    {
        var ambiente = await _ambientes.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Ambiente");

        ambiente.Inativar();
        await _ambientes.SalvarAsync(ct);
    }
}

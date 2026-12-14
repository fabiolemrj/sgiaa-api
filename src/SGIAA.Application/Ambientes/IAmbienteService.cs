using SGIAA.Application.Ambientes.Dtos;

namespace SGIAA.Application.Ambientes;

public interface IAmbienteService
{
    Task<AmbienteResponse?> ObterPorIdAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<AmbienteResponse>> ListarAsync(CancellationToken ct = default);

    Task<AmbienteResponse> CriarAsync(CriarAmbienteRequest request, CancellationToken ct = default);

    Task AtualizarAsync(int id, AtualizarAmbienteRequest request, CancellationToken ct = default);

    Task InativarAsync(int id, CancellationToken ct = default);
}

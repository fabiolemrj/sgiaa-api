using SGIAA.Application.Ambientes.Dtos;

namespace SGIAA.Application.Ambientes;

public interface IRecursoService
{
    Task<IReadOnlyList<RecursoResponse>> ListarAsync(CancellationToken ct = default);

    Task<RecursoResponse?> ObterPorIdAsync(int id, CancellationToken ct = default);

    Task<RecursoResponse> CriarAsync(CriarRecursoRequest request, CancellationToken ct = default);

    Task AtualizarAsync(int id, AtualizarRecursoRequest request, CancellationToken ct = default);

    Task RemoverAsync(int id, CancellationToken ct = default);
}

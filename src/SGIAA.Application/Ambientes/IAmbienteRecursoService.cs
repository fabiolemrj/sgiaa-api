using SGIAA.Application.Ambientes.Dtos;

namespace SGIAA.Application.Ambientes;

public interface IAmbienteRecursoService
{
    Task<IReadOnlyList<RecursoResponse>> ListarAsync(int ambienteId, CancellationToken ct = default);

    Task VincularAsync(int ambienteId, int recursoId, CancellationToken ct = default);

    Task DesvincularAsync(int ambienteId, int recursoId, CancellationToken ct = default);
}

using SGIAA.Domain.Ambientes;

namespace SGIAA.Application.Contracts.Persistence;

/// <summary>Contrato de persistência para a associação N:N entre ambientes e recursos.</summary>
public interface IAmbienteRecursoRepository
{
    Task<IReadOnlyList<Recurso>> ListarPorAmbienteAsync(int ambienteId, CancellationToken ct = default);

    Task<bool> AmbienteExisteAsync(int ambienteId, CancellationToken ct = default);

    Task<bool> RecursoExisteAsync(int recursoId, CancellationToken ct = default);

    Task VincularAsync(int ambienteId, int recursoId, CancellationToken ct = default);

    Task DesvincularAsync(int ambienteId, int recursoId, CancellationToken ct = default);
}

using SGIAA.Application.Ambientes.Dtos;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;

namespace SGIAA.Application.Ambientes;

public class AmbienteRecursoService : IAmbienteRecursoService
{
    private readonly IAmbienteRecursoRepository _vinculos;

    public AmbienteRecursoService(IAmbienteRecursoRepository vinculos) => _vinculos = vinculos;

    public async Task<IReadOnlyList<RecursoResponse>> ListarAsync(int ambienteId, CancellationToken ct = default)
    {
        if (!await _vinculos.AmbienteExisteAsync(ambienteId, ct))
        {
            throw new NaoEncontradoException("Ambiente");
        }

        return (await _vinculos.ListarPorAmbienteAsync(ambienteId, ct)).Select(RecursoResponse.De).ToList();
    }

    public async Task VincularAsync(int ambienteId, int recursoId, CancellationToken ct = default)
    {
        if (!await _vinculos.AmbienteExisteAsync(ambienteId, ct))
        {
            throw new NaoEncontradoException("Ambiente");
        }

        if (!await _vinculos.RecursoExisteAsync(recursoId, ct))
        {
            throw new NaoEncontradoException("Recurso");
        }

        await _vinculos.VincularAsync(ambienteId, recursoId, ct);
    }

    public async Task DesvincularAsync(int ambienteId, int recursoId, CancellationToken ct = default)
    {
        if (!await _vinculos.AmbienteExisteAsync(ambienteId, ct))
        {
            throw new NaoEncontradoException("Ambiente");
        }

        await _vinculos.DesvincularAsync(ambienteId, recursoId, ct);
    }
}

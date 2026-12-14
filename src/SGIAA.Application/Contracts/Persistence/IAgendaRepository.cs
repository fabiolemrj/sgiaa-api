using SGIAA.Domain.Agenda;

namespace SGIAA.Application.Contracts.Persistence;

/// <summary>Contrato de consulta da agenda com filtros combináveis.</summary>
public interface IAgendaRepository
{
    Task<IReadOnlyList<Encontro>> ConsultarAsync(
        DateOnly? dataInicio,
        DateOnly? dataFim,
        int? cursoId,
        int? disciplinaId,
        int? instrutorId,
        int? turmaId,
        CancellationToken ct = default);
}

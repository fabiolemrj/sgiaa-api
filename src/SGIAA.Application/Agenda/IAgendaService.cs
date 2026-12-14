using SGIAA.Application.Agenda.Dtos;

namespace SGIAA.Application.Agenda;

public interface IAgendaService
{
    Task<IReadOnlyList<AgendaItemResponse>> ConsultarAsync(
        DateOnly? dataInicio,
        DateOnly? dataFim,
        int? cursoId,
        int? disciplinaId,
        int? instrutorId,
        int? turmaId,
        CancellationToken ct = default);
}

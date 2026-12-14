using SGIAA.Application.Agenda.Dtos;
using SGIAA.Application.Contracts.Persistence;

namespace SGIAA.Application.Agenda;

public class AgendaService : IAgendaService
{
    private readonly IAgendaRepository _agenda;

    public AgendaService(IAgendaRepository agenda) => _agenda = agenda;

    public async Task<IReadOnlyList<AgendaItemResponse>> ConsultarAsync(
        DateOnly? dataInicio,
        DateOnly? dataFim,
        int? cursoId,
        int? disciplinaId,
        int? instrutorId,
        int? turmaId,
        CancellationToken ct = default)
    {
        var encontros = await _agenda.ConsultarAsync(dataInicio, dataFim, cursoId, disciplinaId, instrutorId, turmaId, ct);

        return encontros
            .OrderBy(e => e.Data).ThenBy(e => e.HoraInicio)
            .Select(e => new AgendaItemResponse(
                e.Id,
                e.ProgramacaoId,
                e.Data,
                e.HoraInicio,
                e.HoraFim,
                e.DuracaoMinutos,
                e.Situacao,
                e.Programacao.Curso?.Nome,
                e.Programacao.Disciplina?.Nome,
                e.Programacao.Turma?.Codigo,
                e.Instrutor?.NomeCompleto,
                e.Ambiente?.Nome))
            .ToList();
    }
}

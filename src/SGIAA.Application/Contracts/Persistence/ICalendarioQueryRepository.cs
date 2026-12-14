using SGIAA.Domain.Academico;
using SGIAA.Domain.Agenda;
using SGIAA.Domain.Ambientes;
using SGIAA.Domain.Calendario;
using SGIAA.Domain.Enums;
using SGIAA.Domain.Instrutores;
using SGIAA.Domain.Turmas;

namespace SGIAA.Application.Contracts.Persistence;

/// <summary>Consultas necessárias à geração e validação do calendário.</summary>
public interface ICalendarioQueryRepository
{
    Task<Disciplina?> ObterDisciplinaAsync(int disciplinaId, CancellationToken ct = default);

    Task<Instrutor?> ObterInstrutorAsync(int instrutorId, CancellationToken ct = default);

    Task<Ambiente?> ObterAmbienteAsync(int ambienteId, CancellationToken ct = default);

    Task<Turma?> ObterTurmaAsync(int turmaId, CancellationToken ct = default);

    Task<StatusAptidao?> ObterAptidaoAsync(int instrutorId, int disciplinaId, CancellationToken ct = default);

    Task<IReadOnlyList<InstrutorDisponibilidade>> ObterDisponibilidadesAsync(int instrutorId, CancellationToken ct = default);

    Task<IReadOnlyList<Encontro>> ObterEncontrosInstrutorAsync(int instrutorId, DateOnly dataInicio, DateOnly dataFim, CancellationToken ct = default);

    Task<IReadOnlyList<Encontro>> ObterEncontrosAmbienteAsync(int ambienteId, DateOnly dataInicio, DateOnly dataFim, CancellationToken ct = default);

    Task<IReadOnlyList<FeriadoRecesso>> ObterFeriadosAsync(DateOnly dataInicio, DateOnly dataFim, CancellationToken ct = default);

    Task<IReadOnlyList<Disciplina>> ObterDisciplinasPorCursoAsync(int cursoId, CancellationToken ct = default);

    Task<IReadOnlyList<DisciplinaSequencia>> ObterSequenciasPorCursoAsync(int cursoId, CancellationToken ct = default);
}

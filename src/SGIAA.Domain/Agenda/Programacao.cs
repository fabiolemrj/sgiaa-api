using SGIAA.Domain.Academico;
using SGIAA.Domain.Ambientes;
using SGIAA.Domain.Common;
using SGIAA.Domain.Enums;
using SGIAA.Domain.Instrutores;
using SGIAA.Domain.Turmas;

namespace SGIAA.Domain.Agenda;

/// <summary>Programação de aulas de uma disciplina em uma turma.</summary>
public class Programacao : BaseEntity
{
    public int CursoId { get; private set; }
    public int ModuloId { get; private set; }
    public int DisciplinaId { get; private set; }
    public int TurmaId { get; private set; }
    public int? InstrutorId { get; private set; }
    public int? AmbienteId { get; private set; }
    public DateOnly DataInicial { get; private set; }
    public DateOnly DataFinal { get; private set; }
    public List<DiaSemana> DiasSemana { get; private set; } = [];
    public TimeOnly HoraInicio { get; private set; }
    public TimeOnly HoraFim { get; private set; }

    public Curso Curso { get; private set; } = null!;
    public Disciplina Disciplina { get; private set; } = null!;
    public Turma Turma { get; private set; } = null!;
    public Instrutor? Instrutor { get; private set; }
    public Ambiente? Ambiente { get; private set; }

    public ICollection<Encontro> Encontros { get; private set; } = new List<Encontro>();

    private Programacao() { }

    public Programacao(
        int cursoId,
        int moduloId,
        int disciplinaId,
        int turmaId,
        int? instrutorId,
        int? ambienteId,
        DateOnly dataInicial,
        DateOnly dataFinal,
        IEnumerable<DiaSemana> diasSemana,
        TimeOnly horaInicio,
        TimeOnly horaFim)
    {
        Validar(dataInicial, dataFinal, horaInicio, horaFim);

        CursoId = cursoId;
        ModuloId = moduloId;
        DisciplinaId = disciplinaId;
        TurmaId = turmaId;
        InstrutorId = instrutorId;
        AmbienteId = ambienteId;
        DataInicial = dataInicial;
        DataFinal = dataFinal;
        DiasSemana = diasSemana.Distinct().OrderBy(d => d).ToList();
        HoraInicio = horaInicio;
        HoraFim = horaFim;
    }

    public void Atualizar(
        int? instrutorId,
        int? ambienteId,
        DateOnly dataInicial,
        DateOnly dataFinal,
        IEnumerable<DiaSemana> diasSemana,
        TimeOnly horaInicio,
        TimeOnly horaFim)
    {
        Validar(dataInicial, dataFinal, horaInicio, horaFim);

        InstrutorId = instrutorId;
        AmbienteId = ambienteId;
        DataInicial = dataInicial;
        DataFinal = dataFinal;
        DiasSemana = diasSemana.Distinct().OrderBy(d => d).ToList();
        HoraInicio = horaInicio;
        HoraFim = horaFim;
    }

    private static void Validar(DateOnly dataInicial, DateOnly dataFinal, TimeOnly horaInicio, TimeOnly horaFim)
    {
        if (dataFinal < dataInicial)
        {
            throw new ArgumentException("A data final deve ser igual ou posterior à data inicial.");
        }

        if (horaFim <= horaInicio)
        {
            throw new ArgumentException("A hora final deve ser posterior à hora inicial.");
        }
    }
}

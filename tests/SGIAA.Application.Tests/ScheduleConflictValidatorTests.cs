using SGIAA.Application.Agenda;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Domain.Academico;
using SGIAA.Domain.Agenda;
using SGIAA.Domain.Ambientes;
using SGIAA.Domain.Calendario;
using SGIAA.Domain.Enums;
using SGIAA.Domain.Instrutores;
using SGIAA.Domain.Turmas;

namespace SGIAA.Application.Tests;

public class ScheduleConflictValidatorTests
{
    private sealed class FakeCalendarioQueryRepository : ICalendarioQueryRepository
    {
        public Disciplina? Disciplina { get; set; }
        public Instrutor? Instrutor { get; set; }
        public Ambiente? Ambiente { get; set; }
        public Turma? Turma { get; set; }
        public StatusAptidao? Aptidao { get; set; }
        public List<InstrutorDisponibilidade> Disponibilidades { get; } = [];
        public List<Encontro> EncontrosInstrutor { get; } = [];
        public List<Encontro> EncontrosAmbiente { get; } = [];
        public List<FeriadoRecesso> Feriados { get; } = [];
        public List<Disciplina> Disciplinas { get; } = [];
        public List<DisciplinaSequencia> Sequencias { get; } = [];

        public Task<Disciplina?> ObterDisciplinaAsync(int disciplinaId, CancellationToken ct = default) => Task.FromResult(Disciplina);
        public Task<Instrutor?> ObterInstrutorAsync(int instrutorId, CancellationToken ct = default) => Task.FromResult(Instrutor);
        public Task<Ambiente?> ObterAmbienteAsync(int ambienteId, CancellationToken ct = default) => Task.FromResult(Ambiente);
        public Task<Turma?> ObterTurmaAsync(int turmaId, CancellationToken ct = default) => Task.FromResult(Turma);
        public Task<StatusAptidao?> ObterAptidaoAsync(int instrutorId, int disciplinaId, CancellationToken ct = default) => Task.FromResult(Aptidao);
        public Task<IReadOnlyList<InstrutorDisponibilidade>> ObterDisponibilidadesAsync(int instrutorId, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<InstrutorDisponibilidade>>(Disponibilidades);
        public Task<IReadOnlyList<Encontro>> ObterEncontrosInstrutorAsync(int instrutorId, DateOnly dataInicio, DateOnly dataFim, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Encontro>>(EncontrosInstrutor);
        public Task<IReadOnlyList<Encontro>> ObterEncontrosAmbienteAsync(int ambienteId, DateOnly dataInicio, DateOnly dataFim, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Encontro>>(EncontrosAmbiente);
        public Task<IReadOnlyList<FeriadoRecesso>> ObterFeriadosAsync(DateOnly dataInicio, DateOnly dataFim, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<FeriadoRecesso>>(Feriados);
        public Task<IReadOnlyList<Disciplina>> ObterDisciplinasPorCursoAsync(int cursoId, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Disciplina>>(Disciplinas);
        public Task<IReadOnlyList<DisciplinaSequencia>> ObterSequenciasPorCursoAsync(int cursoId, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<DisciplinaSequencia>>(Sequencias);
    }

    private static IntervaloTempo SegundaNoite() =>
        IntervaloTempo.De(new DateOnly(2026, 12, 14), new TimeOnly(19, 0), new TimeOnly(21, 0));

    [Fact]
    public async Task ValidarInstrutor_AptoDisponivelSemConflito_NaoRetornaErros()
    {
        var repo = new FakeCalendarioQueryRepository
        {
            Instrutor = new Instrutor("João"),
            Aptidao = StatusAptidao.Apto,
        };
        repo.Disponibilidades.Add(new InstrutorDisponibilidade(1, DiaSemana.Segunda, PeriodoDia.Noite,
            new TimeOnly(18, 0), new TimeOnly(22, 0)));

        var validator = new ScheduleConflictValidator(repo);

        var erros = await validator.ValidarInstrutorAsync(1, 10, [SegundaNoite()]);

        Assert.Empty(erros);
    }

    [Fact]
    public async Task ValidarInstrutor_NaoApto_RetornaErro()
    {
        var repo = new FakeCalendarioQueryRepository
        {
            Instrutor = new Instrutor("João"),
            Aptidao = StatusAptidao.NaoApto,
        };

        var validator = new ScheduleConflictValidator(repo);

        var erros = await validator.ValidarInstrutorAsync(1, 10, [SegundaNoite()]);

        Assert.Contains(erros, e => e.Contains("não está apto"));
    }

    [Fact]
    public async Task ValidarInstrutor_ComSobreposicao_RetornaConflito()
    {
        var repo = new FakeCalendarioQueryRepository
        {
            Instrutor = new Instrutor("João"),
            Aptidao = StatusAptidao.Apto,
        };
        repo.Disponibilidades.Add(new InstrutorDisponibilidade(1, DiaSemana.Segunda, PeriodoDia.Noite,
            new TimeOnly(18, 0), new TimeOnly(22, 0)));
        repo.EncontrosInstrutor.Add(new Encontro(1, new DateOnly(2026, 12, 14),
            new TimeOnly(20, 0), new TimeOnly(21, 0), 60));

        var validator = new ScheduleConflictValidator(repo);

        var erros = await validator.ValidarInstrutorAsync(1, 10, [SegundaNoite()]);

        Assert.Contains(erros, e => e.Contains("Conflito de horário"));
    }

    [Fact]
    public async Task ValidarInstrutor_IgnoraEncontrosDaPropriaProgramacao()
    {
        var repo = new FakeCalendarioQueryRepository
        {
            Instrutor = new Instrutor("João"),
            Aptidao = StatusAptidao.Apto,
        };
        repo.Disponibilidades.Add(new InstrutorDisponibilidade(1, DiaSemana.Segunda, PeriodoDia.Noite,
            new TimeOnly(18, 0), new TimeOnly(22, 0)));
        repo.EncontrosInstrutor.Add(new Encontro(7, new DateOnly(2026, 12, 14),
            new TimeOnly(20, 0), new TimeOnly(21, 0), 60));

        var validator = new ScheduleConflictValidator(repo);

        var erros = await validator.ValidarInstrutorAsync(1, 10, [SegundaNoite()], programacaoIdParaIgnorar: 7);

        Assert.Empty(erros);
    }

    [Fact]
    public async Task ValidarAmbiente_IgnoraEncontrosDaPropriaProgramacao()
    {
        var repo = new FakeCalendarioQueryRepository
        {
            Ambiente = new Ambiente("Sala 1", 30),
        };
        repo.EncontrosAmbiente.Add(new Encontro(7, new DateOnly(2026, 12, 14),
            new TimeOnly(20, 0), new TimeOnly(21, 0), 60));

        var validator = new ScheduleConflictValidator(repo);

        var erros = await validator.ValidarAmbienteAsync(1, 1, [SegundaNoite()], programacaoIdParaIgnorar: 7);

        Assert.Empty(erros);
    }
}

using System.Linq.Expressions;
using SGIAA.Application.Agenda;
using SGIAA.Application.Agenda.Dtos;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Domain.Academico;
using SGIAA.Domain.Agenda;
using SGIAA.Domain.Ambientes;
using SGIAA.Domain.Calendario;
using SGIAA.Domain.Common;
using SGIAA.Domain.Enums;
using SGIAA.Domain.Instrutores;
using SGIAA.Domain.Turmas;

namespace SGIAA.Application.Tests;

public class CalendarGenerationServiceTests
{
    private sealed class FakeProgramacaoRepository : IRepository<Programacao>
    {
        private readonly Dictionary<int, Programacao> _programacoes = [];
        private int _nextId = 1;

        public void Adicionar(Programacao programacao)
        {
            SetId(programacao, _nextId);
            _programacoes[_nextId] = programacao;
            _nextId++;
        }

        public Task<Programacao?> ObterPorIdAsync(int id, CancellationToken ct = default)
            => Task.FromResult(_programacoes.GetValueOrDefault(id));

        public Task<IReadOnlyList<Programacao>> ListarAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Programacao>>(_programacoes.Values.ToList());

        public Task<IReadOnlyList<Programacao>> ListarAsync(Expression<Func<Programacao, bool>> predicate, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Programacao>>(_programacoes.Values.Where(predicate.Compile()).ToList());

        public Task<Programacao> AdicionarAsync(Programacao entity, CancellationToken ct = default) => throw new NotImplementedException();
        public Task AdicionarVariosAsync(IEnumerable<Programacao> entities, CancellationToken ct = default) => throw new NotImplementedException();
        public Task RemoverAsync(Programacao entity, CancellationToken ct = default) => throw new NotImplementedException();
        public Task SalvarAsync(CancellationToken ct = default) => Task.CompletedTask;
    }

    private sealed class FakeEncontroRepository : IRepository<Encontro>
    {
        private readonly Dictionary<int, Encontro> _encontros = [];
        private int _nextId = 1;
        public List<Encontro> Adicionados { get; } = [];

        public void AdicionarExistente(Encontro encontro)
        {
            SetId(encontro, _nextId);
            _encontros[_nextId] = encontro;
            _nextId++;
        }

        public Task<Encontro?> ObterPorIdAsync(int id, CancellationToken ct = default)
            => Task.FromResult(_encontros.GetValueOrDefault(id));

        public Task<IReadOnlyList<Encontro>> ListarAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Encontro>>(_encontros.Values.ToList());

        public Task<IReadOnlyList<Encontro>> ListarAsync(Expression<Func<Encontro, bool>> predicate, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Encontro>>(_encontros.Values.Where(predicate.Compile()).ToList());

        public Task<Encontro> AdicionarAsync(Encontro entity, CancellationToken ct = default) => throw new NotImplementedException();

        public Task AdicionarVariosAsync(IEnumerable<Encontro> entities, CancellationToken ct = default)
        {
            Adicionados.AddRange(entities);
            return Task.CompletedTask;
        }

        public Task RemoverAsync(Encontro entity, CancellationToken ct = default) => throw new NotImplementedException();
        public Task SalvarAsync(CancellationToken ct = default) => Task.CompletedTask;
    }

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

    private static void SetId(BaseEntity entity, int id)
        => typeof(BaseEntity).GetProperty("Id")!.SetValue(entity, id);

    private static Disciplina CriarDisciplina(int id, int cargaHoras, int? duracaoPadrao)
    {
        var disciplina = new Disciplina(1, "Matemática", cargaHoras, null, duracaoPadrao, null);
        SetId(disciplina, id);
        return disciplina;
    }

    private static Programacao CriarProgramacao(int id, int disciplinaId)
    {
        var programacao = new Programacao(
            1, 1, disciplinaId, 1, null, null,
            new DateOnly(2026, 12, 14), new DateOnly(2026, 12, 20),
            [DiaSemana.Segunda, DiaSemana.Quarta],
            new TimeOnly(19, 0), new TimeOnly(20, 0));
        SetId(programacao, id);
        return programacao;
    }

    [Fact]
    public async Task ConfirmarGeracao_SemConflitos_PersisteEncontros()
    {
        var programacoes = new FakeProgramacaoRepository();
        var encontros = new FakeEncontroRepository();
        var query = new FakeCalendarioQueryRepository { Disciplina = CriarDisciplina(10, 2, 60) };
        var programacao = CriarProgramacao(1, 10);
        programacoes.Adicionar(programacao);

        var servico = new CalendarGenerationService(programacoes, encontros, query, new ScheduleConflictValidator(query));

        var resultado = await servico.ConfirmarGeracaoAsync(1);

        Assert.Equal(2, resultado.EncontrosGerados);
        Assert.Equal(2, encontros.Adicionados.Count);
    }

    [Fact]
    public async Task ConfirmarGeracao_ComConflito_LancaConflito()
    {
        var programacoes = new FakeProgramacaoRepository();
        var encontros = new FakeEncontroRepository();
        var query = new FakeCalendarioQueryRepository
        {
            Disciplina = CriarDisciplina(10, 2, 60),
            Instrutor = new Instrutor("João"),
            Aptidao = StatusAptidao.NaoApto,
        };

        var programacao = CriarProgramacaoComInstrutor(1, 10, 1);
        programacoes.Adicionar(programacao);

        var servico = new CalendarGenerationService(programacoes, encontros, query, new ScheduleConflictValidator(query));

        await Assert.ThrowsAsync<ConflitoException>(() => servico.ConfirmarGeracaoAsync(1));
    }

    [Fact]
    public async Task ConfirmarGeracao_JaPossuiEncontros_LancaConflitoSemDuplicar()
    {
        var programacoes = new FakeProgramacaoRepository();
        var encontros = new FakeEncontroRepository();
        var query = new FakeCalendarioQueryRepository { Disciplina = CriarDisciplina(10, 2, 60) };
        var programacao = CriarProgramacao(1, 10);
        programacoes.Adicionar(programacao);

        encontros.AdicionarExistente(
            new Encontro(1, new DateOnly(2026, 12, 14), new TimeOnly(19, 0), new TimeOnly(20, 0), 60));

        var servico = new CalendarGenerationService(programacoes, encontros, query, new ScheduleConflictValidator(query));

        await Assert.ThrowsAsync<ConflitoException>(() => servico.ConfirmarGeracaoAsync(1));
        Assert.Empty(encontros.Adicionados);
    }

    [Fact]
    public async Task RecalcularPrevia_PreservaRealizadosERecalculaFuturos()
    {
        var programacoes = new FakeProgramacaoRepository();
        var encontros = new FakeEncontroRepository();
        var query = new FakeCalendarioQueryRepository { Disciplina = CriarDisciplina(10, 4, 60) };
        var programacao = new Programacao(
            1, 1, 10, 1, null, null,
            new DateOnly(2026, 12, 14), new DateOnly(2026, 12, 31),
            [DiaSemana.Segunda, DiaSemana.Quarta],
            new TimeOnly(19, 0), new TimeOnly(20, 0));
        SetId(programacao, 1);
        programacoes.Adicionar(programacao);

        var realizado = new Encontro(1, new DateOnly(2026, 12, 14), new TimeOnly(19, 0), new TimeOnly(20, 0), 60);
        realizado.MarcarRealizada();
        encontros.AdicionarExistente(realizado);

        var futuro = new Encontro(1, new DateOnly(2026, 12, 16), new TimeOnly(19, 0), new TimeOnly(20, 0), 60);
        encontros.AdicionarExistente(futuro);

        var servico = new CalendarGenerationService(programacoes, encontros, query, new ScheduleConflictValidator(query));

        var resultado = await servico.RecalcularPreviaAsync(1);

        Assert.Equal(1, resultado.EncontrosRealizadosPreservados);
        Assert.Equal(1, resultado.EncontrosFuturosSubstituidos);
        Assert.True(resultado.Completa);
        Assert.Equal(3, resultado.EncontrosFuturos.Count);
    }

    [Fact]
    public async Task RecalcularPrevia_IgnoraConflitosComEncontrosDaPropriaProgramacao()
    {
        var programacoes = new FakeProgramacaoRepository();
        var encontros = new FakeEncontroRepository();
        var query = new FakeCalendarioQueryRepository
        {
            Disciplina = CriarDisciplina(10, 4, 60),
            Instrutor = new Instrutor("João"),
            Aptidao = StatusAptidao.Apto,
            Ambiente = new Ambiente("Sala 1", 30),
        };
        query.Disponibilidades.Add(new InstrutorDisponibilidade(1, DiaSemana.Segunda, PeriodoDia.Noite,
            new TimeOnly(18, 0), new TimeOnly(22, 0)));
        query.Disponibilidades.Add(new InstrutorDisponibilidade(1, DiaSemana.Quarta, PeriodoDia.Noite,
            new TimeOnly(18, 0), new TimeOnly(22, 0)));

        var programacao = new Programacao(
            1, 1, 10, 1, 1, 1,
            new DateOnly(2026, 12, 14), new DateOnly(2026, 12, 31),
            [DiaSemana.Segunda, DiaSemana.Quarta],
            new TimeOnly(19, 0), new TimeOnly(20, 0));
        SetId(programacao, 1);
        programacoes.Adicionar(programacao);

        var realizado = new Encontro(1, new DateOnly(2026, 12, 14), new TimeOnly(19, 0), new TimeOnly(20, 0), 60, 1, 1);
        realizado.MarcarRealizada();
        encontros.AdicionarExistente(realizado);

        var futuro = new Encontro(1, new DateOnly(2026, 12, 16), new TimeOnly(19, 0), new TimeOnly(20, 0), 60, 1, 1);
        encontros.AdicionarExistente(futuro);
        query.EncontrosInstrutor.Add(futuro);
        query.EncontrosAmbiente.Add(futuro);

        var servico = new CalendarGenerationService(programacoes, encontros, query, new ScheduleConflictValidator(query));

        var resultado = await servico.RecalcularPreviaAsync(1);

        Assert.True(resultado.Completa);
        Assert.Empty(resultado.Erros);
    }

    [Fact]
    public async Task RecalcularPrevia_BloqueiaEncontrosEmFeriadoComIntervalo()
    {
        var programacoes = new FakeProgramacaoRepository();
        var encontros = new FakeEncontroRepository();
        var query = new FakeCalendarioQueryRepository { Disciplina = CriarDisciplina(10, 8, 60) };
        query.Feriados.Add(new FeriadoRecesso("Confraternização",
            new DateOnly(2026, 12, 30), new DateOnly(2027, 1, 1)));

        var programacao = new Programacao(
            1, 1, 10, 1, null, null,
            new DateOnly(2026, 12, 14), new DateOnly(2027, 1, 15),
            [DiaSemana.Segunda, DiaSemana.Quarta],
            new TimeOnly(19, 0), new TimeOnly(20, 0));
        SetId(programacao, 1);
        programacoes.Adicionar(programacao);

        var servico = new CalendarGenerationService(programacoes, encontros, query, new ScheduleConflictValidator(query));

        var resultado = await servico.RecalcularPreviaAsync(1);

        Assert.True(resultado.Completa);
        Assert.Equal(8, resultado.EncontrosFuturos.Count);
        Assert.DoesNotContain(resultado.EncontrosFuturos, e => e.Data == new DateOnly(2026, 12, 30));
    }

    private static Programacao CriarProgramacaoComInstrutor(int id, int disciplinaId, int instrutorId)
    {
        var programacao = new Programacao(
            1, 1, disciplinaId, 1, instrutorId, null,
            new DateOnly(2026, 12, 14), new DateOnly(2026, 12, 20),
            [DiaSemana.Segunda, DiaSemana.Quarta],
            new TimeOnly(19, 0), new TimeOnly(20, 0));
        SetId(programacao, id);
        return programacao;
    }

    [Fact]
    public async Task RecalcularPrevia_PreservaCanceladoEBloqueiaDataCancelada()
    {
        var programacoes = new FakeProgramacaoRepository();
        var encontros = new FakeEncontroRepository();
        var query = new FakeCalendarioQueryRepository { Disciplina = CriarDisciplina(10, 3, 60) };
        var programacao = new Programacao(
            1, 1, 10, 1, null, null,
            new DateOnly(2026, 12, 14), new DateOnly(2027, 1, 31),
            [DiaSemana.Segunda, DiaSemana.Quarta],
            new TimeOnly(19, 0), new TimeOnly(20, 0));
        SetId(programacao, 1);
        programacoes.Adicionar(programacao);

        encontros.AdicionarExistente(new Encontro(1, new DateOnly(2026, 12, 14), new TimeOnly(19, 0), new TimeOnly(20, 0), 60));
        var cancelado = new Encontro(1, new DateOnly(2026, 12, 16), new TimeOnly(19, 0), new TimeOnly(20, 0), 60);
        cancelado.MarcarCancelada();
        encontros.AdicionarExistente(cancelado);
        encontros.AdicionarExistente(new Encontro(1, new DateOnly(2026, 12, 21), new TimeOnly(19, 0), new TimeOnly(20, 0), 60));

        var servico = new CalendarGenerationService(programacoes, encontros, query, new ScheduleConflictValidator(query));

        var resultado = await servico.RecalcularPreviaAsync(1);

        Assert.Equal(1, resultado.EncontrosCanceladosPreservados);
        Assert.Equal(2, resultado.EncontrosFuturos.Count);
        Assert.Equal(
            [new DateOnly(2026, 12, 14), new DateOnly(2026, 12, 21)],
            resultado.EncontrosFuturos.Select(e => e.Data).ToArray());
        Assert.DoesNotContain(resultado.EncontrosFuturos, e => e.Data == new DateOnly(2026, 12, 16));
    }

    [Fact]
    public async Task RecalcularPrevia_RepondoCargaCancelada_MantemCargaTotal()
    {
        var programacoes = new FakeProgramacaoRepository();
        var encontros = new FakeEncontroRepository();
        var query = new FakeCalendarioQueryRepository { Disciplina = CriarDisciplina(10, 3, 60) };
        var programacao = new Programacao(
            1, 1, 10, 1, null, null,
            new DateOnly(2026, 12, 14), new DateOnly(2027, 1, 31),
            [DiaSemana.Segunda, DiaSemana.Quarta],
            new TimeOnly(19, 0), new TimeOnly(20, 0));
        SetId(programacao, 1);
        programacoes.Adicionar(programacao);

        encontros.AdicionarExistente(new Encontro(1, new DateOnly(2026, 12, 14), new TimeOnly(19, 0), new TimeOnly(20, 0), 60));
        var cancelado = new Encontro(1, new DateOnly(2026, 12, 16), new TimeOnly(19, 0), new TimeOnly(20, 0), 60);
        cancelado.MarcarCancelada();
        encontros.AdicionarExistente(cancelado);
        encontros.AdicionarExistente(new Encontro(1, new DateOnly(2026, 12, 21), new TimeOnly(19, 0), new TimeOnly(20, 0), 60));

        var servico = new CalendarGenerationService(programacoes, encontros, query, new ScheduleConflictValidator(query));

        var resultado = await servico.RecalcularPreviaAsync(1, new OpcoesRecalculo(ReporCargaCancelada: true));

        Assert.Equal(3, resultado.EncontrosFuturos.Count);
        Assert.Equal(180, resultado.EncontrosFuturos.Sum(e => e.DuracaoMinutos));
        Assert.Equal(
            [new DateOnly(2026, 12, 14), new DateOnly(2026, 12, 21), new DateOnly(2026, 12, 23)],
            resultado.EncontrosFuturos.Select(e => e.Data).ToArray());
    }

    [Fact]
    public async Task RecalcularPrevia_CancelamentoDoUltimoEncontro_ReduzPeriodoOcupado()
    {
        var programacoes = new FakeProgramacaoRepository();
        var encontros = new FakeEncontroRepository();
        var query = new FakeCalendarioQueryRepository { Disciplina = CriarDisciplina(10, 3, 60) };
        var programacao = new Programacao(
            1, 1, 10, 1, null, null,
            new DateOnly(2026, 12, 14), new DateOnly(2027, 1, 31),
            [DiaSemana.Segunda, DiaSemana.Quarta],
            new TimeOnly(19, 0), new TimeOnly(20, 0));
        SetId(programacao, 1);
        programacoes.Adicionar(programacao);

        encontros.AdicionarExistente(new Encontro(1, new DateOnly(2026, 12, 14), new TimeOnly(19, 0), new TimeOnly(20, 0), 60));
        encontros.AdicionarExistente(new Encontro(1, new DateOnly(2026, 12, 16), new TimeOnly(19, 0), new TimeOnly(20, 0), 60));
        var cancelado = new Encontro(1, new DateOnly(2026, 12, 21), new TimeOnly(19, 0), new TimeOnly(20, 0), 60);
        cancelado.MarcarCancelada();
        encontros.AdicionarExistente(cancelado);

        var servico = new CalendarGenerationService(programacoes, encontros, query, new ScheduleConflictValidator(query));

        var resultado = await servico.RecalcularPreviaAsync(1);

        Assert.Equal(2, resultado.EncontrosFuturos.Count);
        Assert.Equal(new DateOnly(2026, 12, 16), resultado.UltimaDataOcupada);
        Assert.Equal(
            [new DateOnly(2026, 12, 14), new DateOnly(2026, 12, 16)],
            resultado.EncontrosFuturos.Select(e => e.Data).ToArray());
    }

    [Fact]
    public async Task RecalcularPrevia_DataInicioMinima_AntecipaEncontros()
    {
        var programacoes = new FakeProgramacaoRepository();
        var encontros = new FakeEncontroRepository();
        var query = new FakeCalendarioQueryRepository { Disciplina = CriarDisciplina(10, 2, 60) };
        var programacao = new Programacao(
            1, 1, 10, 1, null, null,
            new DateOnly(2026, 12, 21), new DateOnly(2026, 12, 31),
            [DiaSemana.Segunda, DiaSemana.Quarta],
            new TimeOnly(19, 0), new TimeOnly(20, 0));
        SetId(programacao, 1);
        programacoes.Adicionar(programacao);

        var servico = new CalendarGenerationService(programacoes, encontros, query, new ScheduleConflictValidator(query));

        var resultado = await servico.RecalcularPreviaAsync(
            1, new OpcoesRecalculo(DataInicioMinima: new DateOnly(2026, 12, 14)));

        Assert.Equal(
            [new DateOnly(2026, 12, 14), new DateOnly(2026, 12, 16)],
            resultado.EncontrosFuturos.Select(e => e.Data).ToArray());
        Assert.Equal(new DateOnly(2026, 12, 14), resultado.NovaDataInicial);
    }

    [Fact]
    public async Task GerarPrevia_DisciplinaSubsequenteAntesDoTerminoDaAnterior_RetornaErroDeSequencia()
    {
        var programacoes = new FakeProgramacaoRepository();
        var encontros = new FakeEncontroRepository();
        var query = new FakeCalendarioQueryRepository { Disciplina = CriarDisciplina(20, 2, 60) };
        query.Sequencias.Add(new DisciplinaSequencia(1, 10, 1));
        query.Sequencias.Add(new DisciplinaSequencia(1, 20, 2));

        var anterior = CriarProgramacao(1, 10);
        var posterior = CriarProgramacao(2, 20);
        programacoes.Adicionar(anterior);
        programacoes.Adicionar(posterior);
        encontros.AdicionarExistente(new Encontro(1, new DateOnly(2026, 12, 14), new TimeOnly(19, 0), new TimeOnly(20, 0), 60));
        encontros.AdicionarExistente(new Encontro(1, new DateOnly(2026, 12, 16), new TimeOnly(19, 0), new TimeOnly(20, 0), 60));

        var servico = new CalendarGenerationService(programacoes, encontros, query, new ScheduleConflictValidator(query));

        var resultado = await servico.GerarPreviaAsync(2);

        Assert.Contains(resultado.Erros, e => e.Contains("deve iniciar"));
    }

    [Fact]
    public async Task RecalcularPrevia_EncontroFixo_PreservaDataFixaERecalculaDemais()
    {
        var programacoes = new FakeProgramacaoRepository();
        var encontros = new FakeEncontroRepository();
        var query = new FakeCalendarioQueryRepository { Disciplina = CriarDisciplina(10, 3, 60) };
        var programacao = new Programacao(
            1, 1, 10, 1, null, null,
            new DateOnly(2026, 12, 14), new DateOnly(2027, 1, 31),
            [DiaSemana.Segunda, DiaSemana.Quarta],
            new TimeOnly(19, 0), new TimeOnly(20, 0));
        SetId(programacao, 1);
        programacoes.Adicionar(programacao);

        encontros.AdicionarExistente(new Encontro(1, new DateOnly(2026, 12, 14), new TimeOnly(19, 0), new TimeOnly(20, 0), 60));
        var fixado = new Encontro(1, new DateOnly(2026, 12, 14), new TimeOnly(19, 0), new TimeOnly(20, 0), 60);
        fixado.Fixar();
        encontros.AdicionarExistente(fixado);
        encontros.AdicionarExistente(new Encontro(1, new DateOnly(2026, 12, 21), new TimeOnly(19, 0), new TimeOnly(20, 0), 60));

        var servico = new CalendarGenerationService(programacoes, encontros, query, new ScheduleConflictValidator(query));

        var resultado = await servico.RecalcularPreviaAsync(1);

        Assert.Equal(1, resultado.EncontrosFixadosPreservados);
        Assert.Equal(2, resultado.EncontrosFuturosSubstituidos);
        Assert.Equal(
            [new DateOnly(2026, 12, 16), new DateOnly(2026, 12, 21)],
            resultado.EncontrosFuturos.Select(e => e.Data).ToArray());
        Assert.Equal(new DateOnly(2026, 12, 21), resultado.UltimaDataOcupada);
    }

    [Fact]
    public async Task RecalcularPrevia_DoisEncontrosFixadosSobrepostos_RetornaErro()
    {
        var programacoes = new FakeProgramacaoRepository();
        var encontros = new FakeEncontroRepository();
        var query = new FakeCalendarioQueryRepository { Disciplina = CriarDisciplina(10, 3, 60) };
        var programacao = new Programacao(
            1, 1, 10, 1, null, null,
            new DateOnly(2026, 12, 14), new DateOnly(2027, 1, 31),
            [DiaSemana.Segunda, DiaSemana.Quarta],
            new TimeOnly(19, 0), new TimeOnly(20, 0));
        SetId(programacao, 1);
        programacoes.Adicionar(programacao);

        var primeiro = new Encontro(1, new DateOnly(2026, 12, 14), new TimeOnly(19, 0), new TimeOnly(20, 0), 60);
        primeiro.Fixar();
        encontros.AdicionarExistente(primeiro);
        var segundo = new Encontro(1, new DateOnly(2026, 12, 14), new TimeOnly(19, 0), new TimeOnly(20, 0), 60);
        segundo.Fixar();
        encontros.AdicionarExistente(segundo);

        var servico = new CalendarGenerationService(programacoes, encontros, query, new ScheduleConflictValidator(query));

        var resultado = await servico.RecalcularPreviaAsync(1);

        Assert.Contains(resultado.Erros, e => e.Contains("se sobrep"));
    }
}

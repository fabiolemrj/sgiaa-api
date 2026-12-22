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

public class ProgramacaoServiceTests
{
    private sealed class FakeProgramacaoRepository : IRepository<Programacao>
    {
        private readonly Dictionary<int, Programacao> _programacoes = [];
        private int _nextId = 1;

        public void AdicionarExistente(Programacao programacao)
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

        public Task<Programacao> AdicionarAsync(Programacao entity, CancellationToken ct = default)
        {
            AdicionarExistente(entity);
            return Task.FromResult(entity);
        }

        public Task AdicionarVariosAsync(IEnumerable<Programacao> entities, CancellationToken ct = default)
            => throw new NotImplementedException();

        public Task RemoverAsync(Programacao entity, CancellationToken ct = default)
            => throw new NotImplementedException();

        public Task SalvarAsync(CancellationToken ct = default) => Task.CompletedTask;
    }

    private sealed class FakeCalendarioQueryRepository : ICalendarioQueryRepository
    {
        public Instrutor? Instrutor { get; set; }
        public StatusAptidao? Aptidao { get; set; }

        public Task<Instrutor?> ObterInstrutorAsync(int instrutorId, CancellationToken ct = default) => Task.FromResult(Instrutor);
        public Task<StatusAptidao?> ObterAptidaoAsync(int instrutorId, int disciplinaId, CancellationToken ct = default) => Task.FromResult(Aptidao);

        public Task<Disciplina?> ObterDisciplinaAsync(int disciplinaId, CancellationToken ct = default)
            => throw new NotImplementedException();
        public Task<Ambiente?> ObterAmbienteAsync(int ambienteId, CancellationToken ct = default)
            => throw new NotImplementedException();
        public Task<Turma?> ObterTurmaAsync(int turmaId, CancellationToken ct = default)
            => throw new NotImplementedException();
        public Task<IReadOnlyList<InstrutorDisponibilidade>> ObterDisponibilidadesAsync(int instrutorId, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<InstrutorDisponibilidade>>([]);
        public Task<IReadOnlyList<Encontro>> ObterEncontrosInstrutorAsync(int instrutorId, DateOnly dataInicio, DateOnly dataFim, CancellationToken ct = default)
            => throw new NotImplementedException();
        public Task<IReadOnlyList<Encontro>> ObterEncontrosAmbienteAsync(int ambienteId, DateOnly dataInicio, DateOnly dataFim, CancellationToken ct = default)
            => throw new NotImplementedException();
        public Task<IReadOnlyList<FeriadoRecesso>> ObterFeriadosAsync(DateOnly dataInicio, DateOnly dataFim, CancellationToken ct = default)
            => throw new NotImplementedException();
        public Task<IReadOnlyList<Disciplina>> ObterDisciplinasPorCursoAsync(int cursoId, CancellationToken ct = default)
            => throw new NotImplementedException();
        public Task<IReadOnlyList<DisciplinaSequencia>> ObterSequenciasPorCursoAsync(int cursoId, CancellationToken ct = default)
            => throw new NotImplementedException();
    }

    private static void SetId(BaseEntity entity, int id)
        => typeof(BaseEntity).GetProperty("Id")!.SetValue(entity, id);

    private static CriarProgramacaoRequest CriarRequest(int? instrutorId) => new(
        1,
        1,
        10,
        1,
        instrutorId,
        null,
        new DateOnly(2026, 12, 14),
        new DateOnly(2026, 12, 20),
        [DiaSemana.Segunda, DiaSemana.Quarta],
        new TimeOnly(19, 0),
        new TimeOnly(21, 0));

    private static Programacao CriarProgramacao(int id, int? instrutorId)
    {
        var programacao = new Programacao(
            1,
            1,
            10,
            1,
            instrutorId,
            null,
            new DateOnly(2026, 12, 14),
            new DateOnly(2026, 12, 20),
            [DiaSemana.Segunda, DiaSemana.Quarta],
            new TimeOnly(19, 0),
            new TimeOnly(21, 0));
        SetId(programacao, id);
        return programacao;
    }

    private static AtualizarProgramacaoRequest AtualizarRequest(Programacao programacao, int? instrutorId) => new(
        instrutorId,
        programacao.AmbienteId,
        programacao.DataInicial,
        programacao.DataFinal,
        programacao.DiasSemana,
        programacao.HoraInicio,
        programacao.HoraFim);

    [Fact]
    public async Task CriarAsync_InstrutorNaoApto_NaoPersisteProgramacao()
    {
        var programacoes = new FakeProgramacaoRepository();
        var query = new FakeCalendarioQueryRepository
        {
            Instrutor = new Instrutor("João"),
            Aptidao = StatusAptidao.NaoApto,
        };
        var service = new ProgramacaoService(programacoes, new ScheduleConflictValidator(query));

        var excecao = await Assert.ThrowsAsync<ValidacaoException>(
            () => service.CriarAsync(CriarRequest(1)));

        Assert.Contains("não está apto", excecao.Message);
        Assert.Empty(await programacoes.ListarAsync());
    }

    [Fact]
    public async Task CriarAsync_InstrutorSemAptidao_Cadastrada_NaoPersisteProgramacao()
    {
        var programacoes = new FakeProgramacaoRepository();
        var query = new FakeCalendarioQueryRepository { Instrutor = new Instrutor("João") };
        var service = new ProgramacaoService(programacoes, new ScheduleConflictValidator(query));

        await Assert.ThrowsAsync<ValidacaoException>(() => service.CriarAsync(CriarRequest(1)));

        Assert.Empty(await programacoes.ListarAsync());
    }

    [Fact]
    public async Task CriarAsync_InstrutorApto_PersisteProgramacao()
    {
        var programacoes = new FakeProgramacaoRepository();
        var query = new FakeCalendarioQueryRepository
        {
            Instrutor = new Instrutor("João"),
            Aptidao = StatusAptidao.Apto,
        };
        var service = new ProgramacaoService(programacoes, new ScheduleConflictValidator(query));

        var resposta = await service.CriarAsync(CriarRequest(1));

        Assert.Equal(1, resposta.InstrutorId);
        Assert.Single(await programacoes.ListarAsync());
    }

    [Fact]
    public async Task CriarAsync_SemInstrutor_NaoExigeHabilitacao()
    {
        var programacoes = new FakeProgramacaoRepository();
        var query = new FakeCalendarioQueryRepository();
        var service = new ProgramacaoService(programacoes, new ScheduleConflictValidator(query));

        var resposta = await service.CriarAsync(CriarRequest(null));

        Assert.Null(resposta.InstrutorId);
        Assert.Single(await programacoes.ListarAsync());
    }

    [Fact]
    public async Task AtualizarAsync_TrocarParaInstrutorNaoApto_LancaValidacao()
    {
        var programacoes = new FakeProgramacaoRepository();
        var programacao = CriarProgramacao(1, null);
        programacoes.AdicionarExistente(programacao);

        var query = new FakeCalendarioQueryRepository
        {
            Instrutor = new Instrutor("João"),
            Aptidao = StatusAptidao.Pendente,
        };
        var service = new ProgramacaoService(programacoes, new ScheduleConflictValidator(query));

        await Assert.ThrowsAsync<ValidacaoException>(
            () => service.AtualizarAsync(1, AtualizarRequest(programacao, 1)));

        Assert.Null(programacao.InstrutorId);
    }

    [Fact]
    public async Task AtualizarAsync_ManterInstrutorAtualSemHabilitacao_NaoValidaHabilitacao()
    {
        var programacoes = new FakeProgramacaoRepository();
        var programacao = CriarProgramacao(1, 1);
        programacoes.AdicionarExistente(programacao);

        var query = new FakeCalendarioQueryRepository
        {
            Instrutor = new Instrutor("João"),
            Aptidao = StatusAptidao.NaoApto,
        };
        var service = new ProgramacaoService(programacoes, new ScheduleConflictValidator(query));

        await service.AtualizarAsync(1, AtualizarRequest(programacao, 1));

        Assert.Equal(1, programacao.InstrutorId);
    }
}

using System.Linq.Expressions;
using SGIAA.Application.Agenda;
using SGIAA.Application.Agenda.Dtos;
using SGIAA.Application.Contracts.Identity;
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

public class EncontroServiceTests
{
    private sealed class FakeRepository<T> : IRepository<T> where T : BaseEntity
    {
        private readonly Dictionary<int, T> _items = [];
        private int _nextId = 1;

        public void AdicionarExistente(T entity)
        {
            typeof(BaseEntity).GetProperty("Id")!.SetValue(entity, _nextId);
            _items[_nextId] = entity;
            _nextId++;
        }

        public Task<T?> ObterPorIdAsync(int id, CancellationToken ct = default)
            => Task.FromResult(_items.GetValueOrDefault(id));

        public Task<IReadOnlyList<T>> ListarAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<T>>(_items.Values.ToList());

        public Task<IReadOnlyList<T>> ListarAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<T>>(_items.Values.Where(predicate.Compile()).ToList());

        public Task<T> AdicionarAsync(T entity, CancellationToken ct = default)
        {
            AdicionarExistente(entity);
            return Task.FromResult(entity);
        }

        public Task AdicionarVariosAsync(IEnumerable<T> entities, CancellationToken ct = default)
            => throw new NotImplementedException();

        public Task RemoverAsync(T entity, CancellationToken ct = default)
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

    private sealed class FakeUsuarioContexto : IUsuarioContextoService
    {
        public int? UsuarioId => null;
        public string? UsuarioNome => null;
    }

    private static Programacao CriarProgramacao(int id)
    {
        var programacao = new Programacao(
            1,
            1,
            10,
            1,
            null,
            null,
            new DateOnly(2026, 12, 14),
            new DateOnly(2026, 12, 20),
            [DiaSemana.Segunda, DiaSemana.Quarta],
            new TimeOnly(19, 0),
            new TimeOnly(21, 0));
        typeof(BaseEntity).GetProperty("Id")!.SetValue(programacao, id);
        return programacao;
    }

    private static Encontro CriarEncontro(int id, int programacaoId, int? instrutorId)
    {
        var encontro = new Encontro(
            programacaoId,
            new DateOnly(2026, 12, 14),
            new TimeOnly(19, 0),
            new TimeOnly(21, 0),
            120,
            instrutorId);
        typeof(BaseEntity).GetProperty("Id")!.SetValue(encontro, id);
        return encontro;
    }

    private static CriarEncontroRequest CriarRequest(int programacaoId, int? instrutorId) => new(
        programacaoId,
        new DateOnly(2026, 12, 16),
        new TimeOnly(19, 0),
        new TimeOnly(21, 0),
        120,
        instrutorId);

    [Fact]
    public async Task CriarAsync_InstrutorNaoApto_NaoPersisteEncontro()
    {
        var encontros = new FakeRepository<Encontro>();
        var programacoes = new FakeRepository<Programacao>();
        programacoes.AdicionarExistente(CriarProgramacao(1));
        var query = new FakeCalendarioQueryRepository
        {
            Instrutor = new Instrutor("João"),
            Aptidao = StatusAptidao.NaoApto,
        };
        var reorganizacao = new FakeReorganizacaoService();
        var service = new EncontroService(
            encontros,
            new FakeRepository<EncontroHistorico>(),
            programacoes,
            new FakeUsuarioContexto(),
            new ScheduleConflictValidator(query),
            new FakeUnitOfWork(),
            new FakeIdempotenciaRepository(),
            reorganizacao);

        var excecao = await Assert.ThrowsAsync<ValidacaoException>(
            () => service.CriarAsync(CriarRequest(1, 1)));

        Assert.Contains("não está apto", excecao.Message);
        Assert.Empty(await encontros.ListarAsync());
    }

    [Fact]
    public async Task CriarAsync_InstrutorApto_PersisteEncontro()
    {
        var encontros = new FakeRepository<Encontro>();
        var programacoes = new FakeRepository<Programacao>();
        programacoes.AdicionarExistente(CriarProgramacao(1));
        var query = new FakeCalendarioQueryRepository
        {
            Instrutor = new Instrutor("João"),
            Aptidao = StatusAptidao.Apto,
        };
        var reorganizacao = new FakeReorganizacaoService();
        var service = new EncontroService(
            encontros,
            new FakeRepository<EncontroHistorico>(),
            programacoes,
            new FakeUsuarioContexto(),
            new ScheduleConflictValidator(query),
            new FakeUnitOfWork(),
            new FakeIdempotenciaRepository(),
            reorganizacao);

        var resposta = await service.CriarAsync(CriarRequest(1, 1));

        Assert.Equal(1, resposta.InstrutorId);
        Assert.Single(await encontros.ListarAsync());
    }

    [Fact]
    public async Task RemanejarAsync_TrocarParaInstrutorNaoApto_LancaValidacao()
    {
        var encontros = new FakeRepository<Encontro>();
        var encontro = CriarEncontro(1, 1, null);
        encontros.AdicionarExistente(encontro);
        var programacoes = new FakeRepository<Programacao>();
        programacoes.AdicionarExistente(CriarProgramacao(1));
        var query = new FakeCalendarioQueryRepository
        {
            Instrutor = new Instrutor("João"),
            Aptidao = StatusAptidao.Pendente,
        };
        var reorganizacao = new FakeReorganizacaoService();
        var service = new EncontroService(
            encontros,
            new FakeRepository<EncontroHistorico>(),
            programacoes,
            new FakeUsuarioContexto(),
            new ScheduleConflictValidator(query),
            new FakeUnitOfWork(),
            new FakeIdempotenciaRepository(),
            reorganizacao);

        var request = new AtualizarEncontroRequest(
            new DateOnly(2026, 12, 16),
            new TimeOnly(19, 0),
            new TimeOnly(21, 0),
            1);

        await Assert.ThrowsAsync<ValidacaoException>(() => service.RemanejarAsync(1, request));

        Assert.Null(encontro.InstrutorId);
    }

    [Fact]
    public async Task RemanejarAsync_ManterInstrutorAtualSemHabilitacao_NaoValidaHabilitacao()
    {
        var encontros = new FakeRepository<Encontro>();
        var encontro = CriarEncontro(1, 1, 1);
        encontros.AdicionarExistente(encontro);
        var programacoes = new FakeRepository<Programacao>();
        programacoes.AdicionarExistente(CriarProgramacao(1));
        var query = new FakeCalendarioQueryRepository
        {
            Instrutor = new Instrutor("João"),
            Aptidao = StatusAptidao.NaoApto,
        };
        var reorganizacao = new FakeReorganizacaoService();
        var service = new EncontroService(
            encontros,
            new FakeRepository<EncontroHistorico>(),
            programacoes,
            new FakeUsuarioContexto(),
            new ScheduleConflictValidator(query),
            new FakeUnitOfWork(),
            new FakeIdempotenciaRepository(),
            reorganizacao);

        var request = new AtualizarEncontroRequest(
            new DateOnly(2026, 12, 16),
            new TimeOnly(19, 0),
            new TimeOnly(21, 0),
            1);

        await service.RemanejarAsync(1, request);

        Assert.Equal(1, encontro.InstrutorId);
    }

    private sealed class FakeUnitOfWork : IUnitOfWork
    {
        public async Task<T> ExecutarEmTransacaoAsync<T>(Func<Task<T>> operacao, CancellationToken ct = default)
            => await operacao();

        public async Task ExecutarEmTransacaoAsync(Func<Task> operacao, CancellationToken ct = default)
            => await operacao();
    }

    private sealed class FakeIdempotenciaRepository : IIdempotenciaRepository
    {
        private readonly HashSet<string> _chaves = [];

        public Task<bool> RegistrarAsync(string chave, string endpoint, CancellationToken ct = default)
            => Task.FromResult(_chaves.Add($"{endpoint}|{chave}"));
    }

    private sealed class FakeReorganizacaoService : ICalendarReorganizationService
    {
        public List<(int ProgramacaoId, bool ReporCargaCancelada)> Chamadas { get; } = [];

        public Task<PreviaReorganizacaoResponse> GerarPreviaAsync(int programacaoId, CancellationToken ct = default)
            => throw new NotImplementedException();

        public Task<ConfirmacaoReorganizacaoResponse> ConfirmarAsync(
            int programacaoId,
            string? chaveIdempotencia = null,
            CancellationToken ct = default)
            => throw new NotImplementedException();

        public Task<ResultadoReorganizacaoCadeia> ReorganizarCadeiaAsync(
            int programacaoId,
            bool reporCargaCancelada,
            CancellationToken ct = default)
        {
            Chamadas.Add((programacaoId, reporCargaCancelada));
            return Task.FromResult(new ResultadoReorganizacaoCadeia([]));
        }
    }

    private static Encontro CriarEncontroEm(int id, int programacaoId, DateOnly data)
    {
        var encontro = new Encontro(
            programacaoId,
            data,
            new TimeOnly(19, 0),
            new TimeOnly(21, 0),
            120);
        typeof(BaseEntity).GetProperty("Id")!.SetValue(encontro, id);
        return encontro;
    }

    private static (EncontroService Servico, FakeRepository<Encontro> Encontros, FakeReorganizacaoService Reorganizacao)
        CriarServicoDeCancelamento(params Encontro[] existentes)
    {
        var encontros = new FakeRepository<Encontro>();
        foreach (var encontro in existentes)
        {
            encontros.AdicionarExistente(encontro);
        }

        var programacoes = new FakeRepository<Programacao>();
        programacoes.AdicionarExistente(CriarProgramacao(1));

        var reorganizacao = new FakeReorganizacaoService();
        var servico = new EncontroService(
            encontros,
            new FakeRepository<EncontroHistorico>(),
            programacoes,
            new FakeUsuarioContexto(),
            new ScheduleConflictValidator(new FakeCalendarioQueryRepository()),
            new FakeUnitOfWork(),
            new FakeIdempotenciaRepository(),
            reorganizacao);

        return (servico, encontros, reorganizacao);
    }

    [Fact]
    public async Task AlterarSituacao_CancelarEncontroIntermediario_ReorganizaRepondoCarga()
    {
        var (servico, _, reorganizacao) = CriarServicoDeCancelamento(
            CriarEncontroEm(1, 1, new DateOnly(2026, 12, 14)),
            CriarEncontroEm(2, 1, new DateOnly(2026, 12, 16)),
            CriarEncontroEm(3, 1, new DateOnly(2026, 12, 21)));

        await servico.AlterarSituacaoAsync(1, SituacaoEncontro.Cancelada);

        var chamada = Assert.Single(reorganizacao.Chamadas);
        Assert.Equal(1, chamada.ProgramacaoId);
        Assert.True(chamada.ReporCargaCancelada);
    }

    [Fact]
    public async Task AlterarSituacao_CancelarUltimoEncontro_NaoRepoeCarga()
    {
        var (servico, _, reorganizacao) = CriarServicoDeCancelamento(
            CriarEncontroEm(1, 1, new DateOnly(2026, 12, 14)),
            CriarEncontroEm(2, 1, new DateOnly(2026, 12, 16)),
            CriarEncontroEm(3, 1, new DateOnly(2026, 12, 21)));

        await servico.AlterarSituacaoAsync(3, SituacaoEncontro.Cancelada);

        var chamada = Assert.Single(reorganizacao.Chamadas);
        Assert.False(chamada.ReporCargaCancelada);
    }

    [Fact]
    public async Task AlterarSituacao_CancelarEncontroJaCancelado_NaoReorganiza()
    {
        var cancelado = CriarEncontroEm(1, 1, new DateOnly(2026, 12, 14));
        cancelado.MarcarCancelada();
        var (servico, _, reorganizacao) = CriarServicoDeCancelamento(
            cancelado,
            CriarEncontroEm(2, 1, new DateOnly(2026, 12, 16)));

        await servico.AlterarSituacaoAsync(1, SituacaoEncontro.Cancelada);

        Assert.Empty(reorganizacao.Chamadas);
    }
}

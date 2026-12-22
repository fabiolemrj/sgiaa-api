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
        var service = new EncontroService(
            encontros,
            new FakeRepository<EncontroHistorico>(),
            programacoes,
            new FakeUsuarioContexto(),
            new ScheduleConflictValidator(query));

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
        var service = new EncontroService(
            encontros,
            new FakeRepository<EncontroHistorico>(),
            programacoes,
            new FakeUsuarioContexto(),
            new ScheduleConflictValidator(query));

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
        var service = new EncontroService(
            encontros,
            new FakeRepository<EncontroHistorico>(),
            programacoes,
            new FakeUsuarioContexto(),
            new ScheduleConflictValidator(query));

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
        var service = new EncontroService(
            encontros,
            new FakeRepository<EncontroHistorico>(),
            programacoes,
            new FakeUsuarioContexto(),
            new ScheduleConflictValidator(query));

        var request = new AtualizarEncontroRequest(
            new DateOnly(2026, 12, 16),
            new TimeOnly(19, 0),
            new TimeOnly(21, 0),
            1);

        await service.RemanejarAsync(1, request);

        Assert.Equal(1, encontro.InstrutorId);
    }
}

using System.Linq.Expressions;
using SGIAA.Application.Agenda;
using SGIAA.Application.Agenda.Dtos;
using SGIAA.Application.Contracts.Audit;
using SGIAA.Application.Contracts.Identity;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Domain.Academico;
using SGIAA.Domain.Agenda;
using SGIAA.Domain.Audit;
using SGIAA.Domain.Ambientes;
using SGIAA.Domain.Calendario;
using SGIAA.Domain.Common;
using SGIAA.Domain.Enums;
using SGIAA.Domain.Instrutores;
using SGIAA.Domain.Turmas;

namespace SGIAA.Application.Tests;

public class CalendarReorganizationServiceTests
{
    private sealed class FakeGeracao : ICalendarGenerationService
    {
        public Dictionary<int, PreviaRecalculoResponse> Recalculos { get; } = [];
        public List<(int ProgramacaoId, OpcoesRecalculo Opcoes)> Chamadas { get; } = [];

        public PreviaRecalculoResponse Padrao { get; set; } = new(true, [], 0, 0, [], []);

        public Task<PreviaGeracaoResponse> GerarPreviaAsync(int programacaoId, CancellationToken ct = default)
            => throw new NotImplementedException();

        public Task<ConfirmacaoGeracaoResponse> ConfirmarGeracaoAsync(int programacaoId, CancellationToken ct = default)
            => throw new NotImplementedException();

        public Task<PreviaRecalculoResponse> RecalcularPreviaAsync(int programacaoId, CancellationToken ct = default)
            => RecalcularPreviaAsync(programacaoId, new OpcoesRecalculo(), ct);

        public Task<PreviaRecalculoResponse> RecalcularPreviaAsync(int programacaoId, OpcoesRecalculo opcoes, CancellationToken ct = default)
        {
            Chamadas.Add((programacaoId, opcoes));
            return Task.FromResult(Recalculos.TryGetValue(programacaoId, out var previa) ? previa : Padrao);
        }
    }

    private sealed class FakeReorganizacaoRepository : IReorganizacaoRepository
    {
        public List<Encontro> Novos { get; } = [];
        public List<int> ProgramacoesSubstituidas { get; } = [];
        public int CanceladosPreservados { get; set; }

        public Task<IReadOnlyList<Encontro>> ObterFuturosAsync(int programacaoId, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Encontro>>([]);

        public Task<ResultadoSubstituicaoEncontros> SubstituirFuturosAsync(
            int programacaoId,
            IReadOnlyList<Encontro> novos,
            int? usuarioId = null,
            CancellationToken ct = default)
        {
            ProgramacoesSubstituidas.Add(programacaoId);
            Novos.AddRange(novos);
            return Task.FromResult(new ResultadoSubstituicaoEncontros(novos.Count, 0, 0, CanceladosPreservados));
        }
    }

    private sealed class FakeProgramacaoRepository : IRepository<Programacao>
    {
        private readonly Dictionary<int, Programacao> _programacoes = [];

        public void Adicionar(Programacao programacao) => _programacoes[programacao.Id] = programacao;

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

    private sealed class FakeCalendarioQueryRepository : ICalendarioQueryRepository
    {
        public List<DisciplinaSequencia> Sequencias { get; } = [];

        public Task<Disciplina?> ObterDisciplinaAsync(int disciplinaId, CancellationToken ct = default) => throw new NotImplementedException();
        public Task<Instrutor?> ObterInstrutorAsync(int instrutorId, CancellationToken ct = default) => throw new NotImplementedException();
        public Task<Ambiente?> ObterAmbienteAsync(int ambienteId, CancellationToken ct = default) => throw new NotImplementedException();
        public Task<Turma?> ObterTurmaAsync(int turmaId, CancellationToken ct = default) => throw new NotImplementedException();
        public Task<StatusAptidao?> ObterAptidaoAsync(int instrutorId, int disciplinaId, CancellationToken ct = default) => throw new NotImplementedException();
        public Task<IReadOnlyList<InstrutorDisponibilidade>> ObterDisponibilidadesAsync(int instrutorId, CancellationToken ct = default) => throw new NotImplementedException();
        public Task<IReadOnlyList<Encontro>> ObterEncontrosInstrutorAsync(int instrutorId, DateOnly dataInicio, DateOnly dataFim, CancellationToken ct = default) => throw new NotImplementedException();
        public Task<IReadOnlyList<Encontro>> ObterEncontrosAmbienteAsync(int ambienteId, DateOnly dataInicio, DateOnly dataFim, CancellationToken ct = default) => throw new NotImplementedException();
        public Task<IReadOnlyList<FeriadoRecesso>> ObterFeriadosAsync(DateOnly dataInicio, DateOnly dataFim, CancellationToken ct = default) => throw new NotImplementedException();
        public Task<IReadOnlyList<Disciplina>> ObterDisciplinasPorCursoAsync(int cursoId, CancellationToken ct = default) => throw new NotImplementedException();
        public Task<IReadOnlyList<DisciplinaSequencia>> ObterSequenciasPorCursoAsync(int cursoId, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<DisciplinaSequencia>>(Sequencias);
    }

    private sealed class FakeAuditoriaService : IAuditoriaService
    {
        public List<AuditoriaEvento> Eventos { get; } = [];

        public Task RegistrarAsync(AuditoriaEvento evento, CancellationToken ct = default)
        {
            Eventos.Add(evento);
            return Task.CompletedTask;
        }
    }

    private sealed class FakeUnitOfWork : IUnitOfWork
    {
        private int _profundidade;

        public int Transacoes { get; private set; }

        public async Task<T> ExecutarEmTransacaoAsync<T>(Func<Task<T>> operacao, CancellationToken ct = default)
        {
            if (_profundidade++ == 0)
            {
                Transacoes++;
            }

            try
            {
                return await operacao();
            }
            finally
            {
                _profundidade--;
            }
        }

        public Task ExecutarEmTransacaoAsync(Func<Task> operacao, CancellationToken ct = default)
            => ExecutarEmTransacaoAsync(async () =>
            {
                await operacao();
                return true;
            }, ct);
    }

    private sealed class FakeIdempotenciaRepository : IIdempotenciaRepository
    {
        private readonly HashSet<string> _chaves = [];

        public Task<bool> RegistrarAsync(string chave, string endpoint, CancellationToken ct = default)
            => Task.FromResult(_chaves.Add($"{endpoint}|{chave}"));
    }

    private sealed class FakeUsuarioContexto : IUsuarioContextoService
    {
        public int? UsuarioId => 7;
        public string? UsuarioNome => "Tester";
    }

    private static Programacao CriarProgramacao(int id, int disciplinaId, DateOnly dataInicial)
    {
        var programacao = new Programacao(
            1, 1, disciplinaId, 1, null, null,
            dataInicial, dataInicial.AddDays(60),
            [DiaSemana.Terca, DiaSemana.Quinta],
            new TimeOnly(19, 0), new TimeOnly(22, 0));
        typeof(BaseEntity).GetProperty("Id")!.SetValue(programacao, id);
        return programacao;
    }

    private static readonly DateOnly Marca2027 = new(2027, 3, 2);

    private static CalendarReorganizationService CriarServico(
        FakeGeracao geracao,
        FakeProgramacaoRepository programacoes,
        FakeReorganizacaoRepository reorganizacao,
        FakeAuditoriaService auditoria,
        FakeCalendarioQueryRepository query,
        FakeUnitOfWork uow,
        FakeIdempotenciaRepository idempotencia)
        => new(geracao, programacoes, query, reorganizacao, auditoria, uow, idempotencia, new FakeUsuarioContexto());

    [Fact]
    public async Task Confirmar_ComCadeia_ReorganizaDisciplinasSubsequentesEAudita()
    {
        var disciplinaA = CriarProgramacao(1, 10, Marca2027);
        var disciplinaB = CriarProgramacao(2, 20, Marca2027.AddDays(9));
        var programacoes = new FakeProgramacaoRepository();
        programacoes.Adicionar(disciplinaA);
        programacoes.Adicionar(disciplinaB);

        var query = new FakeCalendarioQueryRepository();
        query.Sequencias.Add(new DisciplinaSequencia(1, 10, 1));
        query.Sequencias.Add(new DisciplinaSequencia(1, 20, 2));

        var geracao = new FakeGeracao();
        geracao.Recalculos[1] = new PreviaRecalculoResponse(
            true,
            [
                new PreviaEncontroItem(10, new DateOnly(2027, 3, 2), new TimeOnly(19, 0), new TimeOnly(22, 0), 180),
                new PreviaEncontroItem(10, new DateOnly(2027, 3, 9), new TimeOnly(19, 0), new TimeOnly(22, 0), 180),
                new PreviaEncontroItem(10, new DateOnly(2027, 3, 11), new TimeOnly(19, 0), new TimeOnly(22, 0), 180),
            ],
            0, 3, [], [],
            EncontrosCanceladosPreservados: 1,
            NovaDataInicial: new DateOnly(2027, 3, 2),
            NovaDataFinal: new DateOnly(2027, 3, 11),
            UltimaDataOcupada: new DateOnly(2027, 3, 11));
        geracao.Recalculos[2] = new PreviaRecalculoResponse(
            true,
            [
                new PreviaEncontroItem(20, new DateOnly(2027, 3, 16), new TimeOnly(19, 0), new TimeOnly(22, 0), 180),
                new PreviaEncontroItem(20, new DateOnly(2027, 3, 18), new TimeOnly(19, 0), new TimeOnly(22, 0), 180),
                new PreviaEncontroItem(20, new DateOnly(2027, 3, 23), new TimeOnly(19, 0), new TimeOnly(22, 0), 180),
            ],
            0, 3, [], [],
            NovaDataInicial: new DateOnly(2027, 3, 16),
            NovaDataFinal: new DateOnly(2027, 3, 23),
            UltimaDataOcupada: new DateOnly(2027, 3, 23));

        var reorganizacao = new FakeReorganizacaoRepository();
        var auditoria = new FakeAuditoriaService();
        var uow = new FakeUnitOfWork();
        var servico = CriarServico(
            geracao, programacoes, reorganizacao, auditoria, query, uow, new FakeIdempotenciaRepository());

        var resultado = await servico.ConfirmarAsync(1);

        Assert.Equal(2, resultado.Programacoes.Count);
        Assert.Equal(1, uow.Transacoes);
        Assert.Equal([1, 2], reorganizacao.ProgramacoesSubstituidas);
        Assert.Equal(6, reorganizacao.Novos.Count);
        Assert.Equal(2, auditoria.Eventos.Count);
        Assert.Equal(new DateOnly(2027, 3, 11), disciplinaA.DataFinal);
        Assert.Equal(new DateOnly(2027, 3, 16), disciplinaB.DataInicial);
        Assert.Equal(new DateOnly(2027, 3, 23), disciplinaB.DataFinal);
        // Disciplina subsequente inicia no dia seguinte ao término da anterior.
        Assert.Equal(new DateOnly(2027, 3, 12), geracao.Chamadas[1].Opcoes.DataInicioMinima);
        Assert.Equal([1, 2], geracao.Chamadas[1].Opcoes.ProgramacoesIgnoradas!.OrderBy(i => i));
    }

    [Fact]
    public async Task Confirmar_ComErro_LancaConflitoSemPersistir()
    {
        var programacao = CriarProgramacao(1, 10, Marca2027);
        var programacoes = new FakeProgramacaoRepository();
        programacoes.Adicionar(programacao);

        var query = new FakeCalendarioQueryRepository();
        query.Sequencias.Add(new DisciplinaSequencia(1, 10, 1));

        var geracao = new FakeGeracao();
        geracao.Recalculos[1] = new PreviaRecalculoResponse(true, [], 0, 1, [], ["Conflito de horário"]);

        var reorganizacao = new FakeReorganizacaoRepository();
        var auditoria = new FakeAuditoriaService();
        var servico = CriarServico(
            geracao, programacoes, reorganizacao, auditoria, query, new FakeUnitOfWork(), new FakeIdempotenciaRepository());

        await Assert.ThrowsAsync<ConflitoException>(() => servico.ConfirmarAsync(1));
        Assert.Empty(reorganizacao.Novos);
        Assert.Empty(auditoria.Eventos);
    }

    [Fact]
    public async Task Confirmar_ChaveIdempotenciaRepetida_LancaConflito()
    {
        var programacao = CriarProgramacao(1, 10, Marca2027);
        var programacoes = new FakeProgramacaoRepository();
        programacoes.Adicionar(programacao);

        var query = new FakeCalendarioQueryRepository();
        query.Sequencias.Add(new DisciplinaSequencia(1, 10, 1));

        var geracao = new FakeGeracao();
        geracao.Recalculos[1] = new PreviaRecalculoResponse(
            true,
            [new PreviaEncontroItem(10, new DateOnly(2027, 3, 2), new TimeOnly(19, 0), new TimeOnly(22, 0), 180)],
            0, 1, [], []);

        var reorganizacao = new FakeReorganizacaoRepository();
        var idempotencia = new FakeIdempotenciaRepository();
        var servico = CriarServico(
            geracao, programacoes, reorganizacao, new FakeAuditoriaService(), query, new FakeUnitOfWork(), idempotencia);

        await servico.ConfirmarAsync(1, "chave-1");
        await Assert.ThrowsAsync<ConflitoException>(() => servico.ConfirmarAsync(1, "chave-1"));

        Assert.Single(reorganizacao.ProgramacoesSubstituidas);
    }

    [Fact]
    public async Task Confirmar_DisciplinaSubsequenteSemAgenda_NaoReorganiza()
    {
        var disciplinaA = CriarProgramacao(1, 10, Marca2027);
        var disciplinaB = CriarProgramacao(2, 20, Marca2027.AddDays(9));
        var programacoes = new FakeProgramacaoRepository();
        programacoes.Adicionar(disciplinaA);
        programacoes.Adicionar(disciplinaB);

        var query = new FakeCalendarioQueryRepository();
        query.Sequencias.Add(new DisciplinaSequencia(1, 10, 1));
        query.Sequencias.Add(new DisciplinaSequencia(1, 20, 2));

        var geracao = new FakeGeracao();
        geracao.Recalculos[1] = new PreviaRecalculoResponse(
            true,
            [new PreviaEncontroItem(10, new DateOnly(2027, 3, 2), new TimeOnly(19, 0), new TimeOnly(22, 0), 180)],
            0, 1, [], [],
            UltimaDataOcupada: new DateOnly(2027, 3, 2));
        geracao.Recalculos[2] = new PreviaRecalculoResponse(true, [], 0, 0, [], []);

        var reorganizacao = new FakeReorganizacaoRepository();
        var auditoria = new FakeAuditoriaService();
        var servico = CriarServico(
            geracao, programacoes, reorganizacao, auditoria, query, new FakeUnitOfWork(), new FakeIdempotenciaRepository());

        var resultado = await servico.ConfirmarAsync(1);

        Assert.Single(resultado.Programacoes);
        Assert.Equal([1], reorganizacao.ProgramacoesSubstituidas);
        Assert.Single(auditoria.Eventos);
    }
}

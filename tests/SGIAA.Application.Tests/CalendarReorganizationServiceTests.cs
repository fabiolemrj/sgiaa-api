using System.Linq.Expressions;
using SGIAA.Application.Agenda;
using SGIAA.Application.Agenda.Dtos;
using SGIAA.Application.Contracts.Audit;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Domain.Agenda;
using SGIAA.Domain.Audit;
using SGIAA.Domain.Common;
using SGIAA.Domain.Enums;

namespace SGIAA.Application.Tests;

public class CalendarReorganizationServiceTests
{
    private sealed class FakeGeracao : ICalendarGenerationService
    {
        public PreviaRecalculoResponse Recalculo { get; set; } = new(true, [], 0, 0, [], []);

        public Task<PreviaGeracaoResponse> GerarPreviaAsync(int programacaoId, CancellationToken ct = default)
            => throw new NotImplementedException();

        public Task<ConfirmacaoGeracaoResponse> ConfirmarGeracaoAsync(int programacaoId, CancellationToken ct = default)
            => throw new NotImplementedException();

        public Task<PreviaRecalculoResponse> RecalcularPreviaAsync(int programacaoId, CancellationToken ct = default)
            => Task.FromResult(Recalculo);
    }

    private sealed class FakeReorganizacaoRepository : IReorganizacaoRepository
    {
        public List<Encontro> Futuros { get; } = [];
        public List<Encontro> Novos { get; } = [];
        public int RemovidosRetornados { get; set; }

        public Task<IReadOnlyList<Encontro>> ObterFuturosAsync(int programacaoId, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Encontro>>(Futuros);

        public Task<int> SubstituirFuturosAsync(int programacaoId, IReadOnlyList<Encontro> novos, CancellationToken ct = default)
        {
            Novos.AddRange(novos);
            return Task.FromResult(RemovidosRetornados);
        }
    }

    private sealed class FakeProgramacaoRepository : IRepository<Programacao>
    {
        public Programacao? Programacao { get; set; }

        public Task<Programacao?> ObterPorIdAsync(int id, CancellationToken ct = default) => Task.FromResult(Programacao);
        public Task<IReadOnlyList<Programacao>> ListarAsync(CancellationToken ct = default) => throw new NotImplementedException();
        public Task<IReadOnlyList<Programacao>> ListarAsync(Expression<Func<Programacao, bool>> predicate, CancellationToken ct = default) => throw new NotImplementedException();
        public Task<Programacao> AdicionarAsync(Programacao entity, CancellationToken ct = default) => throw new NotImplementedException();
        public Task AdicionarVariosAsync(IEnumerable<Programacao> entities, CancellationToken ct = default) => throw new NotImplementedException();
        public Task RemoverAsync(Programacao entity, CancellationToken ct = default) => throw new NotImplementedException();
        public Task SalvarAsync(CancellationToken ct = default) => throw new NotImplementedException();
    }

    private sealed class FakeAuditoriaService : IAuditoriaService
    {
        public int Eventos { get; private set; }

        public Task RegistrarAsync(AuditoriaEvento evento, CancellationToken ct = default)
        {
            Eventos++;
            return Task.CompletedTask;
        }
    }

    private static Programacao CriarProgramacao(int id)
    {
        var programacao = new Programacao(
            1, 1, 10, 1, null, null,
            new DateOnly(2026, 12, 14), new DateOnly(2026, 12, 31),
            [DiaSemana.Segunda, DiaSemana.Quarta],
            new TimeOnly(19, 0), new TimeOnly(20, 0));
        typeof(BaseEntity).GetProperty("Id")!.SetValue(programacao, id);
        return programacao;
    }

    [Fact]
    public async Task Confirmar_SemErros_SubstituiEAudita()
    {
        var geracao = new FakeGeracao
        {
            Recalculo = new PreviaRecalculoResponse(
                true,
                [new PreviaEncontroItem(10, new DateOnly(2026, 12, 16), new TimeOnly(19, 0), new TimeOnly(20, 0), 60)],
                1, 1, [], []),
        };
        var reorganizacao = new FakeReorganizacaoRepository { RemovidosRetornados = 1 };
        var programacoes = new FakeProgramacaoRepository { Programacao = CriarProgramacao(1) };
        var auditoria = new FakeAuditoriaService();

        var servico = new CalendarReorganizationService(geracao, programacoes, reorganizacao, auditoria);

        var resultado = await servico.ConfirmarAsync(1);

        Assert.Equal(1, resultado.EncontrosRemovidos);
        Assert.Equal(1, resultado.EncontrosCriados);
        Assert.Single(reorganizacao.Novos);
        Assert.Equal(1, auditoria.Eventos);
    }

    [Fact]
    public async Task Confirmar_ComErro_LancaConflito()
    {
        var geracao = new FakeGeracao
        {
            Recalculo = new PreviaRecalculoResponse(true, [], 0, 0, [], ["Conflito de horário"]),
        };
        var reorganizacao = new FakeReorganizacaoRepository();
        var programacoes = new FakeProgramacaoRepository { Programacao = CriarProgramacao(1) };
        var auditoria = new FakeAuditoriaService();

        var servico = new CalendarReorganizationService(geracao, programacoes, reorganizacao, auditoria);

        await Assert.ThrowsAsync<ConflitoException>(() => servico.ConfirmarAsync(1));
        Assert.Empty(reorganizacao.Novos);
        Assert.Equal(0, auditoria.Eventos);
    }
}

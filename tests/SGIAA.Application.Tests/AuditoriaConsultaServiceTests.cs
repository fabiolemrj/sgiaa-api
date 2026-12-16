using SGIAA.Application.Auditoria;
using SGIAA.Application.Auditoria.Dtos;
using SGIAA.Application.Contracts.Audit;
using SGIAA.Application.Exceptions;
using SGIAA.Domain.Audit;
using SGIAA.Domain.Enums;

namespace SGIAA.Application.Tests;

public class AuditoriaConsultaServiceTests
{
    private sealed class FakeAuditoriaConsultaRepository : IAuditoriaConsultaRepository
    {
        public List<AuditoriaEvento> Itens { get; } = [];
        public int TotalItens { get; set; }
        public AuditoriaFiltro? UltimoFiltro { get; private set; }
        public int UltimaPagina { get; private set; }
        public int UltimoTamanhoPagina { get; private set; }

        public Task<(IReadOnlyList<AuditoriaEvento> Itens, int TotalItens)> ListarAsync(
            AuditoriaFiltro filtro,
            int pagina,
            int tamanhoPagina,
            CancellationToken ct = default)
        {
            UltimoFiltro = filtro;
            UltimaPagina = pagina;
            UltimoTamanhoPagina = tamanhoPagina;
            return Task.FromResult<(IReadOnlyList<AuditoriaEvento>, int)>((Itens, TotalItens));
        }
    }

    private static AuditoriaEvento CriarEvento(int id, string modulo, string operacao, OrigemOperacao origem = OrigemOperacao.Web)
    {
        var evento = new AuditoriaEvento(modulo, operacao, origem, usuarioId: 7, entidade: "Programacao", registroId: "1", resultado: "Sucesso");
        typeof(AuditoriaEvento).GetProperty("Id")!.SetValue(evento, id);
        return evento;
    }

    [Fact]
    public async Task ListarAsync_MapeiaEventosERetornaPaginacao()
    {
        var repo = new FakeAuditoriaConsultaRepository
        {
            TotalItens = 2
        };
        repo.Itens.AddRange(
            CriarEvento(1, "Agenda", "Reorganizar"),
            CriarEvento(2, "Comunicacao", "EnvioEmail"));

        var service = new AuditoriaConsultaService(repo);

        var resultado = await service.ListarAsync(new ConsultarAuditoriaRequest());

        Assert.Equal(1, resultado.Pagina);
        Assert.Equal(20, resultado.TamanhoPagina);
        Assert.Equal(2, resultado.TotalItens);
        Assert.Equal(1, resultado.TotalPaginas);
        Assert.Collection(
            resultado.Itens,
            primeiro =>
            {
                Assert.Equal(1, primeiro.Id);
                Assert.Equal("Agenda", primeiro.Modulo);
                Assert.Equal("Reorganizar", primeiro.Operacao);
                Assert.Equal(7, primeiro.UsuarioId);
                Assert.Equal(OrigemOperacao.Web, primeiro.Origem);
            },
            segundo =>
            {
                Assert.Equal(2, segundo.Id);
                Assert.Equal("Comunicacao", segundo.Modulo);
            });
    }

    [Fact]
    public async Task ListarAsync_CalculaTotalPaginas()
    {
        var repo = new FakeAuditoriaConsultaRepository { TotalItens = 25 };
        var service = new AuditoriaConsultaService(repo);

        var resultado = await service.ListarAsync(new ConsultarAuditoriaRequest(Pagina: 3, TamanhoPagina: 10));

        Assert.Equal(3, resultado.Pagina);
        Assert.Equal(10, resultado.TamanhoPagina);
        Assert.Equal(3, resultado.TotalPaginas);
        Assert.Equal(3, repo.UltimaPagina);
        Assert.Equal(10, repo.UltimoTamanhoPagina);
    }

    [Fact]
    public async Task ListarAsync_QuandoSemItens_RetornaZeroPaginas()
    {
        var repo = new FakeAuditoriaConsultaRepository { TotalItens = 0 };
        var service = new AuditoriaConsultaService(repo);

        var resultado = await service.ListarAsync(new ConsultarAuditoriaRequest());

        Assert.Empty(resultado.Itens);
        Assert.Equal(0, resultado.TotalPaginas);
    }

    [Fact]
    public async Task ListarAsync_AplicaPadroesDePaginacao()
    {
        var repo = new FakeAuditoriaConsultaRepository { TotalItens = 1 };
        var service = new AuditoriaConsultaService(repo);

        var resultado = await service.ListarAsync(new ConsultarAuditoriaRequest(Pagina: 0, TamanhoPagina: 0));

        Assert.Equal(1, resultado.Pagina);
        Assert.Equal(AuditoriaConsultaService.TamanhoPaginaPadrao, resultado.TamanhoPagina);
        Assert.Equal(1, repo.UltimaPagina);
        Assert.Equal(AuditoriaConsultaService.TamanhoPaginaPadrao, repo.UltimoTamanhoPagina);
    }

    [Fact]
    public async Task ListarAsync_LimitaTamanhoPaginaMaximo()
    {
        var repo = new FakeAuditoriaConsultaRepository { TotalItens = 1 };
        var service = new AuditoriaConsultaService(repo);

        var resultado = await service.ListarAsync(new ConsultarAuditoriaRequest(TamanhoPagina: 1000));

        Assert.Equal(AuditoriaConsultaService.TamanhoPaginaMaximo, resultado.TamanhoPagina);
        Assert.Equal(AuditoriaConsultaService.TamanhoPaginaMaximo, repo.UltimoTamanhoPagina);
    }

    [Fact]
    public async Task ListarAsync_NormalizaFiltros()
    {
        var repo = new FakeAuditoriaConsultaRepository { TotalItens = 0 };
        var service = new AuditoriaConsultaService(repo);
        var inicio = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var fim = new DateTime(2026, 1, 31, 23, 59, 59, DateTimeKind.Utc);

        await service.ListarAsync(new ConsultarAuditoriaRequest(
            Modulo: "  Agenda ",
            Operacao: "   ",
            UsuarioId: 7,
            Entidade: "Programacao",
            RegistroId: " 1 ",
            Resultado: "Sucesso",
            Origem: OrigemOperacao.Mobile,
            DataInicio: inicio,
            DataFim: fim));

        var filtro = repo.UltimoFiltro!;
        Assert.Equal("Agenda", filtro.Modulo);
        Assert.Null(filtro.Operacao);
        Assert.Equal(7, filtro.UsuarioId);
        Assert.Equal("Programacao", filtro.Entidade);
        Assert.Equal("1", filtro.RegistroId);
        Assert.Equal("Sucesso", filtro.Resultado);
        Assert.Equal(OrigemOperacao.Mobile, filtro.Origem);
        Assert.Equal(inicio, filtro.DataInicioUtc);
        Assert.Equal(fim, filtro.DataFimUtc);
    }

    [Fact]
    public async Task ListarAsync_QuandoPeriodoInvertido_LancaValidacao()
    {
        var repo = new FakeAuditoriaConsultaRepository();
        var service = new AuditoriaConsultaService(repo);

        var ex = await Assert.ThrowsAsync<ValidacaoException>(() => service.ListarAsync(
            new ConsultarAuditoriaRequest(
                DataInicio: new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc),
                DataFim: new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc))));

        Assert.Contains("Data inicial", ex.Message);
        Assert.Null(repo.UltimoFiltro);
    }
}

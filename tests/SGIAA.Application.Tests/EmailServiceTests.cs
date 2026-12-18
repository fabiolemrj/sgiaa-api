using System.Linq.Expressions;
using SGIAA.Application.Comunicacao;
using SGIAA.Application.Comunicacao.Dtos;
using SGIAA.Application.Contracts.Audit;
using SGIAA.Application.Contracts.Comunicacao;
using SGIAA.Application.Contracts.Identity;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Domain.Academico;
using SGIAA.Domain.Agenda;
using SGIAA.Domain.Audit;
using SGIAA.Domain.Ambientes;
using SGIAA.Domain.Common;
using SGIAA.Domain.Comunicacao;
using SGIAA.Domain.Enums;
using SGIAA.Domain.Identity;
using SGIAA.Domain.Instrutores;
using SGIAA.Domain.Turmas;

namespace SGIAA.Application.Tests;

public class EmailServiceTests
{
    private sealed class FakeEmailEnvioRepository : IRepository<EmailEnvio>
    {
        private int _nextId = 1;
        public List<EmailEnvio> Envios { get; } = [];

        public Task<EmailEnvio?> ObterPorIdAsync(int id, CancellationToken ct = default)
            => Task.FromResult(Envios.FirstOrDefault(e => e.Id == id));

        public Task<IReadOnlyList<EmailEnvio>> ListarAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<EmailEnvio>>(Envios);

        public Task<IReadOnlyList<EmailEnvio>> ListarAsync(Expression<Func<EmailEnvio, bool>> predicate, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<EmailEnvio>>(Envios.Where(predicate.Compile()).ToList());

        public Task<EmailEnvio> AdicionarAsync(EmailEnvio entity, CancellationToken ct = default)
        {
            typeof(BaseEntity).GetProperty("Id")!.SetValue(entity, _nextId++);
            Envios.Add(entity);
            return Task.FromResult(entity);
        }

        public Task AdicionarVariosAsync(IEnumerable<EmailEnvio> entities, CancellationToken ct = default)
            => throw new NotImplementedException();

        public Task RemoverAsync(EmailEnvio entity, CancellationToken ct = default)
            => throw new NotImplementedException();

        public Task SalvarAsync(CancellationToken ct = default) => Task.CompletedTask;
    }

    private sealed class FakeEmailQueryRepository : IEmailQueryRepository
    {
        public Programacao? Programacao { get; set; }
        public List<EmailEnvio> Envios { get; } = [];

        public Task<Programacao?> ObterProgramacaoCompletaAsync(int programacaoId, CancellationToken ct = default)
            => Task.FromResult(Programacao?.Id == programacaoId ? Programacao : null);

        public Task<IReadOnlyList<EmailEnvio>> ListarEnviosAsync(
            int? instrutorId = null,
            int? programacaoId = null,
            CancellationToken ct = default)
        {
            IEnumerable<EmailEnvio> resultado = Envios;
            if (instrutorId.HasValue)
            {
                resultado = resultado.Where(e => e.InstrutorId == instrutorId.Value);
            }
            if (programacaoId.HasValue)
            {
                resultado = resultado.Where(e => e.ProgramacaoId == programacaoId.Value);
            }
            return Task.FromResult<IReadOnlyList<EmailEnvio>>(resultado.ToList());
        }
    }

    private sealed class FakeEmailSender : IEmailSender
    {
        public EmailSendResult Resultado { get; set; } = new(true);
        public int Chamadas { get; private set; }
        public string? UltimoDestinatario { get; private set; }
        public string? UltimoAssunto { get; private set; }
        public string? UltimoCorpo { get; private set; }
        public IReadOnlyList<string>? UltimasCopias { get; private set; }

        public Task<EmailSendResult> EnviarAsync(
            string destinatario,
            string assunto,
            string corpo,
            IReadOnlyList<string>? copias = null,
            CancellationToken ct = default)
        {
            Chamadas++;
            UltimoDestinatario = destinatario;
            UltimoAssunto = assunto;
            UltimoCorpo = corpo;
            UltimasCopias = copias;
            return Task.FromResult(Resultado);
        }
    }

    private sealed class FakeUsuarioContextoService : IUsuarioContextoService
    {
        public int? UsuarioId { get; set; } = 42;
        public string? UsuarioNome { get; set; } = "Coordenador";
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

    private sealed record TestContext(
        FakeEmailEnvioRepository Envios,
        FakeEmailQueryRepository Query,
        FakeEmailSender Sender,
        FakeUsuarioContextoService Usuario,
        FakeAuditoriaService Auditoria,
        EmailService Service,
        Programacao Programacao,
        Instrutor Instrutor,
        Disciplina Disciplina);

    private static TestContext CriarContexto(
        string? emailCorporativo = "corporativo@escola.test",
        string? emailPessoal = "pessoal@escola.test",
        int instrutorId = 5,
        int programacaoId = 10)
    {
        var instrutor = new Instrutor(
            "João Silva",
            emailPessoal: emailPessoal,
            emailCorporativo: emailCorporativo);
        SetId(instrutor, instrutorId);

        var curso = new Curso("Técnico em Informática", 120);
        SetId(curso, 1);

        var modulo = new Modulo(1, "Módulo Básico", 1);
        SetId(modulo, 2);

        var disciplina = new Disciplina(2, "Algoritmos", 40, null, 60, null);
        SetId(disciplina, 7);
        SetProp(disciplina, "Modulo", modulo);

        var turma = new Turma("T1-2026", 1, new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), 30);
        SetId(turma, 3);

        var ambiente = new Ambiente("Sala 101", 30);
        SetId(ambiente, 4);

        var programacao = new Programacao(
            1,
            2,
            7,
            3,
            instrutorId,
            4,
            new DateOnly(2026, 12, 1),
            new DateOnly(2026, 12, 20),
            [DiaSemana.Segunda, DiaSemana.Quarta],
            new TimeOnly(19, 0),
            new TimeOnly(20, 30));
        SetId(programacao, programacaoId);

        SetProp(programacao, "Curso", curso);
        SetProp(programacao, "Disciplina", disciplina);
        SetProp(programacao, "Turma", turma);
        SetProp(programacao, "Instrutor", instrutor);
        SetProp(programacao, "Ambiente", ambiente);

        var envios = new FakeEmailEnvioRepository();
        var query = new FakeEmailQueryRepository { Programacao = programacao };
        var sender = new FakeEmailSender();
        var usuario = new FakeUsuarioContextoService();
        var auditoria = new FakeAuditoriaService();
        var service = new EmailService(envios, query, sender, usuario, auditoria);

        return new TestContext(envios, query, sender, usuario, auditoria, service, programacao, instrutor, disciplina);
    }

    private static void SetId(BaseEntity entity, int id)
        => typeof(BaseEntity).GetProperty("Id")!.SetValue(entity, id);

    private static void SetProp(object alvo, string propriedade, object? valor)
        => alvo.GetType().GetProperty(propriedade)!.SetValue(alvo, valor);

    [Fact]
    public async Task GerarPrevia_ComDadosAtuais_RetornaMensagemCompleta()
    {
        var ctx = CriarContexto();

        var previa = await ctx.Service.GerarPreviaAsync(new PreviaEmailRequest(5, 10, "Levar material"));

        Assert.Equal("corporativo@escola.test", previa.EnderecoSugerido);
        Assert.Equal("pessoal@escola.test", previa.EmailPessoal);
        Assert.Equal("Algoritmos", previa.DisciplinaNome);
        Assert.Contains("Algoritmos", previa.Assunto);
        Assert.Contains("T1-2026", previa.Assunto);
        Assert.Contains("João Silva", previa.Corpo);
        Assert.Contains("Técnico em Informática", previa.Corpo);
        Assert.Contains("Módulo Básico", previa.Corpo);
        Assert.Contains("40 h", previa.Corpo);
        Assert.Contains("01/12/2026", previa.Corpo);
        Assert.Contains("20/12/2026", previa.Corpo);
        Assert.Contains("Segunda-feira", previa.Corpo);
        Assert.Contains("Quarta-feira", previa.Corpo);
        Assert.Contains("19:00", previa.Corpo);
        Assert.Contains("20:30", previa.Corpo);
        Assert.Contains("T1-2026", previa.Corpo);
        Assert.Contains("Sala 101", previa.Corpo);
        Assert.Contains("Levar material", previa.Corpo);
        Assert.Contains("Seguem os dados atuais da programação:", previa.Corpo);
        Assert.EndsWith($"Atenciosamente,{Environment.NewLine}Coordenador", previa.Corpo);
    }

    [Fact]
    public async Task GerarPrevia_SemEmailCadastrado_LancaConflito()
    {
        var ctx = CriarContexto(emailCorporativo: null, emailPessoal: null);

        await Assert.ThrowsAsync<ConflitoException>(() =>
            ctx.Service.GerarPreviaAsync(new PreviaEmailRequest(5, 10)));
    }

    [Fact]
    public async Task GerarPrevia_ProgramacaoDeOutroInstrutor_LancaConflito()
    {
        var ctx = CriarContexto();

        await Assert.ThrowsAsync<ConflitoException>(() =>
            ctx.Service.GerarPreviaAsync(new PreviaEmailRequest(99, 10)));
    }

    [Fact]
    public async Task Enviar_ComSucesso_RegistraHistoricoEAuditoria()
    {
        var ctx = CriarContexto();

        var resultado = await ctx.Service.EnviarAsync(
            new EnviarEmailRequest(5, 10, "destino@escola.test", "Assunto revisado", "Corpo revisado", "Observação"));

        Assert.True(resultado.Enviado);
        Assert.Equal(ResultadoEnvioEmail.Enviado, resultado.Resultado);
        Assert.Single(ctx.Envios.Envios);
        Assert.Equal(1, ctx.Sender.Chamadas);
        Assert.Equal("destino@escola.test", ctx.Sender.UltimoDestinatario);
        Assert.Equal("Assunto revisado", ctx.Sender.UltimoAssunto);
        Assert.Contains("Corpo revisado", ctx.Sender.UltimoCorpo);
        Assert.EndsWith($"Atenciosamente,{Environment.NewLine}Coordenador", ctx.Sender.UltimoCorpo);
        Assert.Equal(42, ctx.Envios.Envios[0].UsuarioResponsavelId);
        Assert.Equal(7, ctx.Envios.Envios[0].DisciplinaId);
        Assert.Equal("Algoritmos", ctx.Envios.Envios[0].DisciplinaNome);
        Assert.Single(ctx.Auditoria.Eventos);
        Assert.Equal("EnvioEmail", ctx.Auditoria.Eventos[0].Operacao);
        Assert.Equal("Sucesso", ctx.Auditoria.Eventos[0].Resultado);
    }

    [Fact]
    public async Task Enviar_ComEmailsCopia_NormalizaEDespacha()
    {
        var ctx = CriarContexto();

        var resultado = await ctx.Service.EnviarAsync(
            new EnviarEmailRequest(
                5,
                10,
                "destino@escola.test",
                "Assunto",
                "Corpo",
                null,
                " copia1@escola.test; copia2@escola.test, COPIA1@escola.test ; destino@escola.test "));

        Assert.True(resultado.Enviado);
        Assert.Equal(new[] { "copia1@escola.test", "copia2@escola.test" }, ctx.Sender.UltimasCopias);
        Assert.Equal("copia1@escola.test, copia2@escola.test", ctx.Envios.Envios[0].EmailsCopia);
    }

    [Fact]
    public async Task Enviar_SemEmailsCopia_EnviaListaVazia()
    {
        var ctx = CriarContexto();

        await ctx.Service.EnviarAsync(
            new EnviarEmailRequest(5, 10, "destino@escola.test", "Assunto", "Corpo"));

        Assert.NotNull(ctx.Sender.UltimasCopias);
        Assert.Empty(ctx.Sender.UltimasCopias!);
        Assert.Null(ctx.Envios.Envios[0].EmailsCopia);
    }

    [Fact]
    public async Task Enviar_ComCopiaInvalida_LancaValidacaoSemEnviar()
    {
        var ctx = CriarContexto();

        await Assert.ThrowsAsync<ValidacaoException>(() => ctx.Service.EnviarAsync(
            new EnviarEmailRequest(5, 10, "destino@escola.test", "Assunto", "Corpo", null, "copia-invalida")));

        Assert.Equal(0, ctx.Sender.Chamadas);
        Assert.Empty(ctx.Envios.Envios);
    }

    [Fact]
    public async Task Enviar_ComMaisDeCincoCopias_LancaValidacaoSemEnviar()
    {
        var ctx = CriarContexto();
        var copias = string.Join(", ", Enumerable.Range(1, 6).Select(i => $"copia{i}@escola.test"));

        await Assert.ThrowsAsync<ValidacaoException>(() => ctx.Service.EnviarAsync(
            new EnviarEmailRequest(5, 10, "destino@escola.test", "Assunto", "Corpo", null, copias)));

        Assert.Equal(0, ctx.Sender.Chamadas);
        Assert.Empty(ctx.Envios.Envios);
    }

    [Fact]
    public async Task Enviar_CorpoComAssinatura_NaoDuplicaAssinatura()
    {
        var ctx = CriarContexto();
        var corpo = $"Olá.\n\nMensagem.\n\nAtenciosamente,\nCoordenador";

        await ctx.Service.EnviarAsync(
            new EnviarEmailRequest(5, 10, "destino@escola.test", "Assunto", corpo));

        Assert.Equal(corpo, ctx.Sender.UltimoCorpo);
    }

    [Fact]
    public async Task Enviar_ComFalha_RegistraNovaTentativaSemSobrescrever()
    {
        var ctx = CriarContexto();
        ctx.Sender.Resultado = new EmailSendResult(false, "SMTP indisponível");

        var primeira = await ctx.Service.EnviarAsync(
            new EnviarEmailRequest(5, 10, "destino@escola.test", "Assunto", "Corpo"));
        var segunda = await ctx.Service.EnviarAsync(
            new EnviarEmailRequest(5, 10, "destino@escola.test", "Assunto", "Corpo"));

        Assert.False(primeira.Enviado);
        Assert.False(segunda.Enviado);
        Assert.Equal(ResultadoEnvioEmail.Falha, primeira.Resultado);
        Assert.NotEqual(primeira.Id, segunda.Id);
        Assert.Equal(2, ctx.Envios.Envios.Count);
        Assert.All(ctx.Envios.Envios, e => Assert.Equal("SMTP indisponível", e.DetalheFalha));
        Assert.Equal(2, ctx.Auditoria.Eventos.Count);
        Assert.All(ctx.Auditoria.Eventos, e => Assert.Equal("Falha", e.Resultado));
    }

    [Fact]
    public async Task Enviar_ComEmailInvalido_LancaValidacaoSemRegistrarTentativa()
    {
        var ctx = CriarContexto();

        await Assert.ThrowsAsync<ValidacaoException>(() =>
            ctx.Service.EnviarAsync(new EnviarEmailRequest(5, 10, "email-invalido", "Assunto", "Corpo")));

        Assert.Empty(ctx.Envios.Envios);
        Assert.Equal(0, ctx.Sender.Chamadas);
    }

    [Fact]
    public async Task ListarHistorico_RetornaNomeDoInstrutorEResponsavel()
    {
        var ctx = CriarContexto();
        var envio = new EmailEnvio(
            5,
            10,
            7,
            "Algoritmos",
            42,
            "destino@escola.test",
            "Assunto",
            "Corpo",
            null,
            ResultadoEnvioEmail.Enviado);
        SetId(envio, 1);
        SetProp(envio, "Instrutor", ctx.Instrutor);
        var usuario = new Usuario("Coordenador", "coord@escola.test", "hash");
        SetProp(envio, "UsuarioResponsavel", usuario);
        ctx.Query.Envios.Add(envio);

        var historico = await ctx.Service.ListarHistoricoAsync(5, 10);

        Assert.Single(historico);
        Assert.Equal("João Silva", historico[0].InstrutorNome);
        Assert.Equal("Coordenador", historico[0].UsuarioResponsavelNome);
        Assert.Equal("Algoritmos", historico[0].DisciplinaNome);
    }
}

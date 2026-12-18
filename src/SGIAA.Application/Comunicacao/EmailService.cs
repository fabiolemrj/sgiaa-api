using System.Globalization;
using System.Net.Mail;
using System.Text;
using SGIAA.Application.Comunicacao.Dtos;
using SGIAA.Application.Contracts.Audit;
using SGIAA.Application.Contracts.Comunicacao;
using SGIAA.Application.Contracts.Identity;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Domain.Academico;
using SGIAA.Domain.Agenda;
using SGIAA.Domain.Audit;
using SGIAA.Domain.Comunicacao;
using SGIAA.Domain.Enums;
using SGIAA.Domain.Instrutores;

namespace SGIAA.Application.Comunicacao;

public class EmailService : IEmailService
{
    private const int LimiteAssunto = 300;
    private const int LimiteEndereco = 255;
    private const int LimiteCopias = 5;
    private const int LimiteEmailsCopia = 1000;
    private const int LimiteObservacoes = 1000;
    private const int LimiteDetalheFalha = 1000;

    private readonly IRepository<EmailEnvio> _envios;
    private readonly IEmailQueryRepository _query;
    private readonly IEmailSender _emailSender;
    private readonly IUsuarioContextoService _usuarioContexto;
    private readonly IAuditoriaService _auditoria;

    public EmailService(
        IRepository<EmailEnvio> envios,
        IEmailQueryRepository query,
        IEmailSender emailSender,
        IUsuarioContextoService usuarioContexto,
        IAuditoriaService auditoria)
    {
        _envios = envios;
        _query = query;
        _emailSender = emailSender;
        _usuarioContexto = usuarioContexto;
        _auditoria = auditoria;
    }

    public async Task<PreviaEmailResponse> GerarPreviaAsync(PreviaEmailRequest request, CancellationToken ct = default)
    {
        var contexto = await ObterContextoAsync(request.InstrutorId, request.ProgramacaoId, ct);
        var endereco = ResolverEnderecoSugerido(contexto.Instrutor);

        if (string.IsNullOrWhiteSpace(endereco))
        {
            throw new ConflitoException("Instrutor não possui e-mail corporativo ou pessoal cadastrado.");
        }

        var observacoes = Normalizar(request.Observacoes);
        ValidarObservacoes(observacoes);

        return new PreviaEmailResponse(
            contexto.Instrutor.Id,
            contexto.Instrutor.NomeCompleto,
            contexto.Programacao.Id,
            contexto.Disciplina.Id,
            contexto.Disciplina.Nome,
            contexto.Instrutor.EmailCorporativo?.Trim(),
            contexto.Instrutor.EmailPessoal?.Trim(),
            endereco,
            MontarAssunto(contexto),
            MontarCorpo(contexto, observacoes),
            observacoes);
    }

    public async Task<EnvioEmailResponse> EnviarAsync(EnviarEmailRequest request, CancellationToken ct = default)
    {
        var contexto = await ObterContextoAsync(request.InstrutorId, request.ProgramacaoId, ct);
        var endereco = request.EnderecoDestino?.Trim();
        var assunto = request.Assunto?.Trim();
        var corpo = request.Corpo?.Trim();
        var observacoes = Normalizar(request.Observacoes);

        ValidarEmail(endereco);
        ValidarAssunto(assunto);
        ValidarCorpo(corpo);
        ValidarObservacoes(observacoes);

        var copias = NormalizarCopias(request.EmailsCopia, endereco!);
        var emailsCopia = copias.Count > 0 ? string.Join(", ", copias) : null;
        corpo = GarantirAssinatura(corpo!);

        EmailSendResult resultado;
        try
        {
            resultado = await _emailSender.EnviarAsync(endereco!, assunto!, corpo!, copias, ct);
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            resultado = new EmailSendResult(false, "Falha inesperada no envio de e-mail.");
        }

        var detalheFalha = resultado.Sucesso
            ? null
            : Truncar(resultado.DetalheFalha ?? "Falha no envio do e-mail.", LimiteDetalheFalha);

        var envio = new EmailEnvio(
            contexto.Instrutor.Id,
            contexto.Programacao.Id,
            contexto.Disciplina.Id,
            contexto.Disciplina.Nome,
            _usuarioContexto.UsuarioId,
            endereco!,
            assunto!,
            corpo!,
            observacoes,
            resultado.Sucesso ? ResultadoEnvioEmail.Enviado : ResultadoEnvioEmail.Falha,
            detalheFalha,
            emailsCopia);

        await _envios.AdicionarAsync(envio, ct);

        await _auditoria.RegistrarAsync(
            new AuditoriaEvento(
                "Comunicacao",
                "EnvioEmail",
                OrigemOperacao.Web,
                usuarioId: _usuarioContexto.UsuarioId,
                entidade: "EmailEnvio",
                registroId: envio.Id.ToString(),
                valoresNovos: $"InstrutorId={contexto.Instrutor.Id};ProgramacaoId={contexto.Programacao.Id};Destinatario={endereco};Assunto={assunto}{(emailsCopia is null ? string.Empty : $";EmailsCopia={emailsCopia}")}",
                resultado: resultado.Sucesso ? "Sucesso" : "Falha"),
            ct);

        return new EnvioEmailResponse(
            envio.Id,
            resultado.Sucesso,
            envio.Resultado,
            envio.DetalheFalha,
            envio.DataHoraUtc);
    }

    public async Task<IReadOnlyList<EmailEnvioResponse>> ListarHistoricoAsync(
        int? instrutorId = null,
        int? programacaoId = null,
        CancellationToken ct = default)
    {
        var envios = await _query.ListarEnviosAsync(instrutorId, programacaoId, ct);

        return envios
            .OrderByDescending(e => e.DataHoraUtc)
            .ThenByDescending(e => e.Id)
            .Select(EmailEnvioResponse.De)
            .ToList();
    }

    private async Task<ContextoEmail> ObterContextoAsync(int instrutorId, int programacaoId, CancellationToken ct)
    {
        var programacao = await _query.ObterProgramacaoCompletaAsync(programacaoId, ct)
            ?? throw new NaoEncontradoException("Programação");

        if (programacao.InstrutorId is null || programacao.Instrutor is null)
        {
            throw new ConflitoException("A programação não possui instrutor vinculado.");
        }

        if (programacao.InstrutorId != instrutorId)
        {
            throw new ConflitoException("A programação não está vinculada ao instrutor informado.");
        }

        var disciplina = programacao.Disciplina
            ?? throw new NaoEncontradoException("Disciplina");
        _ = programacao.Curso ?? throw new NaoEncontradoException("Curso");
        _ = programacao.Turma ?? throw new NaoEncontradoException("Turma");
        _ = disciplina.Modulo ?? throw new NaoEncontradoException("Módulo");

        return new ContextoEmail(programacao, programacao.Instrutor, disciplina);
    }

    private static string ResolverEnderecoSugerido(Instrutor instrutor)
    {
        if (!string.IsNullOrWhiteSpace(instrutor.EmailCorporativo))
        {
            return instrutor.EmailCorporativo.Trim();
        }

        return instrutor.EmailPessoal?.Trim() ?? string.Empty;
    }

    private static string MontarAssunto(ContextoEmail contexto)
    {
        var assunto = $"Programação de aulas - {contexto.Disciplina.Nome} ({contexto.Programacao.Turma.Codigo})";
        return Truncar(assunto, LimiteAssunto);
    }

    private string MontarCorpo(ContextoEmail contexto, string? observacoes)
    {
        var programacao = contexto.Programacao;
        var disciplina = contexto.Disciplina;
        var ambiente = string.IsNullOrWhiteSpace(programacao.Ambiente?.Nome)
            ? "Não definido"
            : programacao.Ambiente!.Nome;

        var sb = new StringBuilder();
        sb.AppendLine($"Olá, {contexto.Instrutor.NomeCompleto}.");
        sb.AppendLine();
        sb.AppendLine("Seguem os dados atuais da programação:");
        sb.AppendLine();
        sb.AppendLine($"Curso: {programacao.Curso.Nome}");
        sb.AppendLine($"Módulo: {disciplina.Modulo.Nome}");
        sb.AppendLine($"Disciplina: {disciplina.Nome}");
        sb.AppendLine($"Carga horária: {disciplina.CargaHoraria} h");
        sb.AppendLine($"Data de início: {programacao.DataInicial.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)}");
        sb.AppendLine($"Data de término: {programacao.DataFinal.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)}");
        sb.AppendLine($"Dias da semana: {string.Join(", ", programacao.DiasSemana.OrderBy(d => d).Select(NomeDia))}");
        sb.AppendLine($"Horários: {programacao.HoraInicio.ToString("HH:mm", CultureInfo.InvariantCulture)} às {programacao.HoraFim.ToString("HH:mm", CultureInfo.InvariantCulture)}");
        sb.AppendLine($"Turma: {programacao.Turma.Codigo}");
        sb.AppendLine($"Ambiente: {ambiente}");
        sb.AppendLine($"Observações: {(string.IsNullOrWhiteSpace(observacoes) ? "Nenhuma" : observacoes)}");
        sb.AppendLine();
        sb.AppendLine("Atenciosamente,");
        sb.AppendLine(ObterNomeResponsavel());
        return sb.ToString().Trim();
    }

    private string GarantirAssinatura(string corpo)
    {
        var nome = ObterNomeResponsavel();
        if (corpo.Contains("Atenciosamente,", StringComparison.OrdinalIgnoreCase) &&
            corpo.Contains(nome, StringComparison.Ordinal))
        {
            return corpo;
        }

        return $"{corpo.TrimEnd()}{Environment.NewLine}{Environment.NewLine}Atenciosamente,{Environment.NewLine}{nome}";
    }

    private string ObterNomeResponsavel()
    {
        var nome = _usuarioContexto.UsuarioNome?.Trim();
        return string.IsNullOrWhiteSpace(nome) ? "Sistema SGIAA" : nome;
    }

    private static string NomeDia(DiaSemana dia) => dia switch
    {
        DiaSemana.Segunda => "Segunda-feira",
        DiaSemana.Terca => "Terça-feira",
        DiaSemana.Quarta => "Quarta-feira",
        DiaSemana.Quinta => "Quinta-feira",
        DiaSemana.Sexta => "Sexta-feira",
        DiaSemana.Sabado => "Sábado",
        DiaSemana.Domingo => "Domingo",
        _ => dia.ToString()
    };

    private static void ValidarEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ValidacaoException("Informe o e-mail de destino.");
        }

        if (email.Length > LimiteEndereco)
        {
            throw new ValidacaoException($"O e-mail de destino deve ter no máximo {LimiteEndereco} caracteres.");
        }

        if (!MailAddress.TryCreate(email, out var endereco) ||
            !endereco.Address.Equals(email, StringComparison.OrdinalIgnoreCase))
        {
            throw new ValidacaoException("E-mail de destino inválido.");
        }
    }

    private static IReadOnlyList<string> NormalizarCopias(string? emailsCopia, string enderecoPrincipal)
    {
        if (string.IsNullOrWhiteSpace(emailsCopia))
        {
            return [];
        }

        var itens = emailsCopia
            .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .ToList();

        if (itens.Count == 0)
        {
            return [];
        }

        var resultado = new List<string>();
        var vistos = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { enderecoPrincipal.Trim() };
        foreach (var item in itens)
        {
            ValidarEmailCopia(item);
            if (vistos.Add(item))
            {
                resultado.Add(item);
            }
        }

        if (resultado.Count > LimiteCopias)
        {
            throw new ValidacaoException($"Informe no máximo {LimiteCopias} e-mails em cópia.");
        }

        var normalizado = string.Join(", ", resultado);
        if (normalizado.Length > LimiteEmailsCopia)
        {
            throw new ValidacaoException(
                $"A lista de e-mails em cópia deve ter no máximo {LimiteEmailsCopia} caracteres.");
        }

        return resultado;
    }

    private static void ValidarEmailCopia(string email)
    {
        if (email.Length > LimiteEndereco)
        {
            throw new ValidacaoException(
                $"Cada e-mail em cópia deve ter no máximo {LimiteEndereco} caracteres.");
        }

        if (!MailAddress.TryCreate(email, out var endereco) ||
            !endereco.Address.Equals(email, StringComparison.OrdinalIgnoreCase))
        {
            throw new ValidacaoException($"E-mail em cópia inválido: {email}.");
        }
    }

    private static void ValidarAssunto(string? assunto)
    {
        if (string.IsNullOrWhiteSpace(assunto))
        {
            throw new ValidacaoException("Informe o assunto do e-mail.");
        }

        if (assunto.Length > LimiteAssunto)
        {
            throw new ValidacaoException($"O assunto do e-mail deve ter no máximo {LimiteAssunto} caracteres.");
        }
    }

    private static void ValidarCorpo(string? corpo)
    {
        if (string.IsNullOrWhiteSpace(corpo))
        {
            throw new ValidacaoException("Informe o conteúdo do e-mail.");
        }
    }

    private static void ValidarObservacoes(string? observacoes)
    {
        if (observacoes is not null && observacoes.Length > LimiteObservacoes)
        {
            throw new ValidacaoException($"As observações devem ter no máximo {LimiteObservacoes} caracteres.");
        }
    }

    private static string? Normalizar(string? valor)
        => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();

    private static string Truncar(string valor, int limite)
        => valor.Length <= limite ? valor : valor[..limite];

    private sealed record ContextoEmail(Programacao Programacao, Instrutor Instrutor, Disciplina Disciplina);
}

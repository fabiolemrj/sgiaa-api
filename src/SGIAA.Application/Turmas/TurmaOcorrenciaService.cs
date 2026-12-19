using SGIAA.Application.Contracts.Audit;
using SGIAA.Application.Contracts.Identity;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Application.Turmas.Dtos;
using SGIAA.Domain.Audit;
using SGIAA.Domain.Enums;
using SGIAA.Domain.Instrutores;
using SGIAA.Domain.Turmas;

namespace SGIAA.Application.Turmas;

public class TurmaOcorrenciaService : ITurmaOcorrenciaService
{
    private const string ModuloAuditoria = "Turmas";
    private const string EntidadeAuditoria = "TurmaOcorrencia";

    private readonly IRepository<TurmaOcorrencia> _ocorrencias;
    private readonly IRepository<Turma> _turmas;
    private readonly IRepository<Instrutor> _instrutores;
    private readonly IAuditoriaService _auditoria;
    private readonly IUsuarioContextoService _usuarioContexto;

    public TurmaOcorrenciaService(
        IRepository<TurmaOcorrencia> ocorrencias,
        IRepository<Turma> turmas,
        IRepository<Instrutor> instrutores,
        IAuditoriaService auditoria,
        IUsuarioContextoService usuarioContexto)
    {
        _ocorrencias = ocorrencias;
        _turmas = turmas;
        _instrutores = instrutores;
        _auditoria = auditoria;
        _usuarioContexto = usuarioContexto;
    }

    public async Task<IReadOnlyList<TurmaOcorrenciaResponse>> ListarAsync(int turmaId, CancellationToken ct = default)
    {
        await ObterTurmaAsync(turmaId, ct);

        var ocorrencias = (await _ocorrencias.ListarAsync(o => o.TurmaId == turmaId, ct))
            .OrderByDescending(o => o.DataOcorrencia)
            .ThenByDescending(o => o.Id)
            .ToList();

        var instrutores = await ObterNomesInstrutoresAsync(ocorrencias, ct);

        return ocorrencias
            .Select(o => TurmaOcorrenciaResponse.De(o, ObterNomeInstrutor(instrutores, o.InstrutorId)))
            .ToList();
    }

    public async Task<TurmaOcorrenciaResponse?> ObterPorIdAsync(int turmaId, int id, CancellationToken ct = default)
    {
        var ocorrencia = await _ocorrencias.ObterPorIdAsync(id, ct);
        if (ocorrencia is null || ocorrencia.TurmaId != turmaId)
        {
            return null;
        }

        var instrutorNome = await ObterNomeInstrutorAsync(ocorrencia.InstrutorId, ct);
        return TurmaOcorrenciaResponse.De(ocorrencia, instrutorNome);
    }

    public async Task<TurmaOcorrenciaResponse> CriarAsync(
        int turmaId,
        CriarTurmaOcorrenciaRequest request,
        CancellationToken ct = default)
    {
        var turma = await ObterTurmaAsync(turmaId, ct);
        var instrutor = await ValidarRequestAsync(turma, request.Tipo, request.DataOcorrencia, request.Descricao, request.Pontuacao, request.InstrutorId, ct);

        var ocorrencia = new TurmaOcorrencia(
            turmaId,
            request.Tipo,
            request.DataOcorrencia,
            request.Descricao,
            request.Pontuacao,
            request.InstrutorId);

        await _ocorrencias.AdicionarAsync(ocorrencia, ct);

        await _auditoria.RegistrarAsync(
            new AuditoriaEvento(
                ModuloAuditoria,
                "CriarOcorrencia",
                OrigemOperacao.Web,
                usuarioId: _usuarioContexto.UsuarioId,
                entidade: EntidadeAuditoria,
                registroId: ocorrencia.Id.ToString(),
                valoresNovos: Resumir(ocorrencia),
                resultado: "Sucesso"),
            ct);

        return TurmaOcorrenciaResponse.De(ocorrencia, instrutor?.NomeCompleto);
    }

    public async Task AtualizarAsync(
        int turmaId,
        int id,
        AtualizarTurmaOcorrenciaRequest request,
        CancellationToken ct = default)
    {
        var turma = await ObterTurmaAsync(turmaId, ct);
        var ocorrencia = await ObterOcorrenciaAsync(turmaId, id, ct);
        var instrutor = await ValidarRequestAsync(turma, request.Tipo, request.DataOcorrencia, request.Descricao, request.Pontuacao, request.InstrutorId, ct);

        var anteriores = Resumir(ocorrencia);

        ocorrencia.Atualizar(
            request.Tipo,
            request.DataOcorrencia,
            request.Descricao,
            request.Pontuacao,
            request.InstrutorId);

        await _ocorrencias.SalvarAsync(ct);

        await _auditoria.RegistrarAsync(
            new AuditoriaEvento(
                ModuloAuditoria,
                "AtualizarOcorrencia",
                OrigemOperacao.Web,
                usuarioId: _usuarioContexto.UsuarioId,
                entidade: EntidadeAuditoria,
                registroId: ocorrencia.Id.ToString(),
                valoresAnteriores: anteriores,
                valoresNovos: Resumir(ocorrencia),
                resultado: "Sucesso"),
            ct);
    }

    public async Task RemoverAsync(int turmaId, int id, CancellationToken ct = default)
    {
        var turma = await ObterTurmaAsync(turmaId, ct);
        var ocorrencia = await ObterOcorrenciaAsync(turmaId, id, ct);

        if (turma.Situacao == SituacaoTurma.Cancelada)
        {
            throw new ValidacaoException("Não é possível alterar ocorrências de uma turma cancelada.");
        }

        var anteriores = Resumir(ocorrencia);
        await _ocorrencias.RemoverAsync(ocorrencia, ct);

        await _auditoria.RegistrarAsync(
            new AuditoriaEvento(
                ModuloAuditoria,
                "RemoverOcorrencia",
                OrigemOperacao.Web,
                usuarioId: _usuarioContexto.UsuarioId,
                entidade: EntidadeAuditoria,
                registroId: id.ToString(),
                valoresAnteriores: anteriores,
                resultado: "Sucesso"),
            ct);
    }

    private async Task<Turma> ObterTurmaAsync(int turmaId, CancellationToken ct)
        => await _turmas.ObterPorIdAsync(turmaId, ct)
            ?? throw new NaoEncontradoException("Turma");

    private async Task<TurmaOcorrencia> ObterOcorrenciaAsync(int turmaId, int id, CancellationToken ct)
    {
        var ocorrencia = await _ocorrencias.ObterPorIdAsync(id, ct);
        if (ocorrencia is null || ocorrencia.TurmaId != turmaId)
        {
            throw new NaoEncontradoException("Ocorrência");
        }

        return ocorrencia;
    }

    private async Task<Instrutor?> ValidarRequestAsync(
        Turma turma,
        TipoOcorrenciaTurma tipo,
        DateOnly dataOcorrencia,
        string? descricao,
        int? pontuacao,
        int? instrutorId,
        CancellationToken ct)
    {
        if (turma.Situacao == SituacaoTurma.Cancelada)
        {
            throw new ValidacaoException("Não é possível alterar ocorrências de uma turma cancelada.");
        }

        if (!Enum.IsDefined(tipo))
        {
            throw new ValidacaoException("Tipo de ocorrência inválido.");
        }

        if (string.IsNullOrWhiteSpace(descricao))
        {
            throw new ValidacaoException("Informe a descrição da ocorrência.");
        }

        if (descricao.Trim().Length > TurmaOcorrencia.LimiteDescricao)
        {
            throw new ValidacaoException($"A descrição deve ter no máximo {TurmaOcorrencia.LimiteDescricao} caracteres.");
        }

        if (dataOcorrencia < turma.DataInicio || dataOcorrencia > turma.DataFim)
        {
            throw new ValidacaoException("A data da ocorrência deve estar entre a data inicial e a data final da turma.");
        }

        if (tipo == TipoOcorrenciaTurma.PontuacaoInstrutor)
        {
            if (pontuacao is null)
            {
                throw new ValidacaoException("Informe a pontuação do instrutor.");
            }

            if (pontuacao < TurmaOcorrencia.PontuacaoMinima || pontuacao > TurmaOcorrencia.PontuacaoMaxima)
            {
                throw new ValidacaoException(
                    $"A pontuação deve estar entre {TurmaOcorrencia.PontuacaoMinima} e {TurmaOcorrencia.PontuacaoMaxima}.");
            }

            if (instrutorId is null)
            {
                throw new ValidacaoException("Informe o instrutor para ocorrências do tipo Pontuação do instrutor.");
            }
        }
        else if (pontuacao is not null)
        {
            throw new ValidacaoException("A pontuação só é permitida para ocorrências do tipo Pontuação do instrutor.");
        }

        if (instrutorId is int idInstrutor)
        {
            var instrutor = await _instrutores.ObterPorIdAsync(idInstrutor, ct);
            if (instrutor is null)
            {
                throw new ValidacaoException("Instrutor informado não encontrado.");
            }

            return instrutor;
        }

        return null;
    }

    private async Task<Dictionary<int, string>> ObterNomesInstrutoresAsync(
        IReadOnlyList<TurmaOcorrencia> ocorrencias,
        CancellationToken ct)
    {
        var ids = ocorrencias
            .Where(o => o.InstrutorId.HasValue)
            .Select(o => o.InstrutorId!.Value)
            .Distinct()
            .ToList();

        if (ids.Count == 0)
        {
            return [];
        }

        return (await _instrutores.ListarAsync(i => ids.Contains(i.Id), ct))
            .ToDictionary(i => i.Id, i => i.NomeCompleto);
    }

    private async Task<string?> ObterNomeInstrutorAsync(int? instrutorId, CancellationToken ct)
    {
        if (instrutorId is not int id)
        {
            return null;
        }

        var instrutor = await _instrutores.ObterPorIdAsync(id, ct);
        return instrutor?.NomeCompleto;
    }

    private static string? ObterNomeInstrutor(IReadOnlyDictionary<int, string> instrutores, int? instrutorId)
        => instrutorId is int id && instrutores.TryGetValue(id, out var nome) ? nome : null;

    private static string Resumir(TurmaOcorrencia ocorrencia)
        => $"TurmaId={ocorrencia.TurmaId};Tipo={ocorrencia.Tipo};Data={ocorrencia.DataOcorrencia:yyyy-MM-dd};" +
           $"Pontuacao={ocorrencia.Pontuacao?.ToString() ?? "-"};InstrutorId={ocorrencia.InstrutorId?.ToString() ?? "-"};" +
           $"Descricao={ocorrencia.Descricao}";
}

using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Application.Instrutores.Dtos;
using SGIAA.Domain.Instrutores;

namespace SGIAA.Application.Instrutores;

public class InstrutorQualificacaoService : IInstrutorQualificacaoService
{
    private readonly IRepository<InstrutorQualificacao> _qualificacoes;

    public InstrutorQualificacaoService(IRepository<InstrutorQualificacao> qualificacoes) => _qualificacoes = qualificacoes;

    public async Task<IReadOnlyList<InstrutorQualificacaoResponse>> ListarAsync(int instrutorId, CancellationToken ct = default)
        => (await _qualificacoes.ListarAsync(x => x.InstrutorId == instrutorId, ct))
            .Select(InstrutorQualificacaoResponse.De).ToList();

    public async Task<InstrutorQualificacaoResponse?> ObterPorIdAsync(int instrutorId, int id, CancellationToken ct = default)
    {
        var qualificacao = await _qualificacoes.ObterPorIdAsync(id, ct);
        return qualificacao is null || qualificacao.InstrutorId != instrutorId ? null : InstrutorQualificacaoResponse.De(qualificacao);
    }

    public async Task<InstrutorQualificacaoResponse> CriarAsync(int instrutorId, CriarInstrutorQualificacaoRequest request, CancellationToken ct = default)
    {
        var qualificacao = new InstrutorQualificacao(
            instrutorId, request.Nome, request.Instituicao, request.CargaHoraria, request.DataConclusao, request.Descricao);

        await _qualificacoes.AdicionarAsync(qualificacao, ct);
        return InstrutorQualificacaoResponse.De(qualificacao);
    }

    public async Task AtualizarAsync(int instrutorId, int id, AtualizarInstrutorQualificacaoRequest request, CancellationToken ct = default)
    {
        var qualificacao = await _qualificacoes.ObterPorIdAsync(id, ct);
        if (qualificacao is null || qualificacao.InstrutorId != instrutorId)
        {
            throw new NaoEncontradoException("Qualificação");
        }

        qualificacao.Atualizar(request.Nome, request.Instituicao, request.CargaHoraria, request.DataConclusao, request.Descricao);
        await _qualificacoes.SalvarAsync(ct);
    }

    public async Task RemoverAsync(int instrutorId, int id, CancellationToken ct = default)
    {
        var qualificacao = await _qualificacoes.ObterPorIdAsync(id, ct);
        if (qualificacao is null || qualificacao.InstrutorId != instrutorId)
        {
            throw new NaoEncontradoException("Qualificação");
        }

        await _qualificacoes.RemoverAsync(qualificacao, ct);
    }
}

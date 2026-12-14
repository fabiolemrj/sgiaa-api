using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Application.Instrutores.Dtos;
using SGIAA.Domain.Instrutores;

namespace SGIAA.Application.Instrutores;

public class InstrutorCertificacaoService : IInstrutorCertificacaoService
{
    private readonly IRepository<InstrutorCertificacao> _certificacoes;

    public InstrutorCertificacaoService(IRepository<InstrutorCertificacao> certificacoes) => _certificacoes = certificacoes;

    public async Task<IReadOnlyList<InstrutorCertificacaoResponse>> ListarAsync(int instrutorId, CancellationToken ct = default)
        => (await _certificacoes.ListarAsync(x => x.InstrutorId == instrutorId, ct))
            .Select(InstrutorCertificacaoResponse.De).ToList();

    public async Task<InstrutorCertificacaoResponse?> ObterPorIdAsync(int instrutorId, int id, CancellationToken ct = default)
    {
        var certificacao = await _certificacoes.ObterPorIdAsync(id, ct);
        return certificacao is null || certificacao.InstrutorId != instrutorId ? null : InstrutorCertificacaoResponse.De(certificacao);
    }

    public async Task<InstrutorCertificacaoResponse> CriarAsync(int instrutorId, CriarInstrutorCertificacaoRequest request, CancellationToken ct = default)
    {
        var certificacao = new InstrutorCertificacao(
            instrutorId, request.Nome, request.Instituicao, request.CargaHoraria, request.DataConclusao, request.Descricao);

        await _certificacoes.AdicionarAsync(certificacao, ct);
        return InstrutorCertificacaoResponse.De(certificacao);
    }

    public async Task AtualizarAsync(int instrutorId, int id, AtualizarInstrutorCertificacaoRequest request, CancellationToken ct = default)
    {
        var certificacao = await _certificacoes.ObterPorIdAsync(id, ct);
        if (certificacao is null || certificacao.InstrutorId != instrutorId)
        {
            throw new NaoEncontradoException("Certificação");
        }

        certificacao.Atualizar(request.Nome, request.Instituicao, request.CargaHoraria, request.DataConclusao, request.Descricao);
        await _certificacoes.SalvarAsync(ct);
    }

    public async Task RemoverAsync(int instrutorId, int id, CancellationToken ct = default)
    {
        var certificacao = await _certificacoes.ObterPorIdAsync(id, ct);
        if (certificacao is null || certificacao.InstrutorId != instrutorId)
        {
            throw new NaoEncontradoException("Certificação");
        }

        await _certificacoes.RemoverAsync(certificacao, ct);
    }
}

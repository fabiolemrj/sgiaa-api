using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Application.Instrutores.Dtos;
using SGIAA.Domain.Instrutores;

namespace SGIAA.Application.Instrutores;

public class InstrutorFormacaoService : IInstrutorFormacaoService
{
    private readonly IRepository<InstrutorFormacao> _formacoes;

    public InstrutorFormacaoService(IRepository<InstrutorFormacao> formacoes) => _formacoes = formacoes;

    public async Task<IReadOnlyList<InstrutorFormacaoResponse>> ListarAsync(int instrutorId, CancellationToken ct = default)
        => (await _formacoes.ListarAsync(x => x.InstrutorId == instrutorId, ct))
            .Select(InstrutorFormacaoResponse.De).ToList();

    public async Task<InstrutorFormacaoResponse?> ObterPorIdAsync(int instrutorId, int id, CancellationToken ct = default)
    {
        var formacao = await _formacoes.ObterPorIdAsync(id, ct);
        return formacao is null || formacao.InstrutorId != instrutorId ? null : InstrutorFormacaoResponse.De(formacao);
    }

    public async Task<InstrutorFormacaoResponse> CriarAsync(int instrutorId, CriarInstrutorFormacaoRequest request, CancellationToken ct = default)
    {
        var formacao = new InstrutorFormacao(
            instrutorId, request.Titulo, request.Instituicao, request.CargaHoraria, request.DataConclusao, request.Descricao);

        await _formacoes.AdicionarAsync(formacao, ct);
        return InstrutorFormacaoResponse.De(formacao);
    }

    public async Task AtualizarAsync(int instrutorId, int id, AtualizarInstrutorFormacaoRequest request, CancellationToken ct = default)
    {
        var formacao = await _formacoes.ObterPorIdAsync(id, ct);
        if (formacao is null || formacao.InstrutorId != instrutorId)
        {
            throw new NaoEncontradoException("Formação");
        }

        formacao.Atualizar(request.Titulo, request.Instituicao, request.CargaHoraria, request.DataConclusao, request.Descricao);
        await _formacoes.SalvarAsync(ct);
    }

    public async Task RemoverAsync(int instrutorId, int id, CancellationToken ct = default)
    {
        var formacao = await _formacoes.ObterPorIdAsync(id, ct);
        if (formacao is null || formacao.InstrutorId != instrutorId)
        {
            throw new NaoEncontradoException("Formação");
        }

        await _formacoes.RemoverAsync(formacao, ct);
    }
}

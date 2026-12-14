using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Application.Instrutores.Dtos;
using SGIAA.Domain.Instrutores;

namespace SGIAA.Application.Instrutores;

public class InstrutorDisciplinaAptidaoService : IInstrutorDisciplinaAptidaoService
{
    private readonly IRepository<InstrutorDisciplinaAptidao> _aptidoes;

    public InstrutorDisciplinaAptidaoService(IRepository<InstrutorDisciplinaAptidao> aptidoes) => _aptidoes = aptidoes;

    public async Task<IReadOnlyList<InstrutorDisciplinaAptidaoResponse>> ListarAsync(int instrutorId, CancellationToken ct = default)
        => (await _aptidoes.ListarAsync(x => x.InstrutorId == instrutorId, ct))
            .Select(InstrutorDisciplinaAptidaoResponse.De).ToList();

    public async Task<InstrutorDisciplinaAptidaoResponse?> ObterPorIdAsync(int instrutorId, int id, CancellationToken ct = default)
    {
        var aptidao = await _aptidoes.ObterPorIdAsync(id, ct);
        return aptidao is null || aptidao.InstrutorId != instrutorId ? null : InstrutorDisciplinaAptidaoResponse.De(aptidao);
    }

    public async Task<InstrutorDisciplinaAptidaoResponse> CriarAsync(int instrutorId, CriarInstrutorDisciplinaAptidaoRequest request, CancellationToken ct = default)
    {
        var aptidao = new InstrutorDisciplinaAptidao(instrutorId, request.DisciplinaId);

        await _aptidoes.AdicionarAsync(aptidao, ct);
        return InstrutorDisciplinaAptidaoResponse.De(aptidao);
    }

    public async Task AvaliarAsync(int instrutorId, int id, AvaliarInstrutorDisciplinaAptidaoRequest request, CancellationToken ct = default)
    {
        var aptidao = await _aptidoes.ObterPorIdAsync(id, ct);
        if (aptidao is null || aptidao.InstrutorId != instrutorId)
        {
            throw new NaoEncontradoException("Aptidão");
        }

        aptidao.Avaliar(request.Status);
        await _aptidoes.SalvarAsync(ct);
    }

    public async Task RemoverAsync(int instrutorId, int id, CancellationToken ct = default)
    {
        var aptidao = await _aptidoes.ObterPorIdAsync(id, ct);
        if (aptidao is null || aptidao.InstrutorId != instrutorId)
        {
            throw new NaoEncontradoException("Aptidão");
        }

        await _aptidoes.RemoverAsync(aptidao, ct);
    }
}

using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Application.Instrutores.Dtos;
using SGIAA.Domain.Instrutores;

namespace SGIAA.Application.Instrutores;

public class InstrutorExperienciaService : IInstrutorExperienciaService
{
    private readonly IRepository<InstrutorExperiencia> _experiencias;

    public InstrutorExperienciaService(IRepository<InstrutorExperiencia> experiencias) => _experiencias = experiencias;

    public async Task<IReadOnlyList<InstrutorExperienciaResponse>> ListarAsync(int instrutorId, CancellationToken ct = default)
        => (await _experiencias.ListarAsync(x => x.InstrutorId == instrutorId, ct))
            .Select(InstrutorExperienciaResponse.De).ToList();

    public async Task<InstrutorExperienciaResponse?> ObterPorIdAsync(int instrutorId, int id, CancellationToken ct = default)
    {
        var experiencia = await _experiencias.ObterPorIdAsync(id, ct);
        return experiencia is null || experiencia.InstrutorId != instrutorId ? null : InstrutorExperienciaResponse.De(experiencia);
    }

    public async Task<InstrutorExperienciaResponse> CriarAsync(int instrutorId, CriarInstrutorExperienciaRequest request, CancellationToken ct = default)
    {
        var experiencia = new InstrutorExperiencia(
            instrutorId, request.Titulo, request.Instituicao, request.CargaHoraria, request.DataConclusao, request.Descricao);

        await _experiencias.AdicionarAsync(experiencia, ct);
        return InstrutorExperienciaResponse.De(experiencia);
    }

    public async Task AtualizarAsync(int instrutorId, int id, AtualizarInstrutorExperienciaRequest request, CancellationToken ct = default)
    {
        var experiencia = await _experiencias.ObterPorIdAsync(id, ct);
        if (experiencia is null || experiencia.InstrutorId != instrutorId)
        {
            throw new NaoEncontradoException("Experiência");
        }

        experiencia.Atualizar(request.Titulo, request.Instituicao, request.CargaHoraria, request.DataConclusao, request.Descricao);
        await _experiencias.SalvarAsync(ct);
    }

    public async Task RemoverAsync(int instrutorId, int id, CancellationToken ct = default)
    {
        var experiencia = await _experiencias.ObterPorIdAsync(id, ct);
        if (experiencia is null || experiencia.InstrutorId != instrutorId)
        {
            throw new NaoEncontradoException("Experiência");
        }

        await _experiencias.RemoverAsync(experiencia, ct);
    }
}

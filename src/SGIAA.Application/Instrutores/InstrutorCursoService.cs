using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Application.Instrutores.Dtos;
using SGIAA.Domain.Instrutores;

namespace SGIAA.Application.Instrutores;

public class InstrutorCursoService : IInstrutorCursoService
{
    private readonly IRepository<InstrutorCurso> _cursos;

    public InstrutorCursoService(IRepository<InstrutorCurso> cursos) => _cursos = cursos;

    public async Task<IReadOnlyList<InstrutorCursoResponse>> ListarAsync(int instrutorId, CancellationToken ct = default)
        => (await _cursos.ListarAsync(x => x.InstrutorId == instrutorId, ct))
            .Select(InstrutorCursoResponse.De).ToList();

    public async Task<InstrutorCursoResponse?> ObterPorIdAsync(int instrutorId, int id, CancellationToken ct = default)
    {
        var curso = await _cursos.ObterPorIdAsync(id, ct);
        return curso is null || curso.InstrutorId != instrutorId ? null : InstrutorCursoResponse.De(curso);
    }

    public async Task<InstrutorCursoResponse> CriarAsync(int instrutorId, CriarInstrutorCursoRequest request, CancellationToken ct = default)
    {
        var curso = new InstrutorCurso(
            instrutorId, request.Nome, request.Instituicao, request.CargaHoraria, request.DataConclusao, request.Descricao);

        await _cursos.AdicionarAsync(curso, ct);
        return InstrutorCursoResponse.De(curso);
    }

    public async Task AtualizarAsync(int instrutorId, int id, AtualizarInstrutorCursoRequest request, CancellationToken ct = default)
    {
        var curso = await _cursos.ObterPorIdAsync(id, ct);
        if (curso is null || curso.InstrutorId != instrutorId)
        {
            throw new NaoEncontradoException("Curso do instrutor");
        }

        curso.Atualizar(request.Nome, request.Instituicao, request.CargaHoraria, request.DataConclusao, request.Descricao);
        await _cursos.SalvarAsync(ct);
    }

    public async Task RemoverAsync(int instrutorId, int id, CancellationToken ct = default)
    {
        var curso = await _cursos.ObterPorIdAsync(id, ct);
        if (curso is null || curso.InstrutorId != instrutorId)
        {
            throw new NaoEncontradoException("Curso do instrutor");
        }

        await _cursos.RemoverAsync(curso, ct);
    }
}

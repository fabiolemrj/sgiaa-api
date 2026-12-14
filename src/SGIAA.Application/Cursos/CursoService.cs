using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Cursos.Dtos;
using SGIAA.Application.Exceptions;
using SGIAA.Domain.Academico;

namespace SGIAA.Application.Cursos;

public class CursoService : ICursoService
{
    private readonly IRepository<Curso> _cursos;

    public CursoService(IRepository<Curso> cursos) => _cursos = cursos;

    public async Task<CursoResponse?> ObterPorIdAsync(int id, CancellationToken ct = default)
    {
        var curso = await _cursos.ObterPorIdAsync(id, ct);
        return curso is null ? null : CursoResponse.De(curso);
    }

    public async Task<IReadOnlyList<CursoResponse>> ListarAsync(CancellationToken ct = default)
    {
        var cursos = await _cursos.ListarAsync(ct);
        return cursos.Select(CursoResponse.De).ToList();
    }

    public async Task<CursoResponse> CriarAsync(CriarCursoRequest request, CancellationToken ct = default)
    {
        var curso = new Curso(request.Nome, request.CargaHorariaTotal, request.Descricao);
        await _cursos.AdicionarAsync(curso, ct);
        return CursoResponse.De(curso);
    }

    public async Task AtualizarAsync(int id, AtualizarCursoRequest request, CancellationToken ct = default)
    {
        var curso = await _cursos.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Curso");

        curso.Atualizar(request.Nome, request.CargaHorariaTotal, request.Descricao);
        await _cursos.SalvarAsync(ct);
    }

    public async Task InativarAsync(int id, CancellationToken ct = default)
    {
        var curso = await _cursos.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Curso");

        curso.Inativar();
        await _cursos.SalvarAsync(ct);
    }
}

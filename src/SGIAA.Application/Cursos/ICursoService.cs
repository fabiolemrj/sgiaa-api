using SGIAA.Application.Cursos.Dtos;

namespace SGIAA.Application.Cursos;

public interface ICursoService
{
    Task<CursoResponse?> ObterPorIdAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<CursoResponse>> ListarAsync(CancellationToken ct = default);

    Task<CursoResponse> CriarAsync(CriarCursoRequest request, CancellationToken ct = default);

    Task AtualizarAsync(int id, AtualizarCursoRequest request, CancellationToken ct = default);

    Task InativarAsync(int id, CancellationToken ct = default);
}

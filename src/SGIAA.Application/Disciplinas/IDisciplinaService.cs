using SGIAA.Application.Disciplinas.Dtos;

namespace SGIAA.Application.Disciplinas;

public interface IDisciplinaService
{
    Task<DisciplinaResponse?> ObterPorIdAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<DisciplinaResponse>> ListarAsync(CancellationToken ct = default);

    Task<DisciplinaResponse> CriarAsync(CriarDisciplinaRequest request, CancellationToken ct = default);

    Task AtualizarAsync(int id, AtualizarDisciplinaRequest request, CancellationToken ct = default);

    Task InativarAsync(int id, CancellationToken ct = default);
}

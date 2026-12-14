using SGIAA.Application.Academico.Dtos;

namespace SGIAA.Application.Academico;

public interface IDisciplinaSequenciaService
{
    Task<IReadOnlyList<DisciplinaSequenciaResponse>> ListarAsync(int cursoId, CancellationToken ct = default);

    Task<DisciplinaSequenciaResponse?> ObterPorIdAsync(int cursoId, int id, CancellationToken ct = default);

    Task<DisciplinaSequenciaResponse> CriarAsync(int cursoId, CriarDisciplinaSequenciaRequest request, CancellationToken ct = default);

    Task AtualizarAsync(int cursoId, int id, AtualizarDisciplinaSequenciaRequest request, CancellationToken ct = default);

    Task RemoverAsync(int cursoId, int id, CancellationToken ct = default);
}

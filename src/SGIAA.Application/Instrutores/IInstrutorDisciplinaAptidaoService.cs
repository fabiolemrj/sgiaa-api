using SGIAA.Application.Instrutores.Dtos;

namespace SGIAA.Application.Instrutores;

public interface IInstrutorDisciplinaAptidaoService
{
    Task<IReadOnlyList<InstrutorDisciplinaAptidaoResponse>> ListarAsync(int instrutorId, CancellationToken ct = default);

    Task<InstrutorDisciplinaAptidaoResponse?> ObterPorIdAsync(int instrutorId, int id, CancellationToken ct = default);

    Task<InstrutorDisciplinaAptidaoResponse> CriarAsync(int instrutorId, CriarInstrutorDisciplinaAptidaoRequest request, CancellationToken ct = default);

    Task AvaliarAsync(int instrutorId, int id, AvaliarInstrutorDisciplinaAptidaoRequest request, CancellationToken ct = default);

    Task RemoverAsync(int instrutorId, int id, CancellationToken ct = default);
}

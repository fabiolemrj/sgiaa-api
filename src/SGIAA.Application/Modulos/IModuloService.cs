using SGIAA.Application.Modulos.Dtos;

namespace SGIAA.Application.Modulos;

public interface IModuloService
{
    Task<ModuloResponse?> ObterPorIdAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<ModuloResponse>> ListarAsync(CancellationToken ct = default);

    Task<ModuloResponse> CriarAsync(CriarModuloRequest request, CancellationToken ct = default);

    Task AtualizarAsync(int id, AtualizarModuloRequest request, CancellationToken ct = default);

    Task InativarAsync(int id, CancellationToken ct = default);
}

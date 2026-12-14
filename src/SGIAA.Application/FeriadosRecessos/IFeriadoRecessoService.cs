using SGIAA.Application.FeriadosRecessos.Dtos;

namespace SGIAA.Application.FeriadosRecessos;

public interface IFeriadoRecessoService
{
    Task<FeriadoRecessoResponse?> ObterPorIdAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<FeriadoRecessoResponse>> ListarAsync(CancellationToken ct = default);

    Task<FeriadoRecessoResponse> CriarAsync(CriarFeriadoRecessoRequest request, CancellationToken ct = default);

    Task AtualizarAsync(int id, AtualizarFeriadoRecessoRequest request, CancellationToken ct = default);

    Task RemoverAsync(int id, CancellationToken ct = default);
}

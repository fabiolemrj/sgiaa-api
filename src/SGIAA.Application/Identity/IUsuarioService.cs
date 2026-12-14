using SGIAA.Application.Identity.Dtos;

namespace SGIAA.Application.Identity;

public interface IUsuarioService
{
    Task<IReadOnlyList<UsuarioResponse>> ListarAsync(CancellationToken ct = default);

    Task<UsuarioResponse?> ObterPorIdAsync(int id, CancellationToken ct = default);

    Task<UsuarioResponse> CriarAsync(CriarUsuarioRequest request, CancellationToken ct = default);

    Task AtualizarAsync(int id, AtualizarUsuarioRequest request, CancellationToken ct = default);

    Task TrocarSenhaAsync(int id, TrocarSenhaRequest request, CancellationToken ct = default);

    Task AtivarAsync(int id, CancellationToken ct = default);

    Task InativarAsync(int id, CancellationToken ct = default);
}

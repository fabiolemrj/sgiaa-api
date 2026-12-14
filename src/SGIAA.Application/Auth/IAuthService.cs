using SGIAA.Application.Auth.Dtos;

namespace SGIAA.Application.Auth;

public interface IAuthService
{
    Task<TokenResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);

    Task<TokenResponse> RefreshAsync(RefreshRequest request, CancellationToken ct = default);

    Task LogoutAsync(RefreshRequest request, CancellationToken ct = default);
}

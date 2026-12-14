using Microsoft.Extensions.Options;
using SGIAA.Application.Auth.Dtos;
using SGIAA.Application.Contracts.Audit;
using SGIAA.Application.Contracts.Identity;
using SGIAA.Application.Exceptions;
using SGIAA.Application.Options;
using SGIAA.Domain.Audit;
using SGIAA.Domain.Enums;
using SGIAA.Domain.Identity;

namespace SGIAA.Application.Auth;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarios;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IAuditoriaService _auditoria;
    private readonly JwtOptions _jwtOptions;

    public AuthService(
        IUsuarioRepository usuarios,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IAuditoriaService auditoria,
        IOptions<JwtOptions> jwtOptions)
    {
        _usuarios = usuarios;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _auditoria = auditoria;
        _jwtOptions = jwtOptions.Value;
    }

    public async Task<TokenResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var usuario = await _usuarios.ObterPorEmailAsync(email, ct);

        if (usuario is null || !usuario.Ativo || !_passwordHasher.Verificar(request.Senha, usuario.PasswordHash))
        {
            await _auditoria.RegistrarAsync(new AuditoriaEvento(
                "Identidade", "Login", OrigemOperacao.Web,
                resultado: "Falha",
                correlacaoId: null), ct);

            throw new AutenticacaoException("Credenciais inválidas.");
        }

        return await EmitirTokensAsync(usuario, ct);
    }

    public async Task<TokenResponse> RefreshAsync(RefreshRequest request, CancellationToken ct = default)
    {
        var token = await _usuarios.ObterRefreshTokenAsync(request.RefreshToken, ct);

        if (token is null || !token.EstaAtivo())
        {
            throw new AutenticacaoException("Refresh token inválido ou expirado.");
        }

        token.Revogar();

        var usuario = await _usuarios.ObterPorIdAsync(token.UsuarioId, ct);
        if (usuario is null || !usuario.Ativo)
        {
            throw new AutenticacaoException("Usuário inativo ou inexistente.");
        }

        return await EmitirTokensAsync(usuario, ct);
    }

    public async Task LogoutAsync(RefreshRequest request, CancellationToken ct = default)
    {
        var token = await _usuarios.ObterRefreshTokenAsync(request.RefreshToken, ct);

        if (token is not null && token.EstaAtivo())
        {
            token.Revogar();
            await _usuarios.AdicionarRefreshTokenAsync(token, ct);
        }
    }

    private async Task<TokenResponse> EmitirTokensAsync(Usuario usuario, CancellationToken ct)
    {
        var permissoes = await _usuarios.ObterPermissoesAsync(usuario.Id, ct);

        var accessToken = _tokenService.GerarAccessToken(usuario.Id, usuario.Nome, usuario.Email, permissoes);
        var refreshToken = _tokenService.GerarRefreshToken();
        var expiraEm = DateTime.UtcNow.AddMinutes(_jwtOptions.AccessTokenMinutes);

        await _usuarios.AdicionarRefreshTokenAsync(new RefreshToken(
            usuario.Id,
            refreshToken,
            DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenDays)), ct);

        await _auditoria.RegistrarAsync(new AuditoriaEvento(
            "Identidade", "Login", OrigemOperacao.Web,
            usuarioId: usuario.Id,
            resultado: "Sucesso"), ct);

        return new TokenResponse(accessToken, refreshToken, expiraEm);
    }
}

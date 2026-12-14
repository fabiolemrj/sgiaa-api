using Microsoft.Extensions.Options;
using SGIAA.Application.Auth;
using SGIAA.Application.Auth.Dtos;
using SGIAA.Application.Contracts.Audit;
using SGIAA.Application.Contracts.Identity;
using SGIAA.Application.Exceptions;
using SGIAA.Application.Options;
using SGIAA.Domain.Audit;
using SGIAA.Domain.Identity;

namespace SGIAA.Application.Tests;

public class AuthServiceTests
{
    private sealed class FakeUsuarioRepository : IUsuarioRepository
    {
        public Usuario? Usuario { get; set; }
        public List<string> Permissoes { get; } = [];
        public RefreshToken? RefreshToken { get; set; }
        public int RefreshTokensAdicionados { get; private set; }

        public Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken ct = default)
            => Task.FromResult(Usuario);

        public Task<Usuario?> ObterPorIdAsync(int id, CancellationToken ct = default)
            => Task.FromResult(Usuario);

        public Task<IReadOnlyList<string>> ObterPermissoesAsync(int usuarioId, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<string>>(Permissoes);

        public Task AdicionarAsync(Usuario usuario, CancellationToken ct = default)
            => Task.CompletedTask;

        public Task AdicionarRefreshTokenAsync(RefreshToken token, CancellationToken ct = default)
        {
            RefreshTokensAdicionados++;
            return Task.CompletedTask;
        }

        public Task<RefreshToken?> ObterRefreshTokenAsync(string token, CancellationToken ct = default)
            => Task.FromResult(RefreshToken);
    }

    private sealed class FakePasswordHasher : IPasswordHasher
    {
        public string Hash(string senha) => $"hash:{senha}";

        public bool Verificar(string senha, string hash) => hash == $"hash:{senha}";
    }

    private sealed class FakeTokenService : ITokenService
    {
        public string GerarAccessToken(int usuarioId, string nome, string email, IEnumerable<string> permissoes)
            => "access-token";

        public string GerarRefreshToken() => "refresh-token";
    }

    private sealed class FakeAuditoriaService : IAuditoriaService
    {
        public int Eventos { get; private set; }

        public Task RegistrarAsync(AuditoriaEvento evento, CancellationToken ct = default)
        {
            Eventos++;
            return Task.CompletedTask;
        }
    }

    private static AuthService CriarServico(FakeUsuarioRepository usuarios, FakePasswordHasher hasher)
    {
        var options = Microsoft.Extensions.Options.Options.Create(new JwtOptions { AccessTokenMinutes = 60, RefreshTokenDays = 14 });
        return new AuthService(usuarios, hasher, new FakeTokenService(), new FakeAuditoriaService(), options);
    }

    [Fact]
    public async Task Login_CredenciaisValidas_RetornaTokens()
    {
        var usuarios = new FakeUsuarioRepository
        {
            Usuario = new Usuario("João", "joao@teste.com", "hash:senha"),
        };
        usuarios.Permissoes.Add("PERM1");

        var resultado = await CriarServico(usuarios, new FakePasswordHasher())
            .LoginAsync(new LoginRequest("joao@teste.com", "senha"));

        Assert.Equal("access-token", resultado.AccessToken);
        Assert.Equal("refresh-token", resultado.RefreshToken);
        Assert.Equal(1, usuarios.RefreshTokensAdicionados);
    }

    [Fact]
    public async Task Login_SenhaIncorreta_LancaAutenticacaoException()
    {
        var usuarios = new FakeUsuarioRepository
        {
            Usuario = new Usuario("João", "joao@teste.com", "hash:correta"),
        };

        var servico = CriarServico(usuarios, new FakePasswordHasher());

        await Assert.ThrowsAsync<AutenticacaoException>(
            () => servico.LoginAsync(new LoginRequest("joao@teste.com", "errada")));
    }

    [Fact]
    public async Task Login_UsuarioInativo_LancaAutenticacaoException()
    {
        var usuario = new Usuario("João", "joao@teste.com", "hash:senha");
        usuario.Inativar();

        var servico = CriarServico(new FakeUsuarioRepository { Usuario = usuario }, new FakePasswordHasher());

        await Assert.ThrowsAsync<AutenticacaoException>(
            () => servico.LoginAsync(new LoginRequest("joao@teste.com", "senha")));
    }

    [Fact]
    public async Task Refresh_TokenInvalido_LancaAutenticacaoException()
    {
        var servico = CriarServico(new FakeUsuarioRepository(), new FakePasswordHasher());

        await Assert.ThrowsAsync<AutenticacaoException>(
            () => servico.RefreshAsync(new RefreshRequest("token-invalido")));
    }
}

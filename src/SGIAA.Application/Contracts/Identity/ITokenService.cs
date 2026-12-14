namespace SGIAA.Application.Contracts.Identity;

public interface ITokenService
{
    string GerarAccessToken(int usuarioId, string nome, string email, IEnumerable<string> permissoes);

    string GerarRefreshToken();
}

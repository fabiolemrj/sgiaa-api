using SGIAA.Domain.Identity;

namespace SGIAA.Application.Identity.Dtos;

public record CriarUsuarioRequest(string Nome, string Email, string Senha);

public record AtualizarUsuarioRequest(string Nome, string Email);

public record TrocarSenhaRequest(string NovaSenha);

public record VincularPerfilRequest(int PerfilId);

public record UsuarioResponse(int Id, string Nome, string Email, bool Ativo)
{
    public static UsuarioResponse De(Usuario usuario) => new(
        usuario.Id, usuario.Nome, usuario.Email, usuario.Ativo);
}

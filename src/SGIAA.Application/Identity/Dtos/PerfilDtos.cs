using SGIAA.Domain.Identity;

namespace SGIAA.Application.Identity.Dtos;

public record CriarPerfilRequest(string Nome, string? Descricao = null);

public record AtualizarPerfilRequest(string Nome, string? Descricao = null);

public record VincularPermissaoRequest(int PermissaoId);

public record PerfilResponse(int Id, string Nome, string? Descricao)
{
    public static PerfilResponse De(Perfil perfil) => new(perfil.Id, perfil.Nome, perfil.Descricao);
}

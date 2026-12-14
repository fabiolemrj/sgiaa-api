using SGIAA.Domain.Identity;

namespace SGIAA.Application.Identity.Dtos;

public record PermissaoResponse(int Id, string Nome, string? Descricao)
{
    public static PermissaoResponse De(Permissao permissao) => new(permissao.Id, permissao.Nome, permissao.Descricao);
}

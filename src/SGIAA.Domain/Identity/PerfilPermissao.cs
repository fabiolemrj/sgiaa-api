namespace SGIAA.Domain.Identity;

/// <summary>Associação N:N entre perfil e permissão.</summary>
public class PerfilPermissao
{
    public int PerfilId { get; private set; }
    public int PermissaoId { get; private set; }

    public Perfil Perfil { get; private set; } = null!;
    public Permissao Permissao { get; private set; } = null!;

    private PerfilPermissao() { }

    public PerfilPermissao(int perfilId, int permissaoId)
    {
        PerfilId = perfilId;
        PermissaoId = permissaoId;
    }
}

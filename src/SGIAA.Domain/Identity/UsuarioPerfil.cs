namespace SGIAA.Domain.Identity;

/// <summary>Associação N:N entre usuário e perfil.</summary>
public class UsuarioPerfil
{
    public int UsuarioId { get; private set; }
    public int PerfilId { get; private set; }

    public Usuario Usuario { get; private set; } = null!;
    public Perfil Perfil { get; private set; } = null!;

    private UsuarioPerfil() { }

    public UsuarioPerfil(int usuarioId, int perfilId)
    {
        UsuarioId = usuarioId;
        PerfilId = perfilId;
    }
}

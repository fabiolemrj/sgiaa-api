using SGIAA.Domain.Common;

namespace SGIAA.Domain.Identity;

public class Permissao : BaseEntity
{
    public string Nome { get; private set; } = string.Empty;
    public string? Descricao { get; private set; }

    public ICollection<PerfilPermissao> Perfis { get; private set; } = new List<PerfilPermissao>();

    private Permissao() { }

    public Permissao(string nome, string? descricao = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);
        Nome = nome.Trim();
        Descricao = descricao;
    }
}

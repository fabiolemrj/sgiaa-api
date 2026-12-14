using SGIAA.Domain.Common;

namespace SGIAA.Domain.Ambientes;

public class Recurso : BaseEntity
{
    public string Nome { get; private set; } = string.Empty;

    public ICollection<AmbienteRecurso> Ambientes { get; private set; } = new List<AmbienteRecurso>();

    private Recurso() { }

    public Recurso(string nome)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);
        Nome = nome.Trim();
    }

    public void Atualizar(string nome)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);
        Nome = nome.Trim();
    }
}

using SGIAA.Domain.Common;
using SGIAA.Domain.Enums;

namespace SGIAA.Domain.Ambientes;

public class Ambiente : BaseEntity
{
    public string Nome { get; private set; } = string.Empty;
    public string? Descricao { get; private set; }
    public int CapacidadeMaxima { get; private set; }
    public StatusAtivo Situacao { get; private set; }

    public ICollection<AmbienteRecurso> Recursos { get; private set; } = new List<AmbienteRecurso>();

    private Ambiente() { }

    public Ambiente(string nome, int capacidadeMaxima, string? descricao = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);

        Nome = nome.Trim();
        CapacidadeMaxima = capacidadeMaxima;
        Descricao = descricao;
        Situacao = StatusAtivo.Ativo;
    }

    public void Atualizar(string nome, int capacidadeMaxima, string? descricao)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);
        Nome = nome.Trim();
        CapacidadeMaxima = capacidadeMaxima;
        Descricao = descricao;
    }

    public void Ativar() => Situacao = StatusAtivo.Ativo;

    public void Inativar() => Situacao = StatusAtivo.Inativo;
}

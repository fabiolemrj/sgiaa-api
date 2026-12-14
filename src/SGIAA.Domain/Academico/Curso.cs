using SGIAA.Domain.Common;
using SGIAA.Domain.Enums;

namespace SGIAA.Domain.Academico;

public class Curso : BaseEntity
{
    public string Nome { get; private set; } = string.Empty;
    public string? Descricao { get; private set; }
    public int CargaHorariaTotal { get; private set; }
    public StatusAtivo Situacao { get; private set; }

    public ICollection<Modulo> Modulos { get; private set; } = new List<Modulo>();

    private Curso() { }

    public Curso(string nome, int cargaHorariaTotal, string? descricao = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);

        Nome = nome.Trim();
        CargaHorariaTotal = cargaHorariaTotal;
        Descricao = descricao;
        Situacao = StatusAtivo.Ativo;
    }

    public void Atualizar(string nome, int cargaHorariaTotal, string? descricao)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);
        Nome = nome.Trim();
        CargaHorariaTotal = cargaHorariaTotal;
        Descricao = descricao;
    }

    public void Ativar() => Situacao = StatusAtivo.Ativo;

    public void Inativar() => Situacao = StatusAtivo.Inativo;
}

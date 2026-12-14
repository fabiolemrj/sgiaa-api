using SGIAA.Domain.Common;
using SGIAA.Domain.Enums;

namespace SGIAA.Domain.Academico;

public class Modulo : BaseEntity
{
    public int CursoId { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string? Descricao { get; private set; }
    public int Ordem { get; private set; }
    public StatusAtivo Situacao { get; private set; }

    public Curso Curso { get; private set; } = null!;
    public ICollection<Disciplina> Disciplinas { get; private set; } = new List<Disciplina>();

    private Modulo() { }

    public Modulo(int cursoId, string nome, int ordem, string? descricao = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);

        CursoId = cursoId;
        Nome = nome.Trim();
        Ordem = ordem;
        Descricao = descricao;
        Situacao = StatusAtivo.Ativo;
    }

    public void Atualizar(string nome, string? descricao, int ordem)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);
        Nome = nome.Trim();
        Descricao = descricao;
        Ordem = ordem;
    }

    public void Ativar() => Situacao = StatusAtivo.Ativo;

    public void Inativar() => Situacao = StatusAtivo.Inativo;
}

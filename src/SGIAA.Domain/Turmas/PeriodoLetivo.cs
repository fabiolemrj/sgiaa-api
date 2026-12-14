using SGIAA.Domain.Common;
using SGIAA.Domain.Enums;

namespace SGIAA.Domain.Turmas;

public class PeriodoLetivo : BaseEntity
{
    public string Nome { get; private set; } = string.Empty;
    public DateOnly DataInicial { get; private set; }
    public DateOnly DataFinal { get; private set; }
    public StatusAtivo Situacao { get; private set; }

    public ICollection<Turma> Turmas { get; private set; } = new List<Turma>();

    private PeriodoLetivo() { }

    public PeriodoLetivo(string nome, DateOnly dataInicial, DateOnly dataFinal)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);

        Nome = nome.Trim();
        DataInicial = dataInicial;
        DataFinal = dataFinal;
        Situacao = StatusAtivo.Ativo;
    }

    public void Atualizar(string nome, DateOnly dataInicial, DateOnly dataFinal)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);
        Nome = nome.Trim();
        DataInicial = dataInicial;
        DataFinal = dataFinal;
    }

    public void Ativar() => Situacao = StatusAtivo.Ativo;

    public void Inativar() => Situacao = StatusAtivo.Inativo;
}

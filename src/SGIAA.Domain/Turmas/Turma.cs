using SGIAA.Domain.Academico;
using SGIAA.Domain.Common;
using SGIAA.Domain.Enums;

namespace SGIAA.Domain.Turmas;

public class Turma : BaseEntity
{
    public string Codigo { get; private set; } = string.Empty;
    public int CursoId { get; private set; }
    public int? PeriodoLetivoId { get; private set; }
    public DateOnly DataInicio { get; private set; }
    public DateOnly DataFim { get; private set; }
    public int QuantidadeAlunos { get; private set; }
    public SituacaoTurma Situacao { get; private set; }

    public Curso Curso { get; private set; } = null!;
    public PeriodoLetivo? PeriodoLetivo { get; private set; }
    public ICollection<TurmaOcorrencia> Ocorrencias { get; private set; } = new List<TurmaOcorrencia>();

    private Turma() { }

    public Turma(
        string codigo,
        int cursoId,
        DateOnly dataInicio,
        DateOnly dataFim,
        int quantidadeAlunos,
        int? periodoLetivoId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(codigo);

        Codigo = codigo.Trim();
        CursoId = cursoId;
        DataInicio = dataInicio;
        DataFim = dataFim;
        QuantidadeAlunos = quantidadeAlunos;
        PeriodoLetivoId = periodoLetivoId;
        Situacao = SituacaoTurma.Ativa;
    }

    public void Atualizar(
        string codigo,
        DateOnly dataInicio,
        DateOnly dataFim,
        int quantidadeAlunos,
        int? periodoLetivoId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(codigo);
        Codigo = codigo.Trim();
        DataInicio = dataInicio;
        DataFim = dataFim;
        QuantidadeAlunos = quantidadeAlunos;
        PeriodoLetivoId = periodoLetivoId;
    }

    public void Cancelar() => Situacao = SituacaoTurma.Cancelada;

    public void Concluir() => Situacao = SituacaoTurma.Concluida;
}

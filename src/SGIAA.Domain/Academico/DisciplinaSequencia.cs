using SGIAA.Domain.Common;

namespace SGIAA.Domain.Academico;

/// <summary>
/// Sequência opcional de realização das disciplinas no contexto de um curso.
/// Somente disciplinas incluídas aqui participam da sequência.
/// </summary>
public class DisciplinaSequencia : BaseEntity
{
    public int CursoId { get; private set; }
    public int DisciplinaId { get; private set; }
    public int Ordem { get; private set; }

    public Curso Curso { get; private set; } = null!;
    public Disciplina Disciplina { get; private set; } = null!;

    private DisciplinaSequencia() { }

    public DisciplinaSequencia(int cursoId, int disciplinaId, int ordem)
    {
        if (ordem <= 0)
        {
            throw new ArgumentException("A ordem deve ser um inteiro positivo.", nameof(ordem));
        }

        CursoId = cursoId;
        DisciplinaId = disciplinaId;
        Ordem = ordem;
    }

    public void AlterarOrdem(int ordem)
    {
        if (ordem <= 0)
        {
            throw new ArgumentException("A ordem deve ser um inteiro positivo.", nameof(ordem));
        }

        Ordem = ordem;
    }
}

using SGIAA.Domain.Academico;
using SGIAA.Domain.Common;
using SGIAA.Domain.Enums;

namespace SGIAA.Domain.Instrutores;

public class InstrutorDisciplinaAptidao : BaseEntity
{
    public int InstrutorId { get; private set; }
    public int DisciplinaId { get; private set; }
    public StatusAptidao Status { get; private set; }

    public Instrutor Instrutor { get; private set; } = null!;
    public Disciplina Disciplina { get; private set; } = null!;

    private InstrutorDisciplinaAptidao() { }

    public InstrutorDisciplinaAptidao(int instrutorId, int disciplinaId)
    {
        InstrutorId = instrutorId;
        DisciplinaId = disciplinaId;
        Status = StatusAptidao.Pendente;
    }

    public void Avaliar(StatusAptidao status) => Status = status;
}

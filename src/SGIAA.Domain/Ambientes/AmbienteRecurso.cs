namespace SGIAA.Domain.Ambientes;

/// <summary>Associação N:N entre ambiente e recurso.</summary>
public class AmbienteRecurso
{
    public int AmbienteId { get; private set; }
    public int RecursoId { get; private set; }

    public Ambiente Ambiente { get; private set; } = null!;
    public Recurso Recurso { get; private set; } = null!;

    private AmbienteRecurso() { }

    public AmbienteRecurso(int ambienteId, int recursoId)
    {
        AmbienteId = ambienteId;
        RecursoId = recursoId;
    }
}

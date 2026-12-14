using SGIAA.Domain.Academico;

namespace SGIAA.Application.Academico.Dtos;

public record CriarDisciplinaSequenciaRequest(int DisciplinaId, int Ordem);

public record AtualizarDisciplinaSequenciaRequest(int Ordem);

public record DisciplinaSequenciaResponse(int Id, int CursoId, int DisciplinaId, int Ordem)
{
    public static DisciplinaSequenciaResponse De(DisciplinaSequencia sequencia) => new(
        sequencia.Id, sequencia.CursoId, sequencia.DisciplinaId, sequencia.Ordem);
}

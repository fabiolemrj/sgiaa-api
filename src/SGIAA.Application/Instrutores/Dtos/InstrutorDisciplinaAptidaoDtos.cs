using SGIAA.Domain.Enums;
using SGIAA.Domain.Instrutores;

namespace SGIAA.Application.Instrutores.Dtos;

public record CriarInstrutorDisciplinaAptidaoRequest(int DisciplinaId);

public record AvaliarInstrutorDisciplinaAptidaoRequest(StatusAptidao Status);

public record InstrutorDisciplinaAptidaoResponse(int Id, int InstrutorId, int DisciplinaId, StatusAptidao Status)
{
    public static InstrutorDisciplinaAptidaoResponse De(InstrutorDisciplinaAptidao aptidao) => new(
        aptidao.Id,
        aptidao.InstrutorId,
        aptidao.DisciplinaId,
        aptidao.Status);
}

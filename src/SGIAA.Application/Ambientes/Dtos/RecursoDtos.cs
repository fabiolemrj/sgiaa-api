using SGIAA.Domain.Ambientes;

namespace SGIAA.Application.Ambientes.Dtos;

public record CriarRecursoRequest(string Nome);

public record AtualizarRecursoRequest(string Nome);

public record RecursoResponse(int Id, string Nome)
{
    public static RecursoResponse De(Recurso recurso) => new(recurso.Id, recurso.Nome);
}

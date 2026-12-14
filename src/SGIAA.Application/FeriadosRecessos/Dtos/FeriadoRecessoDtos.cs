using SGIAA.Domain.Calendario;

namespace SGIAA.Application.FeriadosRecessos.Dtos;

public record CriarFeriadoRecessoRequest(string Nome, DateOnly DataInicio, DateOnly? DataFim = null, string? Descricao = null);

public record AtualizarFeriadoRecessoRequest(string Nome, DateOnly DataInicio, DateOnly? DataFim = null, string? Descricao = null);

public record FeriadoRecessoResponse(int Id, string Nome, DateOnly DataInicio, DateOnly? DataFim, string? Descricao)
{
    public static FeriadoRecessoResponse De(FeriadoRecesso feriado) => new(
        feriado.Id, feriado.Nome, feriado.DataInicio, feriado.DataFim, feriado.Descricao);
}

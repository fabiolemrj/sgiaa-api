using SGIAA.Domain.Enums;
using SGIAA.Domain.Turmas;

namespace SGIAA.Application.PeriodosLetivos.Dtos;

public record CriarPeriodoLetivoRequest(string Nome, DateOnly DataInicial, DateOnly DataFinal);

public record AtualizarPeriodoLetivoRequest(string Nome, DateOnly DataInicial, DateOnly DataFinal);

public record PeriodoLetivoResponse(int Id, string Nome, DateOnly DataInicial, DateOnly DataFinal, StatusAtivo Situacao)
{
    public static PeriodoLetivoResponse De(PeriodoLetivo periodo) => new(
        periodo.Id, periodo.Nome, periodo.DataInicial, periodo.DataFinal, periodo.Situacao);
}

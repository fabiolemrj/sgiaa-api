using SGIAA.Application.Agenda.Dtos;

namespace SGIAA.Application.Agenda;

public interface ICalendarReorganizationService
{
    Task<PreviaReorganizacaoResponse> GerarPreviaAsync(int programacaoId, CancellationToken ct = default);

    Task<ConfirmacaoReorganizacaoResponse> ConfirmarAsync(int programacaoId, CancellationToken ct = default);
}

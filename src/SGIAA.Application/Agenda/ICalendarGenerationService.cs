using SGIAA.Application.Agenda.Dtos;

namespace SGIAA.Application.Agenda;

public interface ICalendarGenerationService
{
    Task<PreviaGeracaoResponse> GerarPreviaAsync(int programacaoId, CancellationToken ct = default);
}

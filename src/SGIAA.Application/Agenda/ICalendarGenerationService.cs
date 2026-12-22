using SGIAA.Application.Agenda.Dtos;

namespace SGIAA.Application.Agenda;

public interface ICalendarGenerationService
{
    Task<PreviaGeracaoResponse> GerarPreviaAsync(int programacaoId, CancellationToken ct = default);

    Task<ConfirmacaoGeracaoResponse> ConfirmarGeracaoAsync(int programacaoId, CancellationToken ct = default);

    Task<PreviaRecalculoResponse> RecalcularPreviaAsync(int programacaoId, CancellationToken ct = default);

    Task<PreviaRecalculoResponse> RecalcularPreviaAsync(int programacaoId, OpcoesRecalculo opcoes, CancellationToken ct = default);
}

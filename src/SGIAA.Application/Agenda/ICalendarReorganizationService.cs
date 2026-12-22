using SGIAA.Application.Agenda.Dtos;

namespace SGIAA.Application.Agenda;

public interface ICalendarReorganizationService
{
    Task<PreviaReorganizacaoResponse> GerarPreviaAsync(int programacaoId, CancellationToken ct = default);

    Task<ConfirmacaoReorganizacaoResponse> ConfirmarAsync(
        int programacaoId,
        string? chaveIdempotencia = null,
        CancellationToken ct = default);

    /// <summary>
    /// Reorganiza a programação informada e todas as disciplinas subsequentes da mesma turma,
    /// na ordem da sequência curricular, dentro de uma única transação.
    /// </summary>
    Task<ResultadoReorganizacaoCadeia> ReorganizarCadeiaAsync(
        int programacaoId,
        bool reporCargaCancelada,
        CancellationToken ct = default);
}

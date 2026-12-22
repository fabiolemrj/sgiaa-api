using SGIAA.Application.Agenda.Dtos;
using SGIAA.Domain.Enums;

namespace SGIAA.Application.Agenda;

public interface IEncontroService
{
    Task<IReadOnlyList<EncontroResponse>> ListarAsync(int? programacaoId = null, CancellationToken ct = default);

    Task<EncontroResponse?> ObterPorIdAsync(int id, CancellationToken ct = default);

    Task<EncontroResponse> CriarAsync(CriarEncontroRequest request, CancellationToken ct = default);

    /// <summary>
    /// Remaneja o encontro. Ao alterar data/horário, o encontro fica fixo e a programação
    /// e as disciplinas subsequentes da turma são reorganizadas na mesma transação.
    /// </summary>
    Task RemanejarAsync(
        int id,
        AtualizarEncontroRequest request,
        string? chaveIdempotencia = null,
        CancellationToken ct = default);

    /// <summary>
    /// Altera a situação do encontro. Cancelar um encontro reorganiza automaticamente a programação
    /// e as disciplinas subsequentes da turma na mesma transação.
    /// </summary>
    Task AlterarSituacaoAsync(
        int id,
        SituacaoEncontro situacao,
        string? chaveIdempotencia = null,
        CancellationToken ct = default);

    Task<IReadOnlyList<EncontroHistoricoResponse>> ObterHistoricoAsync(int id, CancellationToken ct = default);
}

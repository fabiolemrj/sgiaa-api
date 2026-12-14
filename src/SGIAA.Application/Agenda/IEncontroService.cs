using SGIAA.Application.Agenda.Dtos;
using SGIAA.Domain.Enums;

namespace SGIAA.Application.Agenda;

public interface IEncontroService
{
    Task<IReadOnlyList<EncontroResponse>> ListarAsync(int? programacaoId = null, CancellationToken ct = default);

    Task<EncontroResponse?> ObterPorIdAsync(int id, CancellationToken ct = default);

    Task<EncontroResponse> CriarAsync(CriarEncontroRequest request, CancellationToken ct = default);

    Task RemanejarAsync(int id, AtualizarEncontroRequest request, CancellationToken ct = default);

    Task AlterarSituacaoAsync(int id, SituacaoEncontro situacao, CancellationToken ct = default);

    Task<IReadOnlyList<EncontroHistoricoResponse>> ObterHistoricoAsync(int id, CancellationToken ct = default);
}

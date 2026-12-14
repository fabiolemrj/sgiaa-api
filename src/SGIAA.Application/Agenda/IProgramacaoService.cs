using SGIAA.Application.Agenda.Dtos;

namespace SGIAA.Application.Agenda;

public interface IProgramacaoService
{
    Task<IReadOnlyList<ProgramacaoResponse>> ListarAsync(int? turmaId = null, CancellationToken ct = default);

    Task<ProgramacaoResponse?> ObterPorIdAsync(int id, CancellationToken ct = default);

    Task<ProgramacaoResponse> CriarAsync(CriarProgramacaoRequest request, CancellationToken ct = default);

    Task AtualizarAsync(int id, AtualizarProgramacaoRequest request, CancellationToken ct = default);

    Task RemoverAsync(int id, CancellationToken ct = default);
}

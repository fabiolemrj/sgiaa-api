using SGIAA.Domain.Agenda;
using SGIAA.Domain.Comunicacao;

namespace SGIAA.Application.Contracts.Persistence;

public interface IEmailQueryRepository
{
    Task<Programacao?> ObterProgramacaoCompletaAsync(int programacaoId, CancellationToken ct = default);

    Task<IReadOnlyList<EmailEnvio>> ListarEnviosAsync(
        int? instrutorId = null,
        int? programacaoId = null,
        CancellationToken ct = default);
}

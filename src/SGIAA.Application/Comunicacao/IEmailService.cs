using SGIAA.Application.Comunicacao.Dtos;

namespace SGIAA.Application.Comunicacao;

public interface IEmailService
{
    Task<PreviaEmailResponse> GerarPreviaAsync(PreviaEmailRequest request, CancellationToken ct = default);

    Task<EnvioEmailResponse> EnviarAsync(EnviarEmailRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<EmailEnvioResponse>> ListarHistoricoAsync(
        int? instrutorId = null,
        int? programacaoId = null,
        CancellationToken ct = default);
}

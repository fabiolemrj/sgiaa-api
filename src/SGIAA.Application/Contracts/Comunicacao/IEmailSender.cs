namespace SGIAA.Application.Contracts.Comunicacao;

public record EmailSendResult(bool Sucesso, string? DetalheFalha = null);

public interface IEmailSender
{
    Task<EmailSendResult> EnviarAsync(
        string destinatario,
        string assunto,
        string corpo,
        IReadOnlyList<string>? copias = null,
        CancellationToken ct = default);
}

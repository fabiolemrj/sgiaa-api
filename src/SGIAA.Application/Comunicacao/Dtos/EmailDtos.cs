using SGIAA.Domain.Comunicacao;
using SGIAA.Domain.Enums;

namespace SGIAA.Application.Comunicacao.Dtos;

public record PreviaEmailRequest(int InstrutorId, int ProgramacaoId, string? Observacoes = null);

public record PreviaEmailResponse(
    int InstrutorId,
    string InstrutorNome,
    int ProgramacaoId,
    int DisciplinaId,
    string DisciplinaNome,
    string? EmailCorporativo,
    string? EmailPessoal,
    string EnderecoSugerido,
    string Assunto,
    string Corpo,
    string? Observacoes);

public record EnviarEmailRequest(
    int InstrutorId,
    int ProgramacaoId,
    string EnderecoDestino,
    string Assunto,
    string Corpo,
    string? Observacoes = null,
    string? EmailsCopia = null);

public record EnvioEmailResponse(
    int Id,
    bool Enviado,
    ResultadoEnvioEmail Resultado,
    string? DetalheFalha,
    DateTime DataHoraUtc);

public record EmailEnvioResponse(
    int Id,
    int InstrutorId,
    string InstrutorNome,
    int? ProgramacaoId,
    int? DisciplinaId,
    string DisciplinaNome,
    string EnderecoDestino,
    string? EmailsCopia,
    DateTime DataHoraUtc,
    int? UsuarioResponsavelId,
    string? UsuarioResponsavelNome,
    string Assunto,
    string? Observacoes,
    ResultadoEnvioEmail Resultado,
    string? DetalheFalha)
{
    public static EmailEnvioResponse De(EmailEnvio envio) => new(
        envio.Id,
        envio.InstrutorId,
        envio.Instrutor?.NomeCompleto ?? $"#{envio.InstrutorId}",
        envio.ProgramacaoId,
        envio.DisciplinaId,
        envio.DisciplinaNome,
        envio.EnderecoDestino,
        envio.EmailsCopia,
        envio.DataHoraUtc,
        envio.UsuarioResponsavelId,
        envio.UsuarioResponsavel?.Nome,
        envio.Assunto,
        envio.Observacoes,
        envio.Resultado,
        envio.DetalheFalha);
}

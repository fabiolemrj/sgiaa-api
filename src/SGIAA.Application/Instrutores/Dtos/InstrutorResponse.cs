using SGIAA.Domain.Enums;
using SGIAA.Domain.Instrutores;

namespace SGIAA.Application.Instrutores.Dtos;

public record InstrutorResponse(
    int Id,
    string NomeCompleto,
    string? TelefonePessoal,
    string? TelefoneAdicional,
    string? EmailPessoal,
    string? EmailCorporativo,
    string? Escolaridade,
    bool PossuiCertificacoes,
    StatusAtivo Situacao,
    IReadOnlyList<int> DisciplinasAptas)
{
    public static InstrutorResponse De(Instrutor instrutor, IReadOnlyList<int>? disciplinasAptas = null) => new(
        instrutor.Id,
        instrutor.NomeCompleto,
        instrutor.TelefonePessoal,
        instrutor.TelefoneAdicional,
        instrutor.EmailPessoal,
        instrutor.EmailCorporativo,
        instrutor.Escolaridade,
        instrutor.PossuiCertificacoes,
        instrutor.Situacao,
        disciplinasAptas ?? []);
}

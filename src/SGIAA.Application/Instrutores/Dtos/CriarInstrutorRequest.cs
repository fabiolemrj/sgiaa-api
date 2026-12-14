namespace SGIAA.Application.Instrutores.Dtos;

public record CriarInstrutorRequest(
    string NomeCompleto,
    string? TelefonePessoal = null,
    string? TelefoneAdicional = null,
    string? EmailPessoal = null,
    string? EmailCorporativo = null,
    string? Escolaridade = null,
    bool PossuiCertificacoes = false);

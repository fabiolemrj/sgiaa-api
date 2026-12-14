using SGIAA.Domain.Common;
using SGIAA.Domain.Enums;

namespace SGIAA.Domain.Instrutores;

public class Instrutor : BaseEntity
{
    public string NomeCompleto { get; private set; } = string.Empty;
    public string? TelefonePessoal { get; private set; }
    public string? TelefoneAdicional { get; private set; }
    public string? EmailPessoal { get; private set; }
    public string? EmailCorporativo { get; private set; }
    public string? Escolaridade { get; private set; }
    public bool PossuiCertificacoes { get; private set; }
    public StatusAtivo Situacao { get; private set; }

    public ICollection<InstrutorDisponibilidade> Disponibilidades { get; private set; } = new List<InstrutorDisponibilidade>();

    private Instrutor() { }

    public Instrutor(
        string nomeCompleto,
        string? telefonePessoal = null,
        string? telefoneAdicional = null,
        string? emailPessoal = null,
        string? emailCorporativo = null,
        string? escolaridade = null,
        bool possuiCertificacoes = false)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nomeCompleto);

        NomeCompleto = nomeCompleto.Trim();
        TelefonePessoal = telefonePessoal;
        TelefoneAdicional = telefoneAdicional;
        EmailPessoal = emailPessoal;
        EmailCorporativo = emailCorporativo;
        Escolaridade = escolaridade;
        PossuiCertificacoes = possuiCertificacoes;
        Situacao = StatusAtivo.Ativo;
    }

    public void Atualizar(
        string nomeCompleto,
        string? telefonePessoal,
        string? telefoneAdicional,
        string? emailPessoal,
        string? emailCorporativo,
        string? escolaridade,
        bool possuiCertificacoes)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nomeCompleto);

        NomeCompleto = nomeCompleto.Trim();
        TelefonePessoal = telefonePessoal;
        TelefoneAdicional = telefoneAdicional;
        EmailPessoal = emailPessoal;
        EmailCorporativo = emailCorporativo;
        Escolaridade = escolaridade;
        PossuiCertificacoes = possuiCertificacoes;
    }

    public void Ativar() => Situacao = StatusAtivo.Ativo;

    public void Inativar() => Situacao = StatusAtivo.Inativo;
}

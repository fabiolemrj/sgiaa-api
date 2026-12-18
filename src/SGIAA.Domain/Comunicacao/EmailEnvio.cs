using SGIAA.Domain.Academico;
using SGIAA.Domain.Agenda;
using SGIAA.Domain.Common;
using SGIAA.Domain.Enums;
using SGIAA.Domain.Identity;
using SGIAA.Domain.Instrutores;

namespace SGIAA.Domain.Comunicacao;

/// <summary>Registro imutável de uma tentativa de envio manual de e-mail.</summary>
public class EmailEnvio : BaseEntity
{
    public int InstrutorId { get; private set; }
    public int? ProgramacaoId { get; private set; }
    public int? DisciplinaId { get; private set; }
    public string DisciplinaNome { get; private set; } = string.Empty;
    public int? UsuarioResponsavelId { get; private set; }
    public string EnderecoDestino { get; private set; } = string.Empty;
    public string? EmailsCopia { get; private set; }
    public string Assunto { get; private set; } = string.Empty;
    public string Corpo { get; private set; } = string.Empty;
    public string? Observacoes { get; private set; }
    public DateTime DataHoraUtc { get; private set; }
    public ResultadoEnvioEmail Resultado { get; private set; }
    public string? DetalheFalha { get; private set; }

    public Instrutor Instrutor { get; private set; } = null!;
    public Programacao? Programacao { get; private set; }
    public Disciplina? Disciplina { get; private set; }
    public Usuario? UsuarioResponsavel { get; private set; }

    private EmailEnvio() { }

    public EmailEnvio(
        int instrutorId,
        int? programacaoId,
        int? disciplinaId,
        string disciplinaNome,
        int? usuarioResponsavelId,
        string enderecoDestino,
        string assunto,
        string corpo,
        string? observacoes,
        ResultadoEnvioEmail resultado,
        string? detalheFalha = null,
        string? emailsCopia = null)
    {
        if (instrutorId <= 0)
        {
            throw new ArgumentException("O instrutor deve ser válido.", nameof(instrutorId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(disciplinaNome);
        ArgumentException.ThrowIfNullOrWhiteSpace(enderecoDestino);
        ArgumentException.ThrowIfNullOrWhiteSpace(assunto);
        ArgumentException.ThrowIfNullOrWhiteSpace(corpo);

        DataHoraUtc = DateTime.UtcNow;
        InstrutorId = instrutorId;
        ProgramacaoId = programacaoId;
        DisciplinaId = disciplinaId;
        DisciplinaNome = disciplinaNome.Trim();
        UsuarioResponsavelId = usuarioResponsavelId;
        EnderecoDestino = enderecoDestino.Trim();
        EmailsCopia = string.IsNullOrWhiteSpace(emailsCopia) ? null : emailsCopia.Trim();
        Assunto = assunto.Trim();
        Corpo = corpo.Trim();
        Observacoes = string.IsNullOrWhiteSpace(observacoes) ? null : observacoes.Trim();
        Resultado = resultado;
        DetalheFalha = string.IsNullOrWhiteSpace(detalheFalha) ? null : detalheFalha.Trim();
    }
}

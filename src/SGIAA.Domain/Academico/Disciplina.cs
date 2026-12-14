using SGIAA.Domain.Common;
using SGIAA.Domain.Enums;

namespace SGIAA.Domain.Academico;

public class Disciplina : BaseEntity
{
    public int ModuloId { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string? Descricao { get; private set; }

    /// <summary>Carga horária em horas (conforme exemplos da documentação funcional).</summary>
    public int CargaHoraria { get; private set; }

    public StatusAtivo Situacao { get; private set; }

    /// <summary>Duração padrão de encontro, em minutos (permite frações como 1h30 = 90).</summary>
    public int? DuracaoPadraoMinutos { get; private set; }

    /// <summary>Duração específica de encontro, em minutos. Prevalece sobre a padrão.</summary>
    public int? DuracaoEspecificaMinutos { get; private set; }

    public Modulo Modulo { get; private set; } = null!;

    private Disciplina() { }

    public Disciplina(
        int moduloId,
        string nome,
        int cargaHoraria,
        string? descricao = null,
        int? duracaoPadraoMinutos = null,
        int? duracaoEspecificaMinutos = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);

        ModuloId = moduloId;
        Nome = nome.Trim();
        CargaHoraria = cargaHoraria;
        Descricao = descricao;
        DuracaoPadraoMinutos = duracaoPadraoMinutos;
        DuracaoEspecificaMinutos = duracaoEspecificaMinutos;
        Situacao = StatusAtivo.Ativo;
    }

    public void Atualizar(
        string nome,
        string? descricao,
        int cargaHoraria,
        int? duracaoPadraoMinutos,
        int? duracaoEspecificaMinutos)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);
        Nome = nome.Trim();
        Descricao = descricao;
        CargaHoraria = cargaHoraria;
        DuracaoPadraoMinutos = duracaoPadraoMinutos;
        DuracaoEspecificaMinutos = duracaoEspecificaMinutos;
    }

    public void Ativar() => Situacao = StatusAtivo.Ativo;

    public void Inativar() => Situacao = StatusAtivo.Inativo;
}

using SGIAA.Domain.Common;

namespace SGIAA.Domain.Instrutores;

public class InstrutorCertificacao : BaseEntity
{
    public int InstrutorId { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string? Instituicao { get; private set; }
    public int? CargaHoraria { get; private set; }
    public DateOnly? DataConclusao { get; private set; }
    public string? Descricao { get; private set; }

    public Instrutor Instrutor { get; private set; } = null!;

    private InstrutorCertificacao() { }

    public InstrutorCertificacao(
        int instrutorId,
        string nome,
        string? instituicao = null,
        int? cargaHoraria = null,
        DateOnly? dataConclusao = null,
        string? descricao = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);

        InstrutorId = instrutorId;
        Nome = nome.Trim();
        Instituicao = instituicao;
        CargaHoraria = cargaHoraria;
        DataConclusao = dataConclusao;
        Descricao = descricao;
    }

    public void Atualizar(
        string nome,
        string? instituicao,
        int? cargaHoraria,
        DateOnly? dataConclusao,
        string? descricao)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);

        Nome = nome.Trim();
        Instituicao = instituicao;
        CargaHoraria = cargaHoraria;
        DataConclusao = dataConclusao;
        Descricao = descricao;
    }
}

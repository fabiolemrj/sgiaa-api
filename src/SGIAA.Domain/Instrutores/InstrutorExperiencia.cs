using SGIAA.Domain.Common;

namespace SGIAA.Domain.Instrutores;

public class InstrutorExperiencia : BaseEntity
{
    public int InstrutorId { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public string? Instituicao { get; private set; }
    public int? CargaHoraria { get; private set; }
    public DateOnly? DataConclusao { get; private set; }
    public string? Descricao { get; private set; }

    public Instrutor Instrutor { get; private set; } = null!;

    private InstrutorExperiencia() { }

    public InstrutorExperiencia(
        int instrutorId,
        string titulo,
        string? instituicao = null,
        int? cargaHoraria = null,
        DateOnly? dataConclusao = null,
        string? descricao = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(titulo);

        InstrutorId = instrutorId;
        Titulo = titulo.Trim();
        Instituicao = instituicao;
        CargaHoraria = cargaHoraria;
        DataConclusao = dataConclusao;
        Descricao = descricao;
    }

    public void Atualizar(
        string titulo,
        string? instituicao,
        int? cargaHoraria,
        DateOnly? dataConclusao,
        string? descricao)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(titulo);

        Titulo = titulo.Trim();
        Instituicao = instituicao;
        CargaHoraria = cargaHoraria;
        DataConclusao = dataConclusao;
        Descricao = descricao;
    }
}

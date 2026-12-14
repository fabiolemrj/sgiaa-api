using SGIAA.Domain.Common;

namespace SGIAA.Domain.Calendario;

/// <summary>Feriado ou recesso: data única ou intervalo sem aula.</summary>
public class FeriadoRecesso : BaseEntity
{
    public string Nome { get; private set; } = string.Empty;
    public DateOnly DataInicio { get; private set; }
    public DateOnly? DataFim { get; private set; }
    public string? Descricao { get; private set; }

    private FeriadoRecesso() { }

    public FeriadoRecesso(string nome, DateOnly dataInicio, DateOnly? dataFim = null, string? descricao = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);

        Nome = nome.Trim();
        DataInicio = dataInicio;
        DataFim = dataFim;
        Descricao = descricao;
    }

    public void Atualizar(string nome, DateOnly dataInicio, DateOnly? dataFim, string? descricao)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);
        Nome = nome.Trim();
        DataInicio = dataInicio;
        DataFim = dataFim;
        Descricao = descricao;
    }
}

using SGIAA.Domain.Common;
using SGIAA.Domain.Enums;
using SGIAA.Domain.Instrutores;

namespace SGIAA.Domain.Turmas;

public class TurmaOcorrencia : BaseEntity
{
    public const int LimiteDescricao = 2000;
    public const int PontuacaoMinima = 0;
    public const int PontuacaoMaxima = 10;

    public int TurmaId { get; private set; }
    public TipoOcorrenciaTurma Tipo { get; private set; }
    public DateOnly DataOcorrencia { get; private set; }
    public string Descricao { get; private set; } = string.Empty;
    public int? Pontuacao { get; private set; }
    public int? InstrutorId { get; private set; }

    public Turma Turma { get; private set; } = null!;
    public Instrutor? Instrutor { get; private set; }

    private TurmaOcorrencia() { }

    public TurmaOcorrencia(
        int turmaId,
        TipoOcorrenciaTurma tipo,
        DateOnly dataOcorrencia,
        string descricao,
        int? pontuacao = null,
        int? instrutorId = null)
    {
        if (turmaId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(turmaId), "Informe uma turma válida.");
        }

        Validar(tipo, descricao, pontuacao, instrutorId);

        TurmaId = turmaId;
        Tipo = tipo;
        DataOcorrencia = dataOcorrencia;
        Descricao = descricao.Trim();
        Pontuacao = pontuacao;
        InstrutorId = instrutorId;
    }

    public void Atualizar(
        TipoOcorrenciaTurma tipo,
        DateOnly dataOcorrencia,
        string descricao,
        int? pontuacao,
        int? instrutorId)
    {
        Validar(tipo, descricao, pontuacao, instrutorId);

        Tipo = tipo;
        DataOcorrencia = dataOcorrencia;
        Descricao = descricao.Trim();
        Pontuacao = pontuacao;
        InstrutorId = instrutorId;
    }

    private static void Validar(
        TipoOcorrenciaTurma tipo,
        string descricao,
        int? pontuacao,
        int? instrutorId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(descricao);

        if (descricao.Trim().Length > LimiteDescricao)
        {
            throw new ArgumentException($"A descrição deve ter no máximo {LimiteDescricao} caracteres.", nameof(descricao));
        }

        if (!Enum.IsDefined(tipo))
        {
            throw new ArgumentOutOfRangeException(nameof(tipo), "Tipo de ocorrência inválido.");
        }

        if (tipo == TipoOcorrenciaTurma.PontuacaoInstrutor)
        {
            if (pontuacao is null || pontuacao < PontuacaoMinima || pontuacao > PontuacaoMaxima)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(pontuacao),
                    $"Para Pontuação do instrutor, informe uma pontuação entre {PontuacaoMinima} e {PontuacaoMaxima}.");
            }

            if (instrutorId is null or <= 0)
            {
                throw new ArgumentException("Para Pontuação do instrutor, informe o instrutor.", nameof(instrutorId));
            }
        }
        else if (pontuacao is not null)
        {
            throw new ArgumentException("A pontuação só é permitida para ocorrências do tipo Pontuação do instrutor.", nameof(pontuacao));
        }

        if (instrutorId is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(instrutorId), "Instrutor inválido.");
        }
    }
}

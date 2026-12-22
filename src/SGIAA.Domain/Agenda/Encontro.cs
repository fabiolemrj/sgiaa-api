using SGIAA.Domain.Ambientes;
using SGIAA.Domain.Common;
using SGIAA.Domain.Enums;
using SGIAA.Domain.Instrutores;

namespace SGIAA.Domain.Agenda;

/// <summary>Encontro individual de uma programação.</summary>
public class Encontro : BaseEntity
{
    public int ProgramacaoId { get; private set; }
    public DateOnly Data { get; private set; }
    public TimeOnly HoraInicio { get; private set; }
    public TimeOnly HoraFim { get; private set; }
    public int DuracaoMinutos { get; private set; }
    public int? InstrutorId { get; private set; }
    public int? AmbienteId { get; private set; }
    public SituacaoEncontro Situacao { get; private set; }

    /// <summary>Encontro remanejado manualmente: a data fica fixa e não é recalculada pela reorganização.</summary>
    public bool Fixo { get; private set; }

    public Programacao Programacao { get; private set; } = null!;
    public Instrutor? Instrutor { get; private set; }
    public Ambiente? Ambiente { get; private set; }

    public ICollection<EncontroHistorico> Historico { get; private set; } = new List<EncontroHistorico>();

    private Encontro() { }

    public Encontro(
        int programacaoId,
        DateOnly data,
        TimeOnly horaInicio,
        TimeOnly horaFim,
        int duracaoMinutos,
        int? instrutorId = null,
        int? ambienteId = null)
    {
        Validar(data, horaInicio, horaFim, duracaoMinutos);

        ProgramacaoId = programacaoId;
        Data = data;
        HoraInicio = horaInicio;
        HoraFim = horaFim;
        DuracaoMinutos = duracaoMinutos;
        InstrutorId = instrutorId;
        AmbienteId = ambienteId;
        Situacao = SituacaoEncontro.Programada;
    }

    public void Remanejar(DateOnly data, TimeOnly horaInicio, TimeOnly horaFim, int? duracaoMinutos = null)
    {
        var duracao = duracaoMinutos ?? DuracaoMinutos;
        Validar(data, horaInicio, horaFim, duracao);
        Data = data;
        HoraInicio = horaInicio;
        HoraFim = horaFim;
        DuracaoMinutos = duracao;
    }

    public void TrocarInstrutor(int? instrutorId) => InstrutorId = instrutorId;

    public void Fixar() => Fixo = true;

    public void TrocarAmbiente(int? ambienteId) => AmbienteId = ambienteId;

    public void MarcarProgramada() => Situacao = SituacaoEncontro.Programada;

    public void MarcarRealizada() => Situacao = SituacaoEncontro.Realizada;

    public void MarcarCancelada() => Situacao = SituacaoEncontro.Cancelada;

    public void MarcarRemarcada() => Situacao = SituacaoEncontro.Remarcada;

    public void MarcarPendente() => Situacao = SituacaoEncontro.Pendente;

    public void RegistrarHistorico(string descricao, OrigemOperacao origem, int? usuarioId = null)
        => Historico.Add(new EncontroHistorico(Id, descricao, origem, usuarioId));

    private static void Validar(DateOnly data, TimeOnly horaInicio, TimeOnly horaFim, int duracaoMinutos)
    {
        if (horaFim <= horaInicio)
        {
            throw new ArgumentException("A hora final deve ser posterior à hora inicial.");
        }

        if (duracaoMinutos <= 0)
        {
            throw new ArgumentException("A duração deve ser positiva.");
        }
    }
}

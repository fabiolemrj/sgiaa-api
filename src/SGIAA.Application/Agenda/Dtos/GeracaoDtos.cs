namespace SGIAA.Application.Agenda.Dtos;

public record PreviaEncontroItem(
    int DisciplinaId,
    DateOnly Data,
    TimeOnly HoraInicio,
    TimeOnly HoraFim,
    int DuracaoMinutos);

public record PreviaGeracaoResponse(
    bool Completa,
    List<PreviaEncontroItem> Encontros,
    List<string> Avisos,
    List<string> Erros);

public record ConfirmacaoGeracaoResponse(int ProgramacaoId, int EncontrosGerados, List<int> EncontroIds);

/// <summary>Parâmetros do recálculo da agenda (reorganização).</summary>
public record OpcoesRecalculo(
    DateOnly? DataInicioMinima = null,
    IReadOnlyCollection<int>? ProgramacoesIgnoradas = null,
    bool ReporCargaCancelada = false,
    bool PermitirEstenderPeriodo = false);

public record PreviaRecalculoResponse(
    bool Completa,
    List<PreviaEncontroItem> EncontrosFuturos,
    int EncontrosRealizadosPreservados,
    int EncontrosFuturosSubstituidos,
    List<string> Avisos,
    List<string> Erros,
    int EncontrosCanceladosPreservados = 0,
    DateOnly? NovaDataInicial = null,
    DateOnly? NovaDataFinal = null,
    DateOnly? UltimaDataOcupada = null,
    int EncontrosFixadosPreservados = 0);

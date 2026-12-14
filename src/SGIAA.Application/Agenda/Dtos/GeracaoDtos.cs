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

public record PreviaRecalculoResponse(
    bool Completa,
    List<PreviaEncontroItem> EncontrosFuturos,
    int EncontrosRealizadosPreservados,
    int EncontrosFuturosSubstituidos,
    List<string> Avisos,
    List<string> Erros);

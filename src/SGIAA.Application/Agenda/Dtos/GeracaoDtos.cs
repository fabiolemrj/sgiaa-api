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

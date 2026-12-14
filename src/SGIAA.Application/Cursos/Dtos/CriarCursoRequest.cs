namespace SGIAA.Application.Cursos.Dtos;

public record CriarCursoRequest(string Nome, int CargaHorariaTotal, string? Descricao = null);

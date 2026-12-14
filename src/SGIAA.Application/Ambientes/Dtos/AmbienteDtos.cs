using SGIAA.Domain.Ambientes;
using SGIAA.Domain.Enums;

namespace SGIAA.Application.Ambientes.Dtos;

public record CriarAmbienteRequest(string Nome, int CapacidadeMaxima, string? Descricao = null);

public record AtualizarAmbienteRequest(string Nome, int CapacidadeMaxima, string? Descricao = null);

public record AmbienteResponse(int Id, string Nome, string? Descricao, int CapacidadeMaxima, StatusAtivo Situacao)
{
    public static AmbienteResponse De(Ambiente ambiente) => new(
        ambiente.Id, ambiente.Nome, ambiente.Descricao, ambiente.CapacidadeMaxima, ambiente.Situacao);
}

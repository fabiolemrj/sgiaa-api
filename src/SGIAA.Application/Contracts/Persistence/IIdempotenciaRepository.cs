namespace SGIAA.Application.Contracts.Persistence;

/// <summary>Controle de chaves de idempotência para impedir execução duplicada de operações.</summary>
public interface IIdempotenciaRepository
{
    /// <summary>Registra a chave para o endpoint; retorna false quando a chave já foi processada.</summary>
    Task<bool> RegistrarAsync(string chave, string endpoint, CancellationToken ct = default);
}

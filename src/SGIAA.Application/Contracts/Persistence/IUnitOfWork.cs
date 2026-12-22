namespace SGIAA.Application.Contracts.Persistence;

/// <summary>Executa operações dentro de uma transação de banco de dados (tudo ou nada).</summary>
public interface IUnitOfWork
{
    Task<T> ExecutarEmTransacaoAsync<T>(Func<Task<T>> operacao, CancellationToken ct = default);

    Task ExecutarEmTransacaoAsync(Func<Task> operacao, CancellationToken ct = default);
}

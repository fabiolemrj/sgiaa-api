using Microsoft.EntityFrameworkCore;
using SGIAA.Application.Contracts.Persistence;

namespace SGIAA.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly SgiaaDbContext _db;

    public UnitOfWork(SgiaaDbContext db) => _db = db;

    public async Task<T> ExecutarEmTransacaoAsync<T>(Func<Task<T>> operacao, CancellationToken ct = default)
    {
        if (_db.Database.CurrentTransaction is not null)
        {
            return await operacao();
        }

        await using var transacao = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            var resultado = await operacao();
            await transacao.CommitAsync(ct);
            return resultado;
        }
        catch
        {
            await transacao.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public async Task ExecutarEmTransacaoAsync(Func<Task> operacao, CancellationToken ct = default)
        => await ExecutarEmTransacaoAsync(async () =>
        {
            await operacao();
            return true;
        }, ct);
}

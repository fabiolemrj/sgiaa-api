using System.Linq.Expressions;
using SGIAA.Domain.Common;

namespace SGIAA.Application.Contracts.Persistence;

/// <summary>Contrato de persistência genérico para entidades de domínio.</summary>
public interface IRepository<T> where T : BaseEntity
{
    Task<T?> ObterPorIdAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<T>> ListarAsync(CancellationToken ct = default);

    Task<IReadOnlyList<T>> ListarAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);

    Task<T> AdicionarAsync(T entity, CancellationToken ct = default);

    Task AdicionarVariosAsync(IEnumerable<T> entities, CancellationToken ct = default);

    Task RemoverAsync(T entity, CancellationToken ct = default);

    Task SalvarAsync(CancellationToken ct = default);
}

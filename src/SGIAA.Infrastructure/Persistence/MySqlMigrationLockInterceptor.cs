using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace SGIAA.Infrastructure.Persistence;

/// <summary>
/// Corrige o lock de migrations do MySql.EntityFrameworkCore: o provedor trata o
/// retorno NULL (System.DBNull) de RELEASE_LOCK como Int64 e lança InvalidCastException,
/// além de considerar timeout do GET_LOCK como sucesso.
/// </summary>
public sealed class MySqlMigrationLockInterceptor : DbCommandInterceptor
{
    private const string GetLockSql =
        "SELECT IF(GET_LOCK('__EFMigrationsLock', 60) = 1, 9223372036854775807, -1);";

    private const string ReleaseLockSql =
        "SELECT IF(RELEASE_LOCK('__EFMigrationsLock') = 1, 9223372036854775807, 0);";

    public override InterceptionResult<object> ScalarExecuting(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<object> result)
    {
        RewriteLockCommand(command);
        return result;
    }

    public override ValueTask<InterceptionResult<object>> ScalarExecutingAsync(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<object> result,
        CancellationToken cancellationToken = default)
    {
        RewriteLockCommand(command);
        return new ValueTask<InterceptionResult<object>>(result);
    }

    private static void RewriteLockCommand(DbCommand command)
    {
        var sql = command.CommandText;

        if (sql.Contains("GET_LOCK('__EFMigrationsLock'", StringComparison.OrdinalIgnoreCase))
        {
            command.CommandText = GetLockSql;
        }
        else if (sql.Contains("RELEASE_LOCK('__EFMigrationsLock'", StringComparison.OrdinalIgnoreCase))
        {
            command.CommandText = ReleaseLockSql;
        }
    }
}

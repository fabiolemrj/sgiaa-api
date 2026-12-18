using System.Data.Common;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace SGIAA.Infrastructure.Persistence;

/// <summary>
/// Corrige particularidades do MySql.EntityFrameworkCore/MySql.Data nas migrations:
/// 1) GET_LOCK/RELEASE_LOCK retornam Int32/NULL no MySql.Data 26, mas o provedor faz cast para long;
/// 2) GET_LOCK com timeout negativo falha em MariaDB;
/// 3) CREATE INDEX exige privilégio INDEX, enquanto ALTER TABLE ADD INDEX usa ALTER.
/// </summary>
public sealed class MySqlMigrationInterceptor : DbCommandInterceptor
{
    private const string GetLockSql =
        "SELECT IF(GET_LOCK('__EFMigrationsLock', 60) = 1, 9223372036854775807, -1);";

    private const string ReleaseLockSql =
        "SELECT IF(RELEASE_LOCK('__EFMigrationsLock') = 1, 9223372036854775807, 0);";

    private static readonly Regex CreateIndexPattern = new(
        @"^\s*CREATE\s+(?<unique>UNIQUE\s+)?INDEX\s+(?<name>[^\s;]+)\s+ON\s+(?<table>[^\s;]+)\s*\((?<cols>[^;]+)\)\s*;?\s*$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Singleline);

    private static readonly Regex DropIndexPattern = new(
        @"^\s*DROP\s+INDEX\s+(?<name>[^\s;]+)\s+ON\s+(?<table>[^\s;]+)\s*;?\s*$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Singleline);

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

    public override InterceptionResult<int> NonQueryExecuting(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<int> result)
    {
        RewriteIndexCommand(command);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        RewriteIndexCommand(command);
        return new ValueTask<InterceptionResult<int>>(result);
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

    private static void RewriteIndexCommand(DbCommand command)
    {
        var sql = command.CommandText;
        var match = CreateIndexPattern.Match(sql);

        if (match.Success)
        {
            var unique = match.Groups["unique"].Success ? "UNIQUE " : "";
            command.CommandText =
                $"ALTER TABLE {match.Groups["table"].Value} ADD {unique}INDEX {match.Groups["name"].Value} ({match.Groups["cols"].Value});";
            return;
        }

        match = DropIndexPattern.Match(sql);
        if (match.Success)
        {
            command.CommandText =
                $"ALTER TABLE {match.Groups["table"].Value} DROP INDEX {match.Groups["name"].Value};";
        }
    }
}
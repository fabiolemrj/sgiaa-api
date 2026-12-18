using MySql.Data.MySqlClient;
using SGIAA.Infrastructure.Persistence;

namespace SGIAA.Infrastructure.Tests;

public class MySqlMigrationLockInterceptorTests
{
    private readonly MySqlMigrationLockInterceptor _interceptor = new();

    [Fact]
    public void ScalarExecuting_ReleaseLock_DeveUsarIfnull()
    {
        using var command = new MySqlCommand("SELECT RELEASE_LOCK('__EFMigrationsLock');");

        _interceptor.ScalarExecuting(command, null!, default);

        Assert.Contains("RELEASE_LOCK('__EFMigrationsLock') = 1", command.CommandText);
        Assert.Contains("9223372036854775807, 0)", command.CommandText);
    }

    [Fact]
    public async Task ScalarExecutingAsync_GetLock_DeveUsarTimeoutPositivoEFalharComMenosUm()
    {
        using var command = new MySqlCommand("SELECT GET_LOCK('__EFMigrationsLock',-1);");

        await _interceptor.ScalarExecutingAsync(command, null!, default);

        Assert.Contains("GET_LOCK('__EFMigrationsLock', 60) = 1", command.CommandText);
        Assert.Contains("9223372036854775807, -1)", command.CommandText);
    }

    [Fact]
    public void ScalarExecuting_OutroComando_NaoDeveAlterarTexto()
    {
        using var command = new MySqlCommand("SELECT 1;");

        _interceptor.ScalarExecuting(command, null!, default);

        Assert.Equal("SELECT 1;", command.CommandText);
    }
}

using MySql.Data.MySqlClient;
using SGIAA.Infrastructure.Persistence;

namespace SGIAA.Infrastructure.Tests;

public class MySqlMigrationInterceptorTests
{
    private readonly MySqlMigrationInterceptor _interceptor = new();

    [Fact]
    public void ScalarExecuting_ReleaseLock_DeveRetornarBigIntSemNulo()
    {
        using var command = new MySqlCommand("SELECT RELEASE_LOCK('__EFMigrationsLock');");

        _interceptor.ScalarExecuting(command, null!, default);

        Assert.Equal(
            "SELECT IF(RELEASE_LOCK('__EFMigrationsLock') = 1, 9223372036854775807, 0);",
            command.CommandText);
    }

    [Fact]
    public async Task ScalarExecutingAsync_GetLock_DeveUsarTimeoutPositivoEBigInt()
    {
        using var command = new MySqlCommand("SELECT GET_LOCK('__EFMigrationsLock',-1);");

        await _interceptor.ScalarExecutingAsync(command, null!, default);

        Assert.Equal(
            "SELECT IF(GET_LOCK('__EFMigrationsLock', 60) = 1, 9223372036854775807, -1);",
            command.CommandText);
    }

    [Fact]
    public void NonQueryExecuting_CreateIndex_DeveVirarAlterTableAddIndex()
    {
        using var command = new MySqlCommand(
            "CREATE INDEX `ix_auditoria_evento_modulo_data_hora_utc` ON `auditoria_evento` (`modulo`, `data_hora_utc`);");

        _interceptor.NonQueryExecuting(command, null!, default);

        Assert.Equal(
            "ALTER TABLE `auditoria_evento` ADD INDEX `ix_auditoria_evento_modulo_data_hora_utc` (`modulo`, `data_hora_utc`);",
            command.CommandText);
    }

    [Fact]
    public async Task NonQueryExecutingAsync_CreateUniqueIndex_DevePreservarUnicidade()
    {
        using var command = new MySqlCommand("CREATE UNIQUE INDEX `ix_usuario_email` ON `usuario` (`email`);");

        await _interceptor.NonQueryExecutingAsync(command, null!, default);

        Assert.Equal(
            "ALTER TABLE `usuario` ADD UNIQUE INDEX `ix_usuario_email` (`email`);",
            command.CommandText);
    }

    [Fact]
    public void NonQueryExecuting_DropIndex_DeveVirarAlterTableDropIndex()
    {
        using var command = new MySqlCommand("DROP INDEX `ix_usuario_email` ON `usuario`;");

        _interceptor.NonQueryExecuting(command, null!, default);

        Assert.Equal("ALTER TABLE `usuario` DROP INDEX `ix_usuario_email`;", command.CommandText);
    }

    [Fact]
    public void NonQueryExecuting_OutroComando_NaoDeveAlterarTexto()
    {
        using var command = new MySqlCommand("CREATE TABLE `x` (`id` int);");

        _interceptor.NonQueryExecuting(command, null!, default);

        Assert.Equal("CREATE TABLE `x` (`id` int);", command.CommandText);
    }
}
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGIAA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RegistrosGerenciarPermissao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "INSERT IGNORE INTO permissao (nome, descricao) " +
                "VALUES ('REGISTROS_GERENCIAR', 'Gerenciar registros do sistema (adicionar, editar e remover).');");

            migrationBuilder.Sql(
                "INSERT IGNORE INTO perfil_permissao (perfil_id, permissao_id) " +
                "SELECT p.id, pm.id " +
                "FROM perfil p " +
                "INNER JOIN permissao pm ON pm.nome = 'REGISTROS_GERENCIAR' " +
                "WHERE p.nome IN ('Administrador', 'Coordenação');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "DELETE pp FROM perfil_permissao pp " +
                "INNER JOIN permissao pm ON pm.id = pp.permissao_id " +
                "WHERE pm.nome = 'REGISTROS_GERENCIAR';");

            migrationBuilder.Sql(
                "DELETE FROM permissao WHERE nome = 'REGISTROS_GERENCIAR';");
        }
    }
}

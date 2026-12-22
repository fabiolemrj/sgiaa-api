using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace SGIAA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fase10ReorganizacaoCadeia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "versao",
                table: "programacao",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "idempotencia_requisicao",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    chave = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    endpoint = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    criado_em_utc = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_idempotencia_requisicao", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_idempotencia_requisicao_endpoint_chave",
                table: "idempotencia_requisicao",
                columns: new[] { "endpoint", "chave" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "idempotencia_requisicao");

            migrationBuilder.DropColumn(
                name: "versao",
                table: "programacao");
        }
    }
}

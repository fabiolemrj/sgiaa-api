using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace SGIAA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fase7Email : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "email_envio",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    instrutor_id = table.Column<int>(type: "int", nullable: false),
                    programacao_id = table.Column<int>(type: "int", nullable: true),
                    disciplina_id = table.Column<int>(type: "int", nullable: true),
                    disciplina_nome = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    usuario_responsavel_id = table.Column<int>(type: "int", nullable: true),
                    endereco_destino = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false),
                    assunto = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: false),
                    corpo = table.Column<string>(type: "longtext", nullable: false),
                    observacoes = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true),
                    data_hora_utc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    resultado = table.Column<int>(type: "int", nullable: false),
                    detalhe_falha = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_email_envio", x => x.id);
                    table.ForeignKey(
                        name: "fk_email_envio_disciplina_disciplina_id",
                        column: x => x.disciplina_id,
                        principalTable: "disciplina",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_email_envio_instrutor_instrutor_id",
                        column: x => x.instrutor_id,
                        principalTable: "instrutor",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_email_envio_programacao_programacao_id",
                        column: x => x.programacao_id,
                        principalTable: "programacao",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_email_envio_usuario_usuario_responsavel_id",
                        column: x => x.usuario_responsavel_id,
                        principalTable: "usuario",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_email_envio_disciplina_id",
                table: "email_envio",
                column: "disciplina_id");

            migrationBuilder.CreateIndex(
                name: "ix_email_envio_instrutor_id_data_hora_utc",
                table: "email_envio",
                columns: new[] { "instrutor_id", "data_hora_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_email_envio_programacao_id",
                table: "email_envio",
                column: "programacao_id");

            migrationBuilder.CreateIndex(
                name: "ix_email_envio_usuario_responsavel_id",
                table: "email_envio",
                column: "usuario_responsavel_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "email_envio");
        }
    }
}

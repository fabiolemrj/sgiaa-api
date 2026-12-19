using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace SGIAA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fase9TurmaOcorrencias : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "turma_ocorrencia",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    turma_id = table.Column<int>(type: "int", nullable: false),
                    tipo = table.Column<int>(type: "int", nullable: false),
                    data_ocorrencia = table.Column<DateTime>(type: "date", nullable: false),
                    descricao = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: false),
                    pontuacao = table.Column<int>(type: "int", nullable: true),
                    instrutor_id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_turma_ocorrencia", x => x.id);
                    table.ForeignKey(
                        name: "fk_turma_ocorrencia_instrutor_instrutor_id",
                        column: x => x.instrutor_id,
                        principalTable: "instrutor",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_turma_ocorrencia_turma_turma_id",
                        column: x => x.turma_id,
                        principalTable: "turma",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_turma_ocorrencia_instrutor_id",
                table: "turma_ocorrencia",
                column: "instrutor_id");

            migrationBuilder.CreateIndex(
                name: "ix_turma_ocorrencia_turma_id_data_ocorrencia_id",
                table: "turma_ocorrencia",
                columns: new[] { "turma_id", "data_ocorrencia", "id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "turma_ocorrencia");
        }
    }
}

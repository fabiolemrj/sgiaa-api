using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace SGIAA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CorrecaoAgendaDateOnly : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "programacao",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    curso_id = table.Column<int>(type: "int", nullable: false),
                    modulo_id = table.Column<int>(type: "int", nullable: false),
                    disciplina_id = table.Column<int>(type: "int", nullable: false),
                    turma_id = table.Column<int>(type: "int", nullable: false),
                    instrutor_id = table.Column<int>(type: "int", nullable: true),
                    ambiente_id = table.Column<int>(type: "int", nullable: true),
                    data_inicial = table.Column<DateTime>(type: "date", nullable: false),
                    data_final = table.Column<DateTime>(type: "date", nullable: false),
                    dias_semana = table.Column<string>(type: "longtext", nullable: false),
                    hora_inicio = table.Column<TimeOnly>(type: "time", nullable: false),
                    hora_fim = table.Column<TimeOnly>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_programacao", x => x.id);
                    table.ForeignKey(
                        name: "fk_programacao_ambiente_ambiente_id",
                        column: x => x.ambiente_id,
                        principalTable: "ambiente",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_programacao_curso_curso_id",
                        column: x => x.curso_id,
                        principalTable: "curso",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_programacao_disciplina_disciplina_id",
                        column: x => x.disciplina_id,
                        principalTable: "disciplina",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_programacao_instrutor_instrutor_id",
                        column: x => x.instrutor_id,
                        principalTable: "instrutor",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_programacao_turma_turma_id",
                        column: x => x.turma_id,
                        principalTable: "turma",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "encontro",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    programacao_id = table.Column<int>(type: "int", nullable: false),
                    data = table.Column<DateTime>(type: "date", nullable: false),
                    hora_inicio = table.Column<TimeOnly>(type: "time", nullable: false),
                    hora_fim = table.Column<TimeOnly>(type: "time", nullable: false),
                    duracao_minutos = table.Column<int>(type: "int", nullable: false),
                    instrutor_id = table.Column<int>(type: "int", nullable: true),
                    ambiente_id = table.Column<int>(type: "int", nullable: true),
                    situacao = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_encontro", x => x.id);
                    table.ForeignKey(
                        name: "fk_encontro_ambiente_ambiente_id",
                        column: x => x.ambiente_id,
                        principalTable: "ambiente",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_encontro_instrutor_instrutor_id",
                        column: x => x.instrutor_id,
                        principalTable: "instrutor",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_encontro_programacao_programacao_id",
                        column: x => x.programacao_id,
                        principalTable: "programacao",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "encontro_historico",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    encontro_id = table.Column<int>(type: "int", nullable: false),
                    data_hora_utc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    descricao = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: false),
                    origem = table.Column<int>(type: "int", nullable: false),
                    usuario_id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_encontro_historico", x => x.id);
                    table.ForeignKey(
                        name: "fk_encontro_historico_encontro_encontro_id",
                        column: x => x.encontro_id,
                        principalTable: "encontro",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_encontro_ambiente_id",
                table: "encontro",
                column: "ambiente_id");

            migrationBuilder.CreateIndex(
                name: "ix_encontro_data",
                table: "encontro",
                column: "data");

            migrationBuilder.CreateIndex(
                name: "ix_encontro_data_instrutor_id",
                table: "encontro",
                columns: new[] { "data", "instrutor_id" });

            migrationBuilder.CreateIndex(
                name: "ix_encontro_instrutor_id",
                table: "encontro",
                column: "instrutor_id");

            migrationBuilder.CreateIndex(
                name: "ix_encontro_programacao_id",
                table: "encontro",
                column: "programacao_id");

            migrationBuilder.CreateIndex(
                name: "ix_encontro_historico_encontro_id",
                table: "encontro_historico",
                column: "encontro_id");

            migrationBuilder.CreateIndex(
                name: "ix_programacao_ambiente_id",
                table: "programacao",
                column: "ambiente_id");

            migrationBuilder.CreateIndex(
                name: "ix_programacao_curso_id",
                table: "programacao",
                column: "curso_id");

            migrationBuilder.CreateIndex(
                name: "ix_programacao_disciplina_id",
                table: "programacao",
                column: "disciplina_id");

            migrationBuilder.CreateIndex(
                name: "ix_programacao_instrutor_id",
                table: "programacao",
                column: "instrutor_id");

            migrationBuilder.CreateIndex(
                name: "ix_programacao_turma_id_data_inicial_data_final",
                table: "programacao",
                columns: new[] { "turma_id", "data_inicial", "data_final" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "encontro_historico");

            migrationBuilder.DropTable(
                name: "encontro");

            migrationBuilder.DropTable(
                name: "programacao");
        }
    }
}

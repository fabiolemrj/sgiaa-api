using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace SGIAA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fase2CadastrosBase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ambiente",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    nome = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    descricao = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true),
                    capacidade_maxima = table.Column<int>(type: "int", nullable: false),
                    situacao = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ambiente", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "curso",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    nome = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    descricao = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true),
                    carga_horaria_total = table.Column<int>(type: "int", nullable: false),
                    situacao = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_curso", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "feriado_recesso",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    nome = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    data_inicio = table.Column<DateOnly>(type: "date", nullable: false),
                    data_fim = table.Column<DateOnly>(type: "date", nullable: true),
                    descricao = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_feriado_recesso", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "instrutor",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    nome_completo = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    telefone_pessoal = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true),
                    telefone_adicional = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true),
                    email_pessoal = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true),
                    email_corporativo = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true),
                    escolaridade = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    possui_certificacoes = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    situacao = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_instrutor", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "periodo_letivo",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    nome = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    data_inicial = table.Column<DateOnly>(type: "date", nullable: false),
                    data_final = table.Column<DateOnly>(type: "date", nullable: false),
                    situacao = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_periodo_letivo", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "recurso",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    nome = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_recurso", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "modulo",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    curso_id = table.Column<int>(type: "int", nullable: false),
                    nome = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    descricao = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true),
                    ordem = table.Column<int>(type: "int", nullable: false),
                    situacao = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_modulo", x => x.id);
                    table.ForeignKey(
                        name: "fk_modulo_curso_curso_id",
                        column: x => x.curso_id,
                        principalTable: "curso",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "instrutor_certificacao",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    instrutor_id = table.Column<int>(type: "int", nullable: false),
                    nome = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    instituicao = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true),
                    carga_horaria = table.Column<int>(type: "int", nullable: true),
                    data_conclusao = table.Column<DateOnly>(type: "date", nullable: true),
                    descricao = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_instrutor_certificacao", x => x.id);
                    table.ForeignKey(
                        name: "fk_instrutor_certificacao_instrutor_instrutor_id",
                        column: x => x.instrutor_id,
                        principalTable: "instrutor",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "instrutor_curso",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    instrutor_id = table.Column<int>(type: "int", nullable: false),
                    nome = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    instituicao = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true),
                    carga_horaria = table.Column<int>(type: "int", nullable: true),
                    data_conclusao = table.Column<DateOnly>(type: "date", nullable: true),
                    descricao = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_instrutor_curso", x => x.id);
                    table.ForeignKey(
                        name: "fk_instrutor_curso_instrutor_instrutor_id",
                        column: x => x.instrutor_id,
                        principalTable: "instrutor",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "instrutor_disponibilidade",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    instrutor_id = table.Column<int>(type: "int", nullable: false),
                    dia_semana = table.Column<int>(type: "int", nullable: false),
                    periodo_dia = table.Column<int>(type: "int", nullable: false),
                    hora_inicio = table.Column<TimeOnly>(type: "time", nullable: false),
                    hora_fim = table.Column<TimeOnly>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_instrutor_disponibilidade", x => x.id);
                    table.ForeignKey(
                        name: "fk_instrutor_disponibilidade_instrutor_instrutor_id",
                        column: x => x.instrutor_id,
                        principalTable: "instrutor",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "instrutor_experiencia",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    instrutor_id = table.Column<int>(type: "int", nullable: false),
                    titulo = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    instituicao = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true),
                    carga_horaria = table.Column<int>(type: "int", nullable: true),
                    data_conclusao = table.Column<DateOnly>(type: "date", nullable: true),
                    descricao = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_instrutor_experiencia", x => x.id);
                    table.ForeignKey(
                        name: "fk_instrutor_experiencia_instrutor_instrutor_id",
                        column: x => x.instrutor_id,
                        principalTable: "instrutor",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "instrutor_formacao",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    instrutor_id = table.Column<int>(type: "int", nullable: false),
                    titulo = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    instituicao = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true),
                    carga_horaria = table.Column<int>(type: "int", nullable: true),
                    data_conclusao = table.Column<DateOnly>(type: "date", nullable: true),
                    descricao = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_instrutor_formacao", x => x.id);
                    table.ForeignKey(
                        name: "fk_instrutor_formacao_instrutor_instrutor_id",
                        column: x => x.instrutor_id,
                        principalTable: "instrutor",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "instrutor_qualificacao",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    instrutor_id = table.Column<int>(type: "int", nullable: false),
                    nome = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    instituicao = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true),
                    carga_horaria = table.Column<int>(type: "int", nullable: true),
                    data_conclusao = table.Column<DateOnly>(type: "date", nullable: true),
                    descricao = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_instrutor_qualificacao", x => x.id);
                    table.ForeignKey(
                        name: "fk_instrutor_qualificacao_instrutor_instrutor_id",
                        column: x => x.instrutor_id,
                        principalTable: "instrutor",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "turma",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    codigo = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    curso_id = table.Column<int>(type: "int", nullable: false),
                    periodo_letivo_id = table.Column<int>(type: "int", nullable: true),
                    data_inicio = table.Column<DateOnly>(type: "date", nullable: false),
                    data_fim = table.Column<DateOnly>(type: "date", nullable: false),
                    quantidade_alunos = table.Column<int>(type: "int", nullable: false),
                    situacao = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_turma", x => x.id);
                    table.ForeignKey(
                        name: "fk_turma_curso_curso_id",
                        column: x => x.curso_id,
                        principalTable: "curso",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_turma_periodo_letivo_periodo_letivo_id",
                        column: x => x.periodo_letivo_id,
                        principalTable: "periodo_letivo",
                        principalColumn: "id");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ambiente_recurso",
                columns: table => new
                {
                    ambiente_id = table.Column<int>(type: "int", nullable: false),
                    recurso_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ambiente_recurso", x => new { x.ambiente_id, x.recurso_id });
                    table.ForeignKey(
                        name: "fk_ambiente_recurso_ambiente_ambiente_id",
                        column: x => x.ambiente_id,
                        principalTable: "ambiente",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_ambiente_recurso_recurso_recurso_id",
                        column: x => x.recurso_id,
                        principalTable: "recurso",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "disciplina",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    modulo_id = table.Column<int>(type: "int", nullable: false),
                    nome = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    descricao = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true),
                    carga_horaria = table.Column<int>(type: "int", nullable: false),
                    situacao = table.Column<int>(type: "int", nullable: false),
                    duracao_padrao_minutos = table.Column<int>(type: "int", nullable: true),
                    duracao_especifica_minutos = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_disciplina", x => x.id);
                    table.ForeignKey(
                        name: "fk_disciplina_modulo_modulo_id",
                        column: x => x.modulo_id,
                        principalTable: "modulo",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "disciplina_sequencia",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    curso_id = table.Column<int>(type: "int", nullable: false),
                    disciplina_id = table.Column<int>(type: "int", nullable: false),
                    ordem = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_disciplina_sequencia", x => x.id);
                    table.ForeignKey(
                        name: "fk_disciplina_sequencia_curso_curso_id",
                        column: x => x.curso_id,
                        principalTable: "curso",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_disciplina_sequencia_disciplina_disciplina_id",
                        column: x => x.disciplina_id,
                        principalTable: "disciplina",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "instrutor_disciplina_aptidao",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    instrutor_id = table.Column<int>(type: "int", nullable: false),
                    disciplina_id = table.Column<int>(type: "int", nullable: false),
                    status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_instrutor_disciplina_aptidao", x => x.id);
                    table.ForeignKey(
                        name: "fk_instrutor_disciplina_aptidao_disciplina_disciplina_id",
                        column: x => x.disciplina_id,
                        principalTable: "disciplina",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_instrutor_disciplina_aptidao_instrutor_instrutor_id",
                        column: x => x.instrutor_id,
                        principalTable: "instrutor",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_ambiente_recurso_recurso_id",
                table: "ambiente_recurso",
                column: "recurso_id");

            migrationBuilder.CreateIndex(
                name: "ix_disciplina_modulo_id",
                table: "disciplina",
                column: "modulo_id");

            migrationBuilder.CreateIndex(
                name: "ix_disciplina_sequencia_curso_id_disciplina_id",
                table: "disciplina_sequencia",
                columns: new[] { "curso_id", "disciplina_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_disciplina_sequencia_disciplina_id",
                table: "disciplina_sequencia",
                column: "disciplina_id");

            migrationBuilder.CreateIndex(
                name: "ix_feriado_recesso_data_inicio",
                table: "feriado_recesso",
                column: "data_inicio");

            migrationBuilder.CreateIndex(
                name: "ix_instrutor_certificacao_instrutor_id",
                table: "instrutor_certificacao",
                column: "instrutor_id");

            migrationBuilder.CreateIndex(
                name: "ix_instrutor_curso_instrutor_id",
                table: "instrutor_curso",
                column: "instrutor_id");

            migrationBuilder.CreateIndex(
                name: "ix_instrutor_disciplina_aptidao_disciplina_id",
                table: "instrutor_disciplina_aptidao",
                column: "disciplina_id");

            migrationBuilder.CreateIndex(
                name: "ix_instrutor_disciplina_aptidao_instrutor_id_disciplina_id",
                table: "instrutor_disciplina_aptidao",
                columns: new[] { "instrutor_id", "disciplina_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_instrutor_disponibilidade_instrutor_id",
                table: "instrutor_disponibilidade",
                column: "instrutor_id");

            migrationBuilder.CreateIndex(
                name: "ix_instrutor_experiencia_instrutor_id",
                table: "instrutor_experiencia",
                column: "instrutor_id");

            migrationBuilder.CreateIndex(
                name: "ix_instrutor_formacao_instrutor_id",
                table: "instrutor_formacao",
                column: "instrutor_id");

            migrationBuilder.CreateIndex(
                name: "ix_instrutor_qualificacao_instrutor_id",
                table: "instrutor_qualificacao",
                column: "instrutor_id");

            migrationBuilder.CreateIndex(
                name: "ix_modulo_curso_id",
                table: "modulo",
                column: "curso_id");

            migrationBuilder.CreateIndex(
                name: "ix_recurso_nome",
                table: "recurso",
                column: "nome",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_turma_codigo",
                table: "turma",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_turma_curso_id",
                table: "turma",
                column: "curso_id");

            migrationBuilder.CreateIndex(
                name: "ix_turma_periodo_letivo_id",
                table: "turma",
                column: "periodo_letivo_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ambiente_recurso");

            migrationBuilder.DropTable(
                name: "disciplina_sequencia");

            migrationBuilder.DropTable(
                name: "feriado_recesso");

            migrationBuilder.DropTable(
                name: "instrutor_certificacao");

            migrationBuilder.DropTable(
                name: "instrutor_curso");

            migrationBuilder.DropTable(
                name: "instrutor_disciplina_aptidao");

            migrationBuilder.DropTable(
                name: "instrutor_disponibilidade");

            migrationBuilder.DropTable(
                name: "instrutor_experiencia");

            migrationBuilder.DropTable(
                name: "instrutor_formacao");

            migrationBuilder.DropTable(
                name: "instrutor_qualificacao");

            migrationBuilder.DropTable(
                name: "turma");

            migrationBuilder.DropTable(
                name: "ambiente");

            migrationBuilder.DropTable(
                name: "recurso");

            migrationBuilder.DropTable(
                name: "disciplina");

            migrationBuilder.DropTable(
                name: "instrutor");

            migrationBuilder.DropTable(
                name: "periodo_letivo");

            migrationBuilder.DropTable(
                name: "modulo");

            migrationBuilder.DropTable(
                name: "curso");
        }
    }
}

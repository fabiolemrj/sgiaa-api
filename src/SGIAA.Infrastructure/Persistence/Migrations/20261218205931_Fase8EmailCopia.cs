using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGIAA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fase8EmailCopia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "emails_copia",
                table: "email_envio",
                type: "varchar(1000)",
                maxLength: 1000,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "emails_copia",
                table: "email_envio");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api.Migrations
{
    /// <inheritdoc />
    public partial class AdicionaAtivaEmSerieTreino : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SeriesTreino_TreinoId_Ordem",
                table: "SeriesTreino");

            migrationBuilder.AddColumn<bool>(
                name: "Ativa",
                table: "SeriesTreino",
                type: "INTEGER",
                nullable: false,
                defaultValue: true);

            migrationBuilder.CreateIndex(
                name: "IX_SeriesTreino_TreinoId_Ordem",
                table: "SeriesTreino",
                columns: new[] { "TreinoId", "Ordem" },
                unique: true,
                filter: "\"Ativa\" = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SeriesTreino_TreinoId_Ordem",
                table: "SeriesTreino");

            migrationBuilder.DropColumn(
                name: "Ativa",
                table: "SeriesTreino");

            migrationBuilder.CreateIndex(
                name: "IX_SeriesTreino_TreinoId_Ordem",
                table: "SeriesTreino",
                columns: new[] { "TreinoId", "Ordem" },
                unique: true);
        }
    }
}

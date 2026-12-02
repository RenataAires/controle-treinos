using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Usuarias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    SenhaHash = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Exercicios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UsuariaId = table.Column<int>(type: "INTEGER", nullable: false),
                    Nome = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    GrupoMuscular = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Exercicios", x => x.Id);
                    table.CheckConstraint("CK_Exercicio_Nome_Minimo", "length(Nome) >= 2 AND length(Nome) <= 60");
                    table.ForeignKey(
                        name: "FK_Exercicios_Usuarias_UsuariaId",
                        column: x => x.UsuariaId,
                        principalTable: "Usuarias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Treinos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UsuariaId = table.Column<int>(type: "INTEGER", nullable: false),
                    Nome = table.Column<string>(type: "TEXT", nullable: false),
                    Observacoes = table.Column<string>(type: "TEXT", nullable: true),
                    Ativo = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Treinos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Treinos_Usuarias_UsuariaId",
                        column: x => x.UsuariaId,
                        principalTable: "Usuarias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SeriesTreino",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TreinoId = table.Column<int>(type: "INTEGER", nullable: false),
                    ExercicioId = table.Column<int>(type: "INTEGER", nullable: false),
                    Ordem = table.Column<int>(type: "INTEGER", nullable: false),
                    RepeticoesAlvo = table.Column<int>(type: "INTEGER", nullable: false),
                    CargaSugerida = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeriesTreino", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SeriesTreino_Exercicios_ExercicioId",
                        column: x => x.ExercicioId,
                        principalTable: "Exercicios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SeriesTreino_Treinos_TreinoId",
                        column: x => x.TreinoId,
                        principalTable: "Treinos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Sessoes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TreinoId = table.Column<int>(type: "INTEGER", nullable: false),
                    DataRealizacao = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sessoes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sessoes_Treinos_TreinoId",
                        column: x => x.TreinoId,
                        principalTable: "Treinos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RegistrosSerie",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SessaoId = table.Column<int>(type: "INTEGER", nullable: false),
                    SerieTreinoId = table.Column<int>(type: "INTEGER", nullable: false),
                    CargaReal = table.Column<decimal>(type: "TEXT", nullable: true),
                    RepeticoesReal = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrosSerie", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegistrosSerie_SeriesTreino_SerieTreinoId",
                        column: x => x.SerieTreinoId,
                        principalTable: "SeriesTreino",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrosSerie_Sessoes_SessaoId",
                        column: x => x.SessaoId,
                        principalTable: "Sessoes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Exercicios_UsuariaId",
                table: "Exercicios",
                column: "UsuariaId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrosSerie_SerieTreinoId",
                table: "RegistrosSerie",
                column: "SerieTreinoId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrosSerie_SessaoId",
                table: "RegistrosSerie",
                column: "SessaoId");

            migrationBuilder.CreateIndex(
                name: "IX_SeriesTreino_ExercicioId",
                table: "SeriesTreino",
                column: "ExercicioId");

            migrationBuilder.CreateIndex(
                name: "IX_SeriesTreino_TreinoId_Ordem",
                table: "SeriesTreino",
                columns: new[] { "TreinoId", "Ordem" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sessoes_TreinoId",
                table: "Sessoes",
                column: "TreinoId");

            migrationBuilder.CreateIndex(
                name: "IX_Treinos_UsuariaId",
                table: "Treinos",
                column: "UsuariaId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarias_Email",
                table: "Usuarias",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RegistrosSerie");

            migrationBuilder.DropTable(
                name: "SeriesTreino");

            migrationBuilder.DropTable(
                name: "Sessoes");

            migrationBuilder.DropTable(
                name: "Exercicios");

            migrationBuilder.DropTable(
                name: "Treinos");

            migrationBuilder.DropTable(
                name: "Usuarias");
        }
    }
}

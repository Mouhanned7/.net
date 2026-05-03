using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuestLog.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Badges",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ConditionDeclencheur = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Icone = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Badges", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Joueurs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Pseudo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Classe = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Niveau = table.Column<int>(type: "int", nullable: false),
                    XPTotal = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Joueurs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Quetes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Difficulty = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    EstMathematique = table.Column<bool>(type: "bit", nullable: false),
                    Nombres = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Operateurs = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResultatCible = table.Column<int>(type: "int", nullable: true),
                    SolutionAttendue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quetes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Recompenses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Valeur = table.Column<int>(type: "int", nullable: false),
                    Icone = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recompenses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "JoueurBadges",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateObtention = table.Column<DateTime>(type: "datetime2", nullable: false),
                    JoueurId = table.Column<int>(type: "int", nullable: false),
                    BadgeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JoueurBadges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JoueurBadges_Badges_BadgeId",
                        column: x => x.BadgeId,
                        principalTable: "Badges",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JoueurBadges_Joueurs_JoueurId",
                        column: x => x.JoueurId,
                        principalTable: "Joueurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Accomplissements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateAccomplissement = table.Column<DateTime>(type: "datetime2", nullable: false),
                    XPGagne = table.Column<int>(type: "int", nullable: false),
                    JoueurId = table.Column<int>(type: "int", nullable: false),
                    QueteId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Accomplissements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Accomplissements_Joueurs_JoueurId",
                        column: x => x.JoueurId,
                        principalTable: "Joueurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Accomplissements_Quetes_QueteId",
                        column: x => x.QueteId,
                        principalTable: "Quetes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LigneRecompenses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Quantite = table.Column<int>(type: "int", nullable: false),
                    QueteId = table.Column<int>(type: "int", nullable: false),
                    RecompenseId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LigneRecompenses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LigneRecompenses_Quetes_QueteId",
                        column: x => x.QueteId,
                        principalTable: "Quetes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LigneRecompenses_Recompenses_RecompenseId",
                        column: x => x.RecompenseId,
                        principalTable: "Recompenses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Accomplissements_JoueurId",
                table: "Accomplissements",
                column: "JoueurId");

            migrationBuilder.CreateIndex(
                name: "IX_Accomplissements_QueteId",
                table: "Accomplissements",
                column: "QueteId");

            migrationBuilder.CreateIndex(
                name: "IX_JoueurBadges_BadgeId",
                table: "JoueurBadges",
                column: "BadgeId");

            migrationBuilder.CreateIndex(
                name: "IX_JoueurBadges_JoueurId",
                table: "JoueurBadges",
                column: "JoueurId");

            migrationBuilder.CreateIndex(
                name: "IX_LigneRecompenses_QueteId",
                table: "LigneRecompenses",
                column: "QueteId");

            migrationBuilder.CreateIndex(
                name: "IX_LigneRecompenses_RecompenseId",
                table: "LigneRecompenses",
                column: "RecompenseId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Accomplissements");

            migrationBuilder.DropTable(
                name: "JoueurBadges");

            migrationBuilder.DropTable(
                name: "LigneRecompenses");

            migrationBuilder.DropTable(
                name: "Badges");

            migrationBuilder.DropTable(
                name: "Joueurs");

            migrationBuilder.DropTable(
                name: "Quetes");

            migrationBuilder.DropTable(
                name: "Recompenses");
        }
    }
}

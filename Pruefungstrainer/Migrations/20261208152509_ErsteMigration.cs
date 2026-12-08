using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pruefungstrainer.Migrations
{
    /// <inheritdoc />
    public partial class ErsteMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Themen",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Themen", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Fragen",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Titel = table.Column<string>(type: "TEXT", nullable: false),
                    Text = table.Column<string>(type: "TEXT", nullable: false),
                    Loesung = table.Column<string>(type: "TEXT", nullable: false),
                    MaxPunkte = table.Column<int>(type: "INTEGER", nullable: false),
                    ThemaId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fragen", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Fragen_Themen_ThemaId",
                        column: x => x.ThemaId,
                        principalTable: "Themen",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Antwortversuche",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FrageId = table.Column<int>(type: "INTEGER", nullable: false),
                    ErreichtePunkte = table.Column<int>(type: "INTEGER", nullable: false),
                    Zeitpunkt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Antwortversuche", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Antwortversuche_Fragen_FrageId",
                        column: x => x.FrageId,
                        principalTable: "Fragen",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Antwortversuche_FrageId",
                table: "Antwortversuche",
                column: "FrageId");

            migrationBuilder.CreateIndex(
                name: "IX_Fragen_ThemaId",
                table: "Fragen",
                column: "ThemaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Antwortversuche");

            migrationBuilder.DropTable(
                name: "Fragen");

            migrationBuilder.DropTable(
                name: "Themen");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace dawalens.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CachedDrugLabels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    GenericName = table.Column<string>(type: "TEXT", nullable: false),
                    Manufacturer = table.Column<string>(type: "TEXT", nullable: false),
                    Purpose = table.Column<string>(type: "TEXT", nullable: false),
                    ActiveIngredient = table.Column<string>(type: "TEXT", nullable: false),
                    IndicationsAndUsage = table.Column<string>(type: "TEXT", nullable: false),
                    DosageAndAdministration = table.Column<string>(type: "TEXT", nullable: false),
                    StorageAndHandling = table.Column<string>(type: "TEXT", nullable: false),
                    WhenUsing = table.Column<string>(type: "TEXT", nullable: false),
                    AskDoctor = table.Column<string>(type: "TEXT", nullable: false),
                    Warnings = table.Column<string>(type: "TEXT", nullable: false),
                    PregnancyOrBreastFeeding = table.Column<string>(type: "TEXT", nullable: false),
                    DoNotUse = table.Column<string>(type: "TEXT", nullable: false),
                    StopUse = table.Column<string>(type: "TEXT", nullable: false),
                    CachedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CachedDrugLabels", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CachedDrugLabels_GenericName",
                table: "CachedDrugLabels",
                column: "GenericName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CachedDrugLabels");
        }
    }
}

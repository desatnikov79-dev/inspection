using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InspectionApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialClean : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Inspections",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DateValue = table.Column<DateTime>(type: "TEXT", nullable: true),
                    FIO = table.Column<string>(type: "TEXT", nullable: false),
                    CheckType = table.Column<string>(type: "TEXT", nullable: true),
                    Gorod = table.Column<string>(type: "TEXT", nullable: true),
                    StreetType = table.Column<string>(type: "TEXT", nullable: true),
                    Ulica = table.Column<string>(type: "TEXT", nullable: true),
                    Dom = table.Column<string>(type: "TEXT", nullable: true),
                    Etaj = table.Column<string>(type: "TEXT", nullable: true),
                    Zdanie = table.Column<string>(type: "TEXT", nullable: true),
                    Kotel = table.Column<string>(type: "TEXT", nullable: true),
                    Plita = table.Column<string>(type: "TEXT", nullable: true),
                    Kanal = table.Column<string>(type: "TEXT", nullable: true),
                    pomeshchenie = table.Column<string>(type: "TEXT", nullable: true),
                    AreaVent = table.Column<double>(type: "REAL", nullable: true),
                    Volume = table.Column<double>(type: "REAL", nullable: true),
                    Temperature = table.Column<double>(type: "REAL", nullable: true),
                    Pressure = table.Column<double>(type: "REAL", nullable: true),
                    WindDirection = table.Column<string>(type: "TEXT", nullable: false),
                    Visota = table.Column<double>(type: "REAL", nullable: true),
                    channel_type = table.Column<string>(type: "TEXT", nullable: true),
                    MatKanala1 = table.Column<string>(type: "TEXT", nullable: true),
                    SechenKanala1 = table.Column<string>(type: "TEXT", nullable: true),
                    speed = table.Column<double>(type: "REAL", nullable: true),
                    pa = table.Column<double>(type: "REAL", nullable: true),
                    ChannelType2 = table.Column<string>(type: "TEXT", nullable: true),
                    MatKanala2 = table.Column<string>(type: "TEXT", nullable: true),
                    SechenKanala2 = table.Column<string>(type: "TEXT", nullable: true),
                    speed2 = table.Column<double>(type: "REAL", nullable: true),
                    pa2 = table.Column<double>(type: "REAL", nullable: true),
                    ChannelType3 = table.Column<string>(type: "TEXT", nullable: true),
                    MatKanala3 = table.Column<string>(type: "TEXT", nullable: true),
                    SechenKanala3 = table.Column<string>(type: "TEXT", nullable: true),
                    speed3 = table.Column<double>(type: "REAL", nullable: true),
                    pa3 = table.Column<double>(type: "REAL", nullable: true),
                    Pribor = table.Column<string>(type: "TEXT", nullable: true),
                    Nomer = table.Column<string>(type: "TEXT", nullable: true),
                    DataPoverki = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inspections", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Inspections");
        }
    }
}

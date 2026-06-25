using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VehicleService.Migrations
{
    /// <inheritdoc />
    public partial class first : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Vehicles",
                columns: table => new
                {
                    RegId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    VType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Make = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Model = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ManufactureYear = table.Column<int>(type: "int", nullable: false),
                    ChasisNumber = table.Column<string>(type: "nvarchar(17)", maxLength: 17, nullable: false),
                    Kilo = table.Column<int>(type: "int", nullable: false),
                    PermitEndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PollutionCheckDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InsuranceEndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FCRenewal = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastServiceDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ScheduledDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehicles", x => x.RegId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Vehicles");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestProjectWareHouse.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ReseptionAndBalanceAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Balances",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Amount = table.Column<long>(type: "bigint", nullable: false),
                    ResusrId = table.Column<long>(type: "bigint", nullable: false),
                    MeasurementId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Balances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Balances_Measurements_MeasurementId",
                        column: x => x.MeasurementId,
                        principalTable: "Measurements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Balances_Resurses_ResusrId",
                        column: x => x.ResusrId,
                        principalTable: "Resurses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReceptionResources",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Amount = table.Column<long>(type: "bigint", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ResursId = table.Column<long>(type: "bigint", nullable: false),
                    MeasurementId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReceptionResources", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReceptionResources_Measurements_MeasurementId",
                        column: x => x.MeasurementId,
                        principalTable: "Measurements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReceptionResources_Resurses_ResursId",
                        column: x => x.ResursId,
                        principalTable: "Resurses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Balances_MeasurementId",
                table: "Balances",
                column: "MeasurementId");

            migrationBuilder.CreateIndex(
                name: "IX_Balances_ResusrId",
                table: "Balances",
                column: "ResusrId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceptionResources_Date",
                table: "ReceptionResources",
                column: "Date");

            migrationBuilder.CreateIndex(
                name: "IX_ReceptionResources_MeasurementId",
                table: "ReceptionResources",
                column: "MeasurementId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceptionResources_ResursId",
                table: "ReceptionResources",
                column: "ResursId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Balances");

            migrationBuilder.DropTable(
                name: "ReceptionResources");
        }
    }
}

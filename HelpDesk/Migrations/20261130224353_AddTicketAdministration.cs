using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HelpDesk.Migrations
{
    /// <inheritdoc />
    public partial class AddTicketAdministration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AdministradorAsignadoId",
                table: "Tickets",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaLimite",
                table: "Tickets",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Prioridad",
                table: "Tickets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_AdministradorAsignadoId",
                table: "Tickets",
                column: "AdministradorAsignadoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_AspNetUsers_AdministradorAsignadoId",
                table: "Tickets",
                column: "AdministradorAsignadoId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_AspNetUsers_AdministradorAsignadoId",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_Tickets_AdministradorAsignadoId",
                table: "Tickets");

            migrationBuilder.DropColumn(
                name: "AdministradorAsignadoId",
                table: "Tickets");

            migrationBuilder.DropColumn(
                name: "FechaLimite",
                table: "Tickets");

            migrationBuilder.DropColumn(
                name: "Prioridad",
                table: "Tickets");
        }
    }
}

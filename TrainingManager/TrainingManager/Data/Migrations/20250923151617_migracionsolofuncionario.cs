using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrainingManager.Data.Migrations
{
    /// <inheritdoc />
    public partial class migracionsolofuncionario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // SAIL
            migrationBuilder.AddColumn<DateOnly>(
                name: "FechaCapacitacionSAIL",
                table: "Funcionarios",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EstadoCapacitacionSAIL",
                table: "Funcionarios",
                type: "text",
                nullable: false,
                defaultValue: "Pendiente");

            migrationBuilder.AddColumn<bool>(
                name: "EstaCapacitadoSAIL",
                table: "Funcionarios",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            // I2
            migrationBuilder.AddColumn<DateOnly>(
                name: "FechaCapacitacionI2",
                table: "Funcionarios",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EstadoCapacitacionI2",
                table: "Funcionarios",
                type: "text",
                nullable: false,
                defaultValue: "Pendiente");

            migrationBuilder.AddColumn<bool>(
                name: "EstaCapacitadoI2",
                table: "Funcionarios",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            // Guardian
            migrationBuilder.AddColumn<DateOnly>(
                name: "FechaCapacitacionGuardian",
                table: "Funcionarios",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EstadoCapacitacionGuardian",
                table: "Funcionarios",
                type: "text",
                nullable: false,
                defaultValue: "Pendiente");

            migrationBuilder.AddColumn<bool>(
                name: "EstaCapacitadoGuardian",
                table: "Funcionarios",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FechaCapacitacionSAIL",
                table: "Funcionarios");

            migrationBuilder.DropColumn(
                name: "EstadoCapacitacionSAIL",
                table: "Funcionarios");

            migrationBuilder.DropColumn(
                name: "EstaCapacitadoSAIL",
                table: "Funcionarios");

            migrationBuilder.DropColumn(
                name: "FechaCapacitacionI2",
                table: "Funcionarios");

            migrationBuilder.DropColumn(
                name: "EstadoCapacitacionI2",
                table: "Funcionarios");

            migrationBuilder.DropColumn(
                name: "EstaCapacitadoI2",
                table: "Funcionarios");

            migrationBuilder.DropColumn(
                name: "FechaCapacitacionGuardian",
                table: "Funcionarios");

            migrationBuilder.DropColumn(
                name: "EstadoCapacitacionGuardian",
                table: "Funcionarios");

            migrationBuilder.DropColumn(
                name: "EstaCapacitadoGuardian",
                table: "Funcionarios");
        }
    }
}

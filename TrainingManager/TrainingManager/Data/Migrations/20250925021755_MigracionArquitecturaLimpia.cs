using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrainingManager.Data.Migrations
{
    /// <inheritdoc />
    /// <summary>
    /// Migración correspondiente a la implementación de Arquitectura Limpia (Clean Architecture)
    /// - Se refactorizaron las entidades de Models a Domain.Entities
    /// - Se implementó el patrón Repository con interfaces en Domain.Interfaces
    /// - Se agregó la capa Application con servicios e interfaces
    /// - Se creó la capa Infrastructure con implementaciones de repositorios
    /// - Se actualizó la inyección de dependencias en Program.cs
    /// - Todas las vistas fueron actualizadas para usar los nuevos namespaces
    /// 
    /// Esta migración también corrige el tipo de timestamp para FechaIngreso
    /// para mantener consistencia con PostgreSQL.
    /// </summary>
    public partial class MigracionArquitecturaLimpia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Corrección del tipo de timestamp para compatibilidad con PostgreSQL
            // Cambio de timestamp with time zone a timestamp without time zone
            migrationBuilder.AlterColumn<DateTime>(
                name: "FechaIngreso",
                table: "Funcionarios",
                type: "timestamp without time zone",
                nullable: true,
                comment: "Fecha de ingreso del funcionario - Actualizado durante migración a Clean Architecture",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Revertir el cambio de timestamp
            migrationBuilder.AlterColumn<DateTime>(
                name: "FechaIngreso",
                table: "Funcionarios",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldNullable: true);
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Proyecto_dsw1.Migrations
{
    /// <inheritdoc />
    public partial class ActualizarSeguridadUsuarios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Usuarios_Rol_RolId1",
                table: "Usuarios");

            migrationBuilder.DropIndex(
                name: "IX_Usuarios_RolId1",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "RolId1",
                table: "Usuarios");

            migrationBuilder.AlterColumn<string>(
                name: "documentoIdentidad",
                table: "Usuarios",
                type: "nvarchar(8)",
                maxLength: 8,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(15)",
                oldMaxLength: 15);

            migrationBuilder.AlterColumn<string>(
                name: "correo",
                table: "Usuarios",
                type: "nvarchar(254)",
                maxLength: 254,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<bool>(
                name: "activo",
                table: "Usuarios",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "apellidos",
                table: "Usuarios",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "celular",
                table: "Usuarios",
                type: "nvarchar(9)",
                maxLength: 9,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "correoVerificado",
                table: "Usuarios",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ultimoAcceso",
                table: "Usuarios",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_correo",
                table: "Usuarios",
                column: "correo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_documentoIdentidad",
                table: "Usuarios",
                column: "documentoIdentidad",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Usuarios_correo",
                table: "Usuarios");

            migrationBuilder.DropIndex(
                name: "IX_Usuarios_documentoIdentidad",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "activo",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "apellidos",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "celular",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "correoVerificado",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "ultimoAcceso",
                table: "Usuarios");

            migrationBuilder.AlterColumn<string>(
                name: "documentoIdentidad",
                table: "Usuarios",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(8)",
                oldMaxLength: 8);

            migrationBuilder.AlterColumn<string>(
                name: "correo",
                table: "Usuarios",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(254)",
                oldMaxLength: 254);

            migrationBuilder.AddColumn<int>(
                name: "RolId1",
                table: "Usuarios",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_RolId1",
                table: "Usuarios",
                column: "RolId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Usuarios_Rol_RolId1",
                table: "Usuarios",
                column: "RolId1",
                principalTable: "Rol",
                principalColumn: "Id");
        }
    }
}

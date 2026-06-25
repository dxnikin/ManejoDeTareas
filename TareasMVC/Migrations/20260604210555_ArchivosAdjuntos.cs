using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TareasMVC.Migrations
{
    /// <inheritdoc />
    public partial class ArchivosAdjuntos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ArchivoAdjuntoId",
                table: "Pasos",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ArchivosAdjuntos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titulo = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Orden = table.Column<int>(type: "int", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ArchivoAdjuntoId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArchivosAdjuntos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArchivosAdjuntos_ArchivosAdjuntos_ArchivoAdjuntoId",
                        column: x => x.ArchivoAdjuntoId,
                        principalTable: "ArchivosAdjuntos",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Pasos_ArchivoAdjuntoId",
                table: "Pasos",
                column: "ArchivoAdjuntoId");

            migrationBuilder.CreateIndex(
                name: "IX_ArchivosAdjuntos_ArchivoAdjuntoId",
                table: "ArchivosAdjuntos",
                column: "ArchivoAdjuntoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pasos_ArchivosAdjuntos_ArchivoAdjuntoId",
                table: "Pasos",
                column: "ArchivoAdjuntoId",
                principalTable: "ArchivosAdjuntos",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pasos_ArchivosAdjuntos_ArchivoAdjuntoId",
                table: "Pasos");

            migrationBuilder.DropTable(
                name: "ArchivosAdjuntos");

            migrationBuilder.DropIndex(
                name: "IX_Pasos_ArchivoAdjuntoId",
                table: "Pasos");

            migrationBuilder.DropColumn(
                name: "ArchivoAdjuntoId",
                table: "Pasos");
        }
    }
}

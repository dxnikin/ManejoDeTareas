using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TareasMVC.Migrations
{
    /// <inheritdoc />
    public partial class TareasUsuarios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UsuarioCreacionId",
                table: "Tareas",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TareaId",
                table: "ArchivosAdjuntos",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tareas_UsuarioCreacionId",
                table: "Tareas",
                column: "UsuarioCreacionId");

            migrationBuilder.CreateIndex(
                name: "IX_ArchivosAdjuntos_TareaId",
                table: "ArchivosAdjuntos",
                column: "TareaId");

            migrationBuilder.AddForeignKey(
                name: "FK_ArchivosAdjuntos_Tareas_TareaId",
                table: "ArchivosAdjuntos",
                column: "TareaId",
                principalTable: "Tareas",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Tareas_AspNetUsers_UsuarioCreacionId",
                table: "Tareas",
                column: "UsuarioCreacionId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ArchivosAdjuntos_Tareas_TareaId",
                table: "ArchivosAdjuntos");

            migrationBuilder.DropForeignKey(
                name: "FK_Tareas_AspNetUsers_UsuarioCreacionId",
                table: "Tareas");

            migrationBuilder.DropIndex(
                name: "IX_Tareas_UsuarioCreacionId",
                table: "Tareas");

            migrationBuilder.DropIndex(
                name: "IX_ArchivosAdjuntos_TareaId",
                table: "ArchivosAdjuntos");

            migrationBuilder.DropColumn(
                name: "UsuarioCreacionId",
                table: "Tareas");

            migrationBuilder.DropColumn(
                name: "TareaId",
                table: "ArchivosAdjuntos");
        }
    }
}

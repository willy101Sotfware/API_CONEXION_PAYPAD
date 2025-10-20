using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API_CONEXION_PAYPAD.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePAYPADStructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Grupos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NombreGrupo = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "TEXT", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    FechaActualizacion = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Grupos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Conexiones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    GrupoId = table.Column<int>(type: "INTEGER", nullable: false),
                    NombreMaquina = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    TeamViewerId = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    TeamViewerPassword = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    AnyDeskId = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    AnyDeskPassword = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    RustDeskId = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    RustDeskPassword = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    IP = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    ClaveEscritorioRemoto = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "TEXT", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    FechaActualizacion = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conexiones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Conexiones_Grupos_GrupoId",
                        column: x => x.GrupoId,
                        principalTable: "Grupos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Conexiones_GrupoId",
                table: "Conexiones",
                column: "GrupoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Conexiones");

            migrationBuilder.DropTable(
                name: "Grupos");
        }
    }
}

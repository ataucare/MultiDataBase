using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Alvaro.MultiDatabase.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class AddEntityConfigurations_SqlServer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Organizacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Organizacion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Rol",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    OrganizacionId = table.Column<int>(type: "int", nullable: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rol", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rol_Organizacion_OrganizacionId",
                        column: x => x.OrganizacionId,
                        principalTable: "Organizacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Usuario",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Apellido = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    RolId = table.Column<int>(type: "int", nullable: true),
                    OrganizacionId = table.Column<int>(type: "int", nullable: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuario", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Usuario_Organizacion_OrganizacionId",
                        column: x => x.OrganizacionId,
                        principalTable: "Organizacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Usuario_Rol_RolId",
                        column: x => x.RolId,
                        principalTable: "Rol",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.InsertData(
                table: "Organizacion",
                columns: new[] { "Id", "CreatedDate", "Deleted", "Nombre" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 10, 8, 21, 28, 7, 309, DateTimeKind.Local).AddTicks(5961), false, "Subsecretaría del delito" },
                    { 2, new DateTime(2025, 10, 8, 21, 28, 7, 309, DateTimeKind.Local).AddTicks(5965), false, "Municipalidad de Coyahique" },
                    { 3, new DateTime(2025, 10, 8, 21, 28, 7, 309, DateTimeKind.Local).AddTicks(5968), false, "Organización 3" },
                    { 4, new DateTime(2025, 10, 8, 21, 28, 7, 309, DateTimeKind.Local).AddTicks(5971), false, "Organización 4" }
                });

            migrationBuilder.InsertData(
                table: "Rol",
                columns: new[] { "Id", "CreatedDate", "Deleted", "Nombre", "OrganizacionId" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 10, 8, 21, 28, 7, 309, DateTimeKind.Local).AddTicks(7090), false, "Administrador", 1 },
                    { 2, new DateTime(2025, 10, 8, 21, 28, 7, 309, DateTimeKind.Local).AddTicks(7094), false, "Jefatura", 1 },
                    { 3, new DateTime(2025, 10, 8, 21, 28, 7, 309, DateTimeKind.Local).AddTicks(7097), false, "Asistente Social", 1 },
                    { 4, new DateTime(2025, 10, 8, 21, 28, 7, 309, DateTimeKind.Local).AddTicks(7100), false, "Contador", 1 },
                    { 5, new DateTime(2025, 10, 8, 21, 28, 7, 309, DateTimeKind.Local).AddTicks(7103), false, "Administrativo", 1 },
                    { 6, new DateTime(2025, 10, 8, 21, 28, 7, 309, DateTimeKind.Local).AddTicks(7105), false, "Afiliado", 1 }
                });

            migrationBuilder.InsertData(
                table: "Usuario",
                columns: new[] { "Id", "Apellido", "CreatedDate", "Deleted", "Email", "Nombre", "OrganizacionId", "RolId" },
                values: new object[] { 1, "Taucare", new DateTime(2025, 10, 8, 21, 28, 7, 309, DateTimeKind.Local).AddTicks(8336), false, "ataucare@gmail.com", "Alvaro", 1, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_Rol_OrganizacionId",
                table: "Rol",
                column: "OrganizacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_OrganizacionId",
                table: "Usuario",
                column: "OrganizacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_RolId",
                table: "Usuario",
                column: "RolId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Usuario");

            migrationBuilder.DropTable(
                name: "Rol");

            migrationBuilder.DropTable(
                name: "Organizacion");
        }
    }
}

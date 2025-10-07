using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Alvaro.MultiDatabase.Model.Migrations.MySQL
{
    /// <inheritdoc />
    public partial class InitialCreate_MySQL_Clean : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Organizacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Deleted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Organizacion", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Rol",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    OrganizacionId = table.Column<int>(type: "int", nullable: true),
                    Deleted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rol", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rol_Organizacion_OrganizacionId",
                        column: x => x.OrganizacionId,
                        principalTable: "Organizacion",
                        principalColumn: "Id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Usuario",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Apellido = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RolId = table.Column<int>(type: "int", nullable: true),
                    OrganizacionId = table.Column<int>(type: "int", nullable: true),
                    Deleted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuario", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Usuario_Organizacion_OrganizacionId",
                        column: x => x.OrganizacionId,
                        principalTable: "Organizacion",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Usuario_Rol_RolId",
                        column: x => x.RolId,
                        principalTable: "Rol",
                        principalColumn: "Id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Organizacion",
                columns: new[] { "Id", "CreatedDate", "Deleted", "Nombre" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 10, 7, 1, 9, 29, 350, DateTimeKind.Local).AddTicks(2216), false, "Subsecretaría del delito" },
                    { 2, new DateTime(2025, 10, 7, 1, 9, 29, 350, DateTimeKind.Local).AddTicks(2286), false, "Municipalidad de Coyahique" },
                    { 3, new DateTime(2025, 10, 7, 1, 9, 29, 350, DateTimeKind.Local).AddTicks(2290), false, "Organizacion 3" },
                    { 4, new DateTime(2025, 10, 7, 1, 9, 29, 350, DateTimeKind.Local).AddTicks(2293), false, "Organizacion 4" }
                });

            migrationBuilder.InsertData(
                table: "Rol",
                columns: new[] { "Id", "CreatedDate", "Deleted", "Nombre", "OrganizacionId" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 10, 7, 1, 9, 29, 350, DateTimeKind.Local).AddTicks(3160), false, "Administrador", 1 },
                    { 2, new DateTime(2025, 10, 7, 1, 9, 29, 350, DateTimeKind.Local).AddTicks(3167), false, "Jefatura", 1 },
                    { 3, new DateTime(2025, 10, 7, 1, 9, 29, 350, DateTimeKind.Local).AddTicks(3169), false, "Asistente Social", 1 },
                    { 4, new DateTime(2025, 10, 7, 1, 9, 29, 350, DateTimeKind.Local).AddTicks(3171), false, "Contador", 1 },
                    { 5, new DateTime(2025, 10, 7, 1, 9, 29, 350, DateTimeKind.Local).AddTicks(3173), false, "Administrativo", 1 },
                    { 6, new DateTime(2025, 10, 7, 1, 9, 29, 350, DateTimeKind.Local).AddTicks(3174), false, "Afiliado", 1 }
                });

            migrationBuilder.InsertData(
                table: "Usuario",
                columns: new[] { "Id", "Apellido", "CreatedDate", "Deleted", "Email", "Nombre", "OrganizacionId", "RolId" },
                values: new object[] { 1, "Taucare", new DateTime(2025, 10, 7, 1, 9, 29, 350, DateTimeKind.Local).AddTicks(3896), false, "ataucare@gmail.com", "Alvaro", 1, 1 });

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

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Alvaro.MultiDatabase.Model.Migrations.SqlServer
{
    /// <inheritdoc />
    public partial class InitialCreate_SqlServer_Clean : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Usuario",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Usuario",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext");

            migrationBuilder.AlterColumn<bool>(
                name: "Deleted",
                table: "Usuario",
                type: "bit",
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint(1)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "Usuario",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)");

            migrationBuilder.AlterColumn<string>(
                name: "Apellido",
                table: "Usuario",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Usuario",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Rol",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext");

            migrationBuilder.AlterColumn<bool>(
                name: "Deleted",
                table: "Rol",
                type: "bit",
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint(1)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "Rol",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Rol",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Organizacion",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext");

            migrationBuilder.AlterColumn<bool>(
                name: "Deleted",
                table: "Organizacion",
                type: "bit",
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint(1)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "Organizacion",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Organizacion",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.UpdateData(
                table: "Organizacion",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "Deleted" },
                values: new object[] { new DateTime(2025, 10, 7, 1, 13, 22, 350, DateTimeKind.Local).AddTicks(731), false });

            migrationBuilder.UpdateData(
                table: "Organizacion",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedDate", "Deleted" },
                values: new object[] { new DateTime(2025, 10, 7, 1, 13, 22, 350, DateTimeKind.Local).AddTicks(821), false });

            migrationBuilder.UpdateData(
                table: "Organizacion",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "Deleted" },
                values: new object[] { new DateTime(2025, 10, 7, 1, 13, 22, 350, DateTimeKind.Local).AddTicks(883), false });

            migrationBuilder.UpdateData(
                table: "Organizacion",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedDate", "Deleted" },
                values: new object[] { new DateTime(2025, 10, 7, 1, 13, 22, 350, DateTimeKind.Local).AddTicks(886), false });

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "Deleted" },
                values: new object[] { new DateTime(2025, 10, 7, 1, 13, 22, 350, DateTimeKind.Local).AddTicks(1803), false });

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedDate", "Deleted" },
                values: new object[] { new DateTime(2025, 10, 7, 1, 13, 22, 350, DateTimeKind.Local).AddTicks(1811), false });

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "Deleted" },
                values: new object[] { new DateTime(2025, 10, 7, 1, 13, 22, 350, DateTimeKind.Local).AddTicks(1813), false });

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedDate", "Deleted" },
                values: new object[] { new DateTime(2025, 10, 7, 1, 13, 22, 350, DateTimeKind.Local).AddTicks(1814), false });

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedDate", "Deleted" },
                values: new object[] { new DateTime(2025, 10, 7, 1, 13, 22, 350, DateTimeKind.Local).AddTicks(1816), false });

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedDate", "Deleted" },
                values: new object[] { new DateTime(2025, 10, 7, 1, 13, 22, 350, DateTimeKind.Local).AddTicks(1818), false });

            migrationBuilder.UpdateData(
                table: "Usuario",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "Deleted" },
                values: new object[] { new DateTime(2025, 10, 7, 1, 13, 22, 350, DateTimeKind.Local).AddTicks(2422), false });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Usuario",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Usuario",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<byte>(
                name: "Deleted",
                table: "Usuario",
                type: "tinyint(1)",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "Usuario",
                type: "datetime(6)",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "Apellido",
                table: "Usuario",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Usuario",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Rol",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<byte>(
                name: "Deleted",
                table: "Rol",
                type: "tinyint(1)",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "Rol",
                type: "datetime(6)",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Rol",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Organizacion",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<byte>(
                name: "Deleted",
                table: "Organizacion",
                type: "tinyint(1)",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "Organizacion",
                type: "datetime(6)",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Organizacion",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.UpdateData(
                table: "Organizacion",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "Deleted" },
                values: new object[] { new DateTime(2025, 10, 7, 1, 9, 29, 350, DateTimeKind.Local).AddTicks(2216), (byte)0 });

            migrationBuilder.UpdateData(
                table: "Organizacion",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedDate", "Deleted" },
                values: new object[] { new DateTime(2025, 10, 7, 1, 9, 29, 350, DateTimeKind.Local).AddTicks(2286), (byte)0 });

            migrationBuilder.UpdateData(
                table: "Organizacion",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "Deleted" },
                values: new object[] { new DateTime(2025, 10, 7, 1, 9, 29, 350, DateTimeKind.Local).AddTicks(2290), (byte)0 });

            migrationBuilder.UpdateData(
                table: "Organizacion",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedDate", "Deleted" },
                values: new object[] { new DateTime(2025, 10, 7, 1, 9, 29, 350, DateTimeKind.Local).AddTicks(2293), (byte)0 });

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "Deleted" },
                values: new object[] { new DateTime(2025, 10, 7, 1, 9, 29, 350, DateTimeKind.Local).AddTicks(3160), (byte)0 });

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedDate", "Deleted" },
                values: new object[] { new DateTime(2025, 10, 7, 1, 9, 29, 350, DateTimeKind.Local).AddTicks(3167), (byte)0 });

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "Deleted" },
                values: new object[] { new DateTime(2025, 10, 7, 1, 9, 29, 350, DateTimeKind.Local).AddTicks(3169), (byte)0 });

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedDate", "Deleted" },
                values: new object[] { new DateTime(2025, 10, 7, 1, 9, 29, 350, DateTimeKind.Local).AddTicks(3171), (byte)0 });

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedDate", "Deleted" },
                values: new object[] { new DateTime(2025, 10, 7, 1, 9, 29, 350, DateTimeKind.Local).AddTicks(3173), (byte)0 });

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedDate", "Deleted" },
                values: new object[] { new DateTime(2025, 10, 7, 1, 9, 29, 350, DateTimeKind.Local).AddTicks(3174), (byte)0 });

            migrationBuilder.UpdateData(
                table: "Usuario",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "Deleted" },
                values: new object[] { new DateTime(2025, 10, 7, 1, 9, 29, 350, DateTimeKind.Local).AddTicks(3896), (byte)0 });
        }
    }
}

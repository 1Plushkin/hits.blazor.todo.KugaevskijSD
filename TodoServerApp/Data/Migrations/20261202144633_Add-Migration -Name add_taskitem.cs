using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TodoServerApp.Migrations
{
    /// <inheritdoc />
    public partial class AddMigrationNameadd_taskitem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TaskItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FinshData = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskItems", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "TaskItems",
                columns: new[] { "Id", "CreatedDate", "Description", "FinshData", "Title" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 2, 19, 46, 33, 69, DateTimeKind.Local).AddTicks(9253), "Описание задачи", null, "Задача 1" },
                    { 2, new DateTime(2026, 12, 2, 19, 46, 33, 69, DateTimeKind.Local).AddTicks(9265), "Описание задачи", null, "Задача 2" },
                    { 3, new DateTime(2026, 12, 2, 19, 46, 33, 69, DateTimeKind.Local).AddTicks(9266), "Описание задачи", null, "Задача 3" },
                    { 4, new DateTime(2026, 12, 2, 19, 46, 33, 69, DateTimeKind.Local).AddTicks(9267), "Описание задачи", null, "Задача 4" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TaskItems");
        }
    }
}

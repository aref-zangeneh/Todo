using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class EditEntitiesMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 6, 17, 50, 36, 90, DateTimeKind.Utc).AddTicks(3987));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 6, 17, 50, 36, 90, DateTimeKind.Utc).AddTicks(3989));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 6, 17, 50, 36, 90, DateTimeKind.Utc).AddTicks(3991));

            migrationBuilder.UpdateData(
                table: "TaskStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 6, 17, 50, 36, 90, DateTimeKind.Utc).AddTicks(4160));

            migrationBuilder.UpdateData(
                table: "TaskStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 6, 17, 50, 36, 90, DateTimeKind.Utc).AddTicks(4162));

            migrationBuilder.UpdateData(
                table: "TaskStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 6, 17, 50, 36, 90, DateTimeKind.Utc).AddTicks(4164));

            migrationBuilder.UpdateData(
                table: "TaskStatuses",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 6, 17, 50, 36, 90, DateTimeKind.Utc).AddTicks(4165));

            migrationBuilder.UpdateData(
                table: "TaskStatuses",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 6, 17, 50, 36, 90, DateTimeKind.Utc).AddTicks(4167));

            migrationBuilder.UpdateData(
                table: "TodoTaskCategories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 6, 17, 50, 36, 90, DateTimeKind.Utc).AddTicks(4135));

            migrationBuilder.UpdateData(
                table: "TodoTaskCategories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 6, 17, 50, 36, 90, DateTimeKind.Utc).AddTicks(4138));

            migrationBuilder.UpdateData(
                table: "TodoTaskCategories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 6, 17, 50, 36, 90, DateTimeKind.Utc).AddTicks(4140));

            migrationBuilder.UpdateData(
                table: "TodoTaskCategories",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 6, 17, 50, 36, 90, DateTimeKind.Utc).AddTicks(4142));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 6, 16, 49, 32, 839, DateTimeKind.Utc).AddTicks(9945));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 6, 16, 49, 32, 839, DateTimeKind.Utc).AddTicks(9947));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 6, 16, 49, 32, 839, DateTimeKind.Utc).AddTicks(9948));

            migrationBuilder.UpdateData(
                table: "TaskStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 6, 16, 49, 32, 840, DateTimeKind.Utc).AddTicks(123));

            migrationBuilder.UpdateData(
                table: "TaskStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 6, 16, 49, 32, 840, DateTimeKind.Utc).AddTicks(126));

            migrationBuilder.UpdateData(
                table: "TaskStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 6, 16, 49, 32, 840, DateTimeKind.Utc).AddTicks(127));

            migrationBuilder.UpdateData(
                table: "TaskStatuses",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 6, 16, 49, 32, 840, DateTimeKind.Utc).AddTicks(129));

            migrationBuilder.UpdateData(
                table: "TaskStatuses",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 6, 16, 49, 32, 840, DateTimeKind.Utc).AddTicks(131));

            migrationBuilder.UpdateData(
                table: "TodoTaskCategories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 6, 16, 49, 32, 840, DateTimeKind.Utc).AddTicks(99));

            migrationBuilder.UpdateData(
                table: "TodoTaskCategories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 6, 16, 49, 32, 840, DateTimeKind.Utc).AddTicks(102));

            migrationBuilder.UpdateData(
                table: "TodoTaskCategories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 6, 16, 49, 32, 840, DateTimeKind.Utc).AddTicks(103));

            migrationBuilder.UpdateData(
                table: "TodoTaskCategories",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 6, 16, 49, 32, 840, DateTimeKind.Utc).AddTicks(105));
        }
    }
}

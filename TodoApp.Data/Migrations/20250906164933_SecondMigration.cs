using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TodoApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class SecondMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CompletedAt",
                table: "TodoTasks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "StartedAt",
                table: "TodoTasks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "StatusChangedAt",
                table: "TodoTasks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                table: "TodoTasks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<TimeSpan>(
                name: "TotalWorkTime",
                table: "TodoTasks",
                type: "time",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TaskStatuses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Color = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskStatuses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TaskTimeTrackings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TodoTaskId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Duration = table.Column<TimeSpan>(type: "time", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskTimeTrackings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaskTimeTrackings_TaskStatuses_StatusId",
                        column: x => x.StatusId,
                        principalTable: "TaskStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TaskTimeTrackings_TodoTasks_TodoTaskId",
                        column: x => x.TodoTaskId,
                        principalTable: "TodoTasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2025, 9, 6, 16, 49, 32, 839, DateTimeKind.Utc).AddTicks(9945), "کاربر ادمین" });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2025, 9, 6, 16, 49, 32, 839, DateTimeKind.Utc).AddTicks(9947), "کاربر عادی" });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2025, 9, 6, 16, 49, 32, 839, DateTimeKind.Utc).AddTicks(9948), "مدیر نرم‌افزار" });

            migrationBuilder.InsertData(
                table: "TaskStatuses",
                columns: new[] { "Id", "Color", "CreatedAt", "Description", "IsActive", "Name" },
                values: new object[,]
                {
                    { 1, "#6c757d", new DateTime(2025, 9, 6, 16, 49, 32, 840, DateTimeKind.Utc).AddTicks(123), "Task is not started yet", true, "To Do" },
                    { 2, "#007bff", new DateTime(2025, 9, 6, 16, 49, 32, 840, DateTimeKind.Utc).AddTicks(126), "Task is currently being worked on", true, "In Progress" },
                    { 3, "#28a745", new DateTime(2025, 9, 6, 16, 49, 32, 840, DateTimeKind.Utc).AddTicks(127), "Task is completed", true, "Done" },
                    { 4, "#dc3545", new DateTime(2025, 9, 6, 16, 49, 32, 840, DateTimeKind.Utc).AddTicks(129), "Task is blocked and cannot proceed", true, "Blocked" },
                    { 5, "#ffc107", new DateTime(2025, 9, 6, 16, 49, 32, 840, DateTimeKind.Utc).AddTicks(131), "Task is temporarily paused", true, "On Hold" }
                });

            migrationBuilder.UpdateData(
                table: "TodoTaskCategories",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Description", "Title" },
                values: new object[] { new DateTime(2025, 9, 6, 16, 49, 32, 840, DateTimeKind.Utc).AddTicks(99), "Debug related tasks", "Debugging" });

            migrationBuilder.UpdateData(
                table: "TodoTaskCategories",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Description", "Title" },
                values: new object[] { new DateTime(2025, 9, 6, 16, 49, 32, 840, DateTimeKind.Utc).AddTicks(102), "App development tasks", "Develop" });

            migrationBuilder.UpdateData(
                table: "TodoTaskCategories",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Description", "Title" },
                values: new object[] { new DateTime(2025, 9, 6, 16, 49, 32, 840, DateTimeKind.Utc).AddTicks(103), "App testing tasks", "Testing" });

            migrationBuilder.UpdateData(
                table: "TodoTaskCategories",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "Description", "Title" },
                values: new object[] { new DateTime(2025, 9, 6, 16, 49, 32, 840, DateTimeKind.Utc).AddTicks(105), "CI/CD operations", "DevOps" });

            migrationBuilder.CreateIndex(
                name: "IX_TodoTasks_StatusId",
                table: "TodoTasks",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskStatuses_Name",
                table: "TaskStatuses",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TaskTimeTrackings_StatusId",
                table: "TaskTimeTrackings",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskTimeTrackings_TodoTaskId",
                table: "TaskTimeTrackings",
                column: "TodoTaskId");

            migrationBuilder.AddForeignKey(
                name: "FK_TodoTasks_TaskStatuses_StatusId",
                table: "TodoTasks",
                column: "StatusId",
                principalTable: "TaskStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TodoTasks_TaskStatuses_StatusId",
                table: "TodoTasks");

            migrationBuilder.DropTable(
                name: "TaskTimeTrackings");

            migrationBuilder.DropTable(
                name: "TaskStatuses");

            migrationBuilder.DropIndex(
                name: "IX_TodoTasks_StatusId",
                table: "TodoTasks");

            migrationBuilder.DropColumn(
                name: "CompletedAt",
                table: "TodoTasks");

            migrationBuilder.DropColumn(
                name: "StartedAt",
                table: "TodoTasks");

            migrationBuilder.DropColumn(
                name: "StatusChangedAt",
                table: "TodoTasks");

            migrationBuilder.DropColumn(
                name: "StatusId",
                table: "TodoTasks");

            migrationBuilder.DropColumn(
                name: "TotalWorkTime",
                table: "TodoTasks");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2025, 9, 6, 14, 39, 17, 125, DateTimeKind.Utc).AddTicks(3779), "Administrator with full access" });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2025, 9, 6, 14, 39, 17, 125, DateTimeKind.Utc).AddTicks(3781), "Regular user" });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2025, 9, 6, 14, 39, 17, 125, DateTimeKind.Utc).AddTicks(3783), "Manager with elevated privileges" });

            migrationBuilder.UpdateData(
                table: "TodoTaskCategories",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Description", "Title" },
                values: new object[] { new DateTime(2025, 9, 6, 14, 39, 17, 125, DateTimeKind.Utc).AddTicks(3913), "Work-related tasks", "Work" });

            migrationBuilder.UpdateData(
                table: "TodoTaskCategories",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Description", "Title" },
                values: new object[] { new DateTime(2025, 9, 6, 14, 39, 17, 125, DateTimeKind.Utc).AddTicks(3915), "Personal tasks", "Personal" });

            migrationBuilder.UpdateData(
                table: "TodoTaskCategories",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Description", "Title" },
                values: new object[] { new DateTime(2025, 9, 6, 14, 39, 17, 125, DateTimeKind.Utc).AddTicks(3917), "Shopping list", "Shopping" });

            migrationBuilder.UpdateData(
                table: "TodoTaskCategories",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "Description", "Title" },
                values: new object[] { new DateTime(2025, 9, 6, 14, 39, 17, 125, DateTimeKind.Utc).AddTicks(3919), "Health and fitness", "Health" });
        }
    }
}

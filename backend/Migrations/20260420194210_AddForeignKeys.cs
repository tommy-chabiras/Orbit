using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddForeignKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Todos_UserId",
                table: "Todos",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ChecklistEntries_UserId",
                table: "ChecklistEntries",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ChecklistCompletions_ChecklistEntryId",
                table: "ChecklistCompletions",
                column: "ChecklistEntryId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityLogs_UserId",
                table: "ActivityLogs",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityLogs_Users_UserId",
                table: "ActivityLogs",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ChecklistCompletions_ChecklistEntries_ChecklistEntryId",
                table: "ChecklistCompletions",
                column: "ChecklistEntryId",
                principalTable: "ChecklistEntries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ChecklistEntries_Users_UserId",
                table: "ChecklistEntries",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Todos_Users_UserId",
                table: "Todos",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ActivityLogs_Users_UserId",
                table: "ActivityLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_ChecklistCompletions_ChecklistEntries_ChecklistEntryId",
                table: "ChecklistCompletions");

            migrationBuilder.DropForeignKey(
                name: "FK_ChecklistEntries_Users_UserId",
                table: "ChecklistEntries");

            migrationBuilder.DropForeignKey(
                name: "FK_Todos_Users_UserId",
                table: "Todos");

            migrationBuilder.DropIndex(
                name: "IX_Todos_UserId",
                table: "Todos");

            migrationBuilder.DropIndex(
                name: "IX_ChecklistEntries_UserId",
                table: "ChecklistEntries");

            migrationBuilder.DropIndex(
                name: "IX_ChecklistCompletions_ChecklistEntryId",
                table: "ChecklistCompletions");

            migrationBuilder.DropIndex(
                name: "IX_ActivityLogs_UserId",
                table: "ActivityLogs");
        }
    }
}

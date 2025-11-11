using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace R2U.IoT.ResourcesQueue.Entities.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddRetriesColumnAndIndexForActionAndStatusColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Retries",
                table: "Queue",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Queue_Action",
                table: "Queue",
                column: "Action");

            migrationBuilder.CreateIndex(
                name: "IX_Queue_ItemStatus",
                table: "Queue",
                column: "ItemStatus");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Queue_Action",
                table: "Queue");

            migrationBuilder.DropIndex(
                name: "IX_Queue_ItemStatus",
                table: "Queue");

            migrationBuilder.DropColumn(
                name: "Retries",
                table: "Queue");
        }
    }
}

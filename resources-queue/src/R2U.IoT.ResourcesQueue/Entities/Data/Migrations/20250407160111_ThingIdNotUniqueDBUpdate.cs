using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace R2U.IoT.ResourcesQueue.Data.Migrations
{
    /// <inheritdoc />
    public partial class ThingIdNotUniqueDBUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Queue_ThingId",
                table: "Queue");

            migrationBuilder.CreateIndex(
                name: "IX_Queue_Id",
                table: "Queue",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Queue_ThingId",
                table: "Queue",
                column: "ThingId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Queue_Id",
                table: "Queue");

            migrationBuilder.DropIndex(
                name: "IX_Queue_ThingId",
                table: "Queue");

            migrationBuilder.CreateIndex(
                name: "IX_Queue_ThingId",
                table: "Queue",
                column: "ThingId",
                unique: true);
        }
    }
}

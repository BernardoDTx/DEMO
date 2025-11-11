using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace R2U.IoT.ResourcesQueue.Entities.Data.Migrations
{
    /// <inheritdoc />
    public partial class ApplyDbMap : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Queue",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ItemStatus = table.Column<string>(type: "varchar", maxLength: 50, nullable: false),
                    Action = table.Column<string>(type: "varchar", maxLength: 50, nullable: false),
                    ThingId = table.Column<string>(type: "varchar(1000)", nullable: false),
                    Priority = table.Column<string>(type: "varchar", maxLength: 50, nullable: false),
                    JsonData = table.Column<string>(type: "jsonb", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamptz", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedAt = table.Column<DateTime>(type: "timestamptz", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Queue", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Queue_ThingId",
                table: "Queue",
                column: "ThingId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Queue");
        }
    }
}

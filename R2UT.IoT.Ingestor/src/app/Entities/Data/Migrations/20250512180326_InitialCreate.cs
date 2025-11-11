using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace R2UT.IoT.Ingestor.Entities.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DeviceMetricMap",
                columns: table => new
                {
                    ThingId = table.Column<string>(type: "varchar", maxLength: 500, nullable: false),
                    Alias = table.Column<decimal>(type: "numeric(20,0)", nullable: false),
                    Name = table.Column<string>(type: "varchar", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeviceMetricMap", x => new { x.ThingId, x.Alias, x.Name });
                });

            migrationBuilder.CreateIndex(
                name: "IX_DeviceMetricMap_ThingId",
                table: "DeviceMetricMap",
                column: "ThingId");

            migrationBuilder.CreateIndex(
                name: "IX_DeviceMetricMap_ThingId_Alias",
                table: "DeviceMetricMap",
                columns: new[] { "ThingId", "Alias" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DeviceMetricMap_ThingId_Alias_Name",
                table: "DeviceMetricMap",
                columns: new[] { "ThingId", "Alias", "Name" },
                unique: true);

            migrationBuilder.Sql("ALTER TABLE \"DeviceMetricMap\" SET UNLOGGED;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DeviceMetricMap");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace R2UT.IoT.Ingestor.Entities.Data.Migrations
{
    /// <inheritdoc />
    public partial class IncludePhysicalDeviceName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PhysicalDeviceName",
                table: "DeviceMetricMap",
                type: "varchar",
                maxLength: 255,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PhysicalDeviceName",
                table: "DeviceMetricMap");
        }
    }
}

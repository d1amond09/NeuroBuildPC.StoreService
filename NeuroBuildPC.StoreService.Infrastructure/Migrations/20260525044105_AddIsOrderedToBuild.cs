using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NeuroBuildPC.StoreService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIsOrderedToBuild : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsOrdered",
                table: "PcBuilds",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsOrdered",
                table: "PcBuilds");
        }
    }
}

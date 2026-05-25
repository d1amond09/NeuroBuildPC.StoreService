using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NeuroBuildPC.StoreService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAiCompatibilityScoreAndIsAiCheckedToTablePcBuilds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "AiCompatibilityScore",
                table: "PcBuilds",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsAiChecked",
                table: "PcBuilds",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AiCompatibilityScore",
                table: "PcBuilds");

            migrationBuilder.DropColumn(
                name: "IsAiChecked",
                table: "PcBuilds");
        }
    }
}

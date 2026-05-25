using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NeuroBuildPC.StoreService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMultipleStoragesFixed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PcBuildStorages");

            migrationBuilder.CreateTable(
                name: "BuildStorageItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PcBuildId = table.Column<Guid>(type: "uuid", nullable: false),
                    StorageId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BuildStorageItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BuildStorageItems_Components_StorageId",
                        column: x => x.StorageId,
                        principalTable: "Components",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BuildStorageItems_PcBuilds_PcBuildId",
                        column: x => x.PcBuildId,
                        principalTable: "PcBuilds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BuildStorageItems_PcBuildId",
                table: "BuildStorageItems",
                column: "PcBuildId");

            migrationBuilder.CreateIndex(
                name: "IX_BuildStorageItems_StorageId",
                table: "BuildStorageItems",
                column: "StorageId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BuildStorageItems");

            migrationBuilder.CreateTable(
                name: "PcBuildStorages",
                columns: table => new
                {
                    PcBuildId = table.Column<Guid>(type: "uuid", nullable: false),
                    StoragesId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PcBuildStorages", x => new { x.PcBuildId, x.StoragesId });
                    table.ForeignKey(
                        name: "FK_PcBuildStorages_Components_StoragesId",
                        column: x => x.StoragesId,
                        principalTable: "Components",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PcBuildStorages_PcBuilds_PcBuildId",
                        column: x => x.PcBuildId,
                        principalTable: "PcBuilds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PcBuildStorages_StoragesId",
                table: "PcBuildStorages",
                column: "StoragesId");
        }
    }
}

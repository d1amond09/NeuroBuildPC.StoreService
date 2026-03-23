using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NeuroBuildPC.StoreService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CoolerTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoolerTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FormFactors",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormFactors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Manufacturer",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Manufacturer", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MemoryTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemoryTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SocketTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SocketTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StorageTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StorageTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Components",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ManufacturerId = table.Column<Guid>(type: "uuid", nullable: false),
                    Price = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    ImageUrl = table.Column<string>(type: "text", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    StockQuantity = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    AdditionalSpecifications = table.Column<string>(type: "jsonb", nullable: false),
                    ComponentKind = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    CoolerTypeId = table.Column<Guid>(type: "uuid", nullable: true),
                    MaxCoolingTdpW = table.Column<int>(type: "integer", nullable: true),
                    HeightMm = table.Column<int>(type: "integer", nullable: true),
                    SocketTypeId = table.Column<Guid>(type: "uuid", nullable: true),
                    SupportedMemoryId = table.Column<Guid>(type: "uuid", nullable: true),
                    Cores = table.Column<int>(type: "integer", nullable: true),
                    Threads = table.Column<int>(type: "integer", nullable: true),
                    BaseClockGhz = table.Column<decimal>(type: "numeric", nullable: true),
                    TdpWattage = table.Column<int>(type: "integer", nullable: true),
                    HasIntegratedGraphics = table.Column<bool>(type: "boolean", nullable: true),
                    GpuChipset = table.Column<string>(type: "text", nullable: true),
                    VideoMemoryGB = table.Column<int>(type: "integer", nullable: true),
                    LengthMm = table.Column<int>(type: "integer", nullable: true),
                    Gpu_TdpWattage = table.Column<int>(type: "integer", nullable: true),
                    RecommendedPsuWattage = table.Column<int>(type: "integer", nullable: true),
                    Motherboard_SocketTypeId = table.Column<Guid>(type: "uuid", nullable: true),
                    FormFactorId = table.Column<Guid>(type: "uuid", nullable: true),
                    Motherboard_SupportedMemoryId = table.Column<Guid>(type: "uuid", nullable: true),
                    Chipset = table.Column<string>(type: "text", nullable: true),
                    MemorySlots = table.Column<int>(type: "integer", nullable: true),
                    MaxMemoryCapacityGB = table.Column<int>(type: "integer", nullable: true),
                    M2Slots = table.Column<int>(type: "integer", nullable: true),
                    MaxMotherboardSizeId = table.Column<Guid>(type: "uuid", nullable: true),
                    MaxGpuLengthMm = table.Column<int>(type: "integer", nullable: true),
                    MaxCpuCoolerHeightMm = table.Column<int>(type: "integer", nullable: true),
                    PowerSupply_FormFactorId = table.Column<Guid>(type: "uuid", nullable: true),
                    Wattage = table.Column<int>(type: "integer", nullable: true),
                    EfficiencyRating = table.Column<string>(type: "text", nullable: true),
                    IsModular = table.Column<bool>(type: "boolean", nullable: true),
                    MemoryTypeId = table.Column<Guid>(type: "uuid", nullable: true),
                    TotalCapacityGB = table.Column<int>(type: "integer", nullable: true),
                    ModulesCount = table.Column<int>(type: "integer", nullable: true),
                    SpeedMHz = table.Column<int>(type: "integer", nullable: true),
                    CasLatency = table.Column<int>(type: "integer", nullable: true),
                    StorageTypeId = table.Column<Guid>(type: "uuid", nullable: true),
                    CapacityGB = table.Column<int>(type: "integer", nullable: true),
                    ReadSpeedMBps = table.Column<int>(type: "integer", nullable: true),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Components", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Components_CoolerTypes_CoolerTypeId",
                        column: x => x.CoolerTypeId,
                        principalTable: "CoolerTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Components_FormFactors_FormFactorId",
                        column: x => x.FormFactorId,
                        principalTable: "FormFactors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Components_FormFactors_MaxMotherboardSizeId",
                        column: x => x.MaxMotherboardSizeId,
                        principalTable: "FormFactors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Components_FormFactors_PowerSupply_FormFactorId",
                        column: x => x.PowerSupply_FormFactorId,
                        principalTable: "FormFactors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Components_Manufacturer_ManufacturerId",
                        column: x => x.ManufacturerId,
                        principalTable: "Manufacturer",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Components_MemoryTypes_MemoryTypeId",
                        column: x => x.MemoryTypeId,
                        principalTable: "MemoryTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Components_MemoryTypes_Motherboard_SupportedMemoryId",
                        column: x => x.Motherboard_SupportedMemoryId,
                        principalTable: "MemoryTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Components_MemoryTypes_SupportedMemoryId",
                        column: x => x.SupportedMemoryId,
                        principalTable: "MemoryTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Components_SocketTypes_Motherboard_SocketTypeId",
                        column: x => x.Motherboard_SocketTypeId,
                        principalTable: "SocketTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Components_SocketTypes_SocketTypeId",
                        column: x => x.SocketTypeId,
                        principalTable: "SocketTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Components_StorageTypes_StorageTypeId",
                        column: x => x.StorageTypeId,
                        principalTable: "StorageTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CoolerSupportedSockets",
                columns: table => new
                {
                    CoolerId = table.Column<Guid>(type: "uuid", nullable: false),
                    SupportedSocketsId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoolerSupportedSockets", x => new { x.CoolerId, x.SupportedSocketsId });
                    table.ForeignKey(
                        name: "FK_CoolerSupportedSockets_Components_CoolerId",
                        column: x => x.CoolerId,
                        principalTable: "Components",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CoolerSupportedSockets_SocketTypes_SupportedSocketsId",
                        column: x => x.SupportedSocketsId,
                        principalTable: "SocketTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PcBuilds",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    BuildName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    SelectedCpuId = table.Column<Guid>(type: "uuid", nullable: true),
                    SelectedMotherboardId = table.Column<Guid>(type: "uuid", nullable: true),
                    SelectedGpuId = table.Column<Guid>(type: "uuid", nullable: true),
                    SelectedRamId = table.Column<Guid>(type: "uuid", nullable: true),
                    SelectedPsuId = table.Column<Guid>(type: "uuid", nullable: true),
                    SelectedCaseId = table.Column<Guid>(type: "uuid", nullable: true),
                    SelectedCoolerId = table.Column<Guid>(type: "uuid", nullable: true),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PcBuilds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PcBuilds_Components_SelectedCaseId",
                        column: x => x.SelectedCaseId,
                        principalTable: "Components",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PcBuilds_Components_SelectedCoolerId",
                        column: x => x.SelectedCoolerId,
                        principalTable: "Components",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PcBuilds_Components_SelectedCpuId",
                        column: x => x.SelectedCpuId,
                        principalTable: "Components",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PcBuilds_Components_SelectedGpuId",
                        column: x => x.SelectedGpuId,
                        principalTable: "Components",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PcBuilds_Components_SelectedMotherboardId",
                        column: x => x.SelectedMotherboardId,
                        principalTable: "Components",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PcBuilds_Components_SelectedPsuId",
                        column: x => x.SelectedPsuId,
                        principalTable: "Components",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PcBuilds_Components_SelectedRamId",
                        column: x => x.SelectedRamId,
                        principalTable: "Components",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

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
                name: "IX_Components_CoolerTypeId",
                table: "Components",
                column: "CoolerTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Components_FormFactorId",
                table: "Components",
                column: "FormFactorId");

            migrationBuilder.CreateIndex(
                name: "IX_Components_Id",
                table: "Components",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Components_ManufacturerId",
                table: "Components",
                column: "ManufacturerId");

            migrationBuilder.CreateIndex(
                name: "IX_Components_MaxMotherboardSizeId",
                table: "Components",
                column: "MaxMotherboardSizeId");

            migrationBuilder.CreateIndex(
                name: "IX_Components_MemoryTypeId",
                table: "Components",
                column: "MemoryTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Components_Motherboard_SocketTypeId",
                table: "Components",
                column: "Motherboard_SocketTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Components_Motherboard_SupportedMemoryId",
                table: "Components",
                column: "Motherboard_SupportedMemoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Components_Name",
                table: "Components",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Components_PowerSupply_FormFactorId",
                table: "Components",
                column: "PowerSupply_FormFactorId");

            migrationBuilder.CreateIndex(
                name: "IX_Components_SocketTypeId",
                table: "Components",
                column: "SocketTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Components_StorageTypeId",
                table: "Components",
                column: "StorageTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Components_SupportedMemoryId",
                table: "Components",
                column: "SupportedMemoryId");

            migrationBuilder.CreateIndex(
                name: "IX_CoolerSupportedSockets_SupportedSocketsId",
                table: "CoolerSupportedSockets",
                column: "SupportedSocketsId");

            migrationBuilder.CreateIndex(
                name: "IX_PcBuilds_SelectedCaseId",
                table: "PcBuilds",
                column: "SelectedCaseId");

            migrationBuilder.CreateIndex(
                name: "IX_PcBuilds_SelectedCoolerId",
                table: "PcBuilds",
                column: "SelectedCoolerId");

            migrationBuilder.CreateIndex(
                name: "IX_PcBuilds_SelectedCpuId",
                table: "PcBuilds",
                column: "SelectedCpuId");

            migrationBuilder.CreateIndex(
                name: "IX_PcBuilds_SelectedGpuId",
                table: "PcBuilds",
                column: "SelectedGpuId");

            migrationBuilder.CreateIndex(
                name: "IX_PcBuilds_SelectedMotherboardId",
                table: "PcBuilds",
                column: "SelectedMotherboardId");

            migrationBuilder.CreateIndex(
                name: "IX_PcBuilds_SelectedPsuId",
                table: "PcBuilds",
                column: "SelectedPsuId");

            migrationBuilder.CreateIndex(
                name: "IX_PcBuilds_SelectedRamId",
                table: "PcBuilds",
                column: "SelectedRamId");

            migrationBuilder.CreateIndex(
                name: "IX_PcBuildStorages_StoragesId",
                table: "PcBuildStorages",
                column: "StoragesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CoolerSupportedSockets");

            migrationBuilder.DropTable(
                name: "PcBuildStorages");

            migrationBuilder.DropTable(
                name: "PcBuilds");

            migrationBuilder.DropTable(
                name: "Components");

            migrationBuilder.DropTable(
                name: "CoolerTypes");

            migrationBuilder.DropTable(
                name: "FormFactors");

            migrationBuilder.DropTable(
                name: "Manufacturer");

            migrationBuilder.DropTable(
                name: "MemoryTypes");

            migrationBuilder.DropTable(
                name: "SocketTypes");

            migrationBuilder.DropTable(
                name: "StorageTypes");
        }
    }
}

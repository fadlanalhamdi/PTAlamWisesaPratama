using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace companyprofile.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Armadas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NomorPolisi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    JenisKendaraan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NamaDriver = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StatusArmada = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LokasiTerakhir = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Armadas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Laporans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JudulLaporan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Keterangan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TanggalLaporan = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Laporans", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PesanPelanggans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nama = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pesan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TanggalKirim = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PesanPelanggans", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Pengirimans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArmadaId = table.Column<int>(type: "int", nullable: false),
                    Tujuan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StatusPengiriman = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TanggalPengiriman = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pengirimans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pengirimans_Armadas_ArmadaId",
                        column: x => x.ArmadaId,
                        principalTable: "Armadas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TrackingArmadas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArmadaId = table.Column<int>(type: "int", nullable: false),
                    Lokasi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StatusPengiriman = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WaktuUpdate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrackingArmadas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrackingArmadas_Armadas_ArmadaId",
                        column: x => x.ArmadaId,
                        principalTable: "Armadas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Pengirimans_ArmadaId",
                table: "Pengirimans",
                column: "ArmadaId");

            migrationBuilder.CreateIndex(
                name: "IX_TrackingArmadas_ArmadaId",
                table: "TrackingArmadas",
                column: "ArmadaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Laporans");

            migrationBuilder.DropTable(
                name: "Pengirimans");

            migrationBuilder.DropTable(
                name: "PesanPelanggans");

            migrationBuilder.DropTable(
                name: "TrackingArmadas");

            migrationBuilder.DropTable(
                name: "Armadas");
        }
    }
}

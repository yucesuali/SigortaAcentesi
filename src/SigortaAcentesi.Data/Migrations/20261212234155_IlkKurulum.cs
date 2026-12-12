using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SigortaAcentesi.Data.Migrations
{
    /// <inheritdoc />
    public partial class IlkKurulum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Musteriler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TcKimlikNo = table.Column<string>(type: "char(11)", unicode: false, fixedLength: true, maxLength: 11, nullable: false),
                    DogumTarihi = table.Column<DateTime>(type: "date", nullable: false),
                    Il = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Adres = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Soyad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Telefon = table.Column<string>(type: "varchar(11)", unicode: false, maxLength: 11, nullable: false),
                    Eposta = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Musteriler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Temsilciler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KomisyonOrani = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    IseBaslamaTarihi = table.Column<DateTime>(type: "date", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    Ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Soyad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Telefon = table.Column<string>(type: "varchar(11)", unicode: false, maxLength: 11, nullable: false),
                    Eposta = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Temsilciler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Policeler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PoliceNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    BaslangicTarihi = table.Column<DateTime>(type: "date", nullable: false),
                    BitisTarihi = table.Column<DateTime>(type: "date", nullable: false),
                    Prim = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Durum = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MusteriId = table.Column<int>(type: "int", nullable: false),
                    TemsilciId = table.Column<int>(type: "int", nullable: false),
                    PoliceTipi = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Plaka = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: true),
                    MarkaModel = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    ModelYili = table.Column<int>(type: "int", nullable: true),
                    AracDegeri = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    KonutAdresi = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Metrekare = table.Column<int>(type: "int", nullable: true),
                    YapiYili = table.Column<int>(type: "int", nullable: true),
                    BinaDegeri = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SigortaliYasi = table.Column<int>(type: "int", nullable: true),
                    KapsamTuru = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    AracTipi = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    HasarsizlikKademesi = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Policeler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Policeler_Musteriler_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "Musteriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Policeler_Temsilciler_TemsilciId",
                        column: x => x.TemsilciId,
                        principalTable: "Temsilciler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Hasarlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PoliceId = table.Column<int>(type: "int", nullable: false),
                    HasarTarihi = table.Column<DateTime>(type: "date", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    TalepEdilenTutar = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OdenenTutar = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Durum = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hasarlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Hasarlar_Policeler_PoliceId",
                        column: x => x.PoliceId,
                        principalTable: "Policeler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Taksitler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PoliceId = table.Column<int>(type: "int", nullable: false),
                    TaksitNo = table.Column<int>(type: "int", nullable: false),
                    VadeTarihi = table.Column<DateTime>(type: "date", nullable: false),
                    Tutar = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OdendiMi = table.Column<bool>(type: "bit", nullable: false),
                    OdemeTarihi = table.Column<DateTime>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Taksitler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Taksitler_Policeler_PoliceId",
                        column: x => x.PoliceId,
                        principalTable: "Policeler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Hasarlar_PoliceId",
                table: "Hasarlar",
                column: "PoliceId");

            migrationBuilder.CreateIndex(
                name: "IX_Musteriler_TcKimlikNo",
                table: "Musteriler",
                column: "TcKimlikNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Policeler_BitisTarihi",
                table: "Policeler",
                column: "BitisTarihi");

            migrationBuilder.CreateIndex(
                name: "IX_Policeler_MusteriId",
                table: "Policeler",
                column: "MusteriId");

            migrationBuilder.CreateIndex(
                name: "IX_Policeler_PoliceNo",
                table: "Policeler",
                column: "PoliceNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Policeler_TemsilciId",
                table: "Policeler",
                column: "TemsilciId");

            migrationBuilder.CreateIndex(
                name: "IX_Taksitler_PoliceId_TaksitNo",
                table: "Taksitler",
                columns: new[] { "PoliceId", "TaksitNo" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Hasarlar");

            migrationBuilder.DropTable(
                name: "Taksitler");

            migrationBuilder.DropTable(
                name: "Policeler");

            migrationBuilder.DropTable(
                name: "Musteriler");

            migrationBuilder.DropTable(
                name: "Temsilciler");
        }
    }
}

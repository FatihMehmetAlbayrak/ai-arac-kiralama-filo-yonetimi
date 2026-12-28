using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AracKiralama.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kullanicilar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    KullaniciAdi = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    SifreHash = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    AdSoyad = table.Column<string>(type: "TEXT", nullable: false),
                    Rol = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanicilar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Musteriler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AdSoyad = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    TcKimlikNo = table.Column<string>(type: "TEXT", maxLength: 11, nullable: false),
                    Telefon = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    EhliyetSinifi = table.Column<string>(type: "TEXT", nullable: false),
                    EhliyetTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    MusteriSegmenti = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Musteriler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Subeler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SubeAdi = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Sehir = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Telefon = table.Column<string>(type: "TEXT", maxLength: 25, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subeler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AiSorgulari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    KullaniciId = table.Column<int>(type: "INTEGER", nullable: false),
                    Tarih = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Soru = table.Column<string>(type: "TEXT", nullable: false),
                    Yanit = table.Column<string>(type: "TEXT", nullable: false),
                    OzellikTipi = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AiSorgulari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AiSorgulari_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Araclar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SubeId = table.Column<int>(type: "INTEGER", nullable: false),
                    Plaka = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Marka = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    Model = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    Yil = table.Column<int>(type: "INTEGER", nullable: false),
                    YakitTuru = table.Column<int>(type: "INTEGER", nullable: false),
                    VitesTuru = table.Column<int>(type: "INTEGER", nullable: false),
                    GunlukBazUcret = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    GuncelKm = table.Column<int>(type: "INTEGER", nullable: false),
                    SonrakiBakimKm = table.Column<int>(type: "INTEGER", nullable: false),
                    KoltukSayisi = table.Column<int>(type: "INTEGER", nullable: false),
                    BagajHacmiLt = table.Column<int>(type: "INTEGER", nullable: false),
                    Durum = table.Column<int>(type: "INTEGER", nullable: false),
                    AracTipi = table.Column<string>(type: "TEXT", maxLength: 13, nullable: false),
                    KapiSayisi = table.Column<int>(type: "INTEGER", nullable: true),
                    MenzilKm = table.Column<int>(type: "INTEGER", nullable: true),
                    BataryaKapasitesiKwh = table.Column<decimal>(type: "TEXT", nullable: true),
                    DortCekerMi = table.Column<bool>(type: "INTEGER", nullable: true),
                    TasimaKapasitesiTon = table.Column<double>(type: "REAL", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Araclar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Araclar_Subeler_SubeId",
                        column: x => x.SubeId,
                        principalTable: "Subeler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BakimKayitlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AracId = table.Column<int>(type: "INTEGER", nullable: false),
                    BakimTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    IslemTuru = table.Column<int>(type: "INTEGER", nullable: false),
                    YapilanKm = table.Column<int>(type: "INTEGER", nullable: false),
                    Maliyet = table.Column<decimal>(type: "TEXT", precision: 12, scale: 2, nullable: false),
                    ServisAdi = table.Column<string>(type: "TEXT", nullable: false),
                    Aciklama = table.Column<string>(type: "TEXT", nullable: false),
                    TamamlandiMi = table.Column<bool>(type: "INTEGER", nullable: false),
                    TamamlanmaTarihi = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BakimKayitlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BakimKayitlari_Araclar_AracId",
                        column: x => x.AracId,
                        principalTable: "Araclar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BelgeUyarilari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AracId = table.Column<int>(type: "INTEGER", nullable: false),
                    BelgeTipi = table.Column<int>(type: "INTEGER", nullable: false),
                    BaslangicTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    BitisTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Ucret = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BelgeUyarilari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BelgeUyarilari_Araclar_AracId",
                        column: x => x.AracId,
                        principalTable: "Araclar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Kiralamalar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AracId = table.Column<int>(type: "INTEGER", nullable: false),
                    MusteriId = table.Column<int>(type: "INTEGER", nullable: false),
                    KullaniciId = table.Column<int>(type: "INTEGER", nullable: false),
                    BaslangicTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    PlanlananBitisTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    GercekTeslimTarihi = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CikisKm = table.Column<int>(type: "INTEGER", nullable: false),
                    DonusKm = table.Column<int>(type: "INTEGER", nullable: true),
                    GunlukKmLimiti = table.Column<int>(type: "INTEGER", nullable: false),
                    ToplamTutar = table.Column<decimal>(type: "TEXT", precision: 12, scale: 2, nullable: false),
                    Depozito = table.Column<decimal>(type: "TEXT", precision: 12, scale: 2, nullable: false),
                    GecikmeUcreti = table.Column<decimal>(type: "TEXT", precision: 12, scale: 2, nullable: false),
                    KmAsimUcreti = table.Column<decimal>(type: "TEXT", precision: 12, scale: 2, nullable: false),
                    HasarKesintisi = table.Column<decimal>(type: "TEXT", precision: 12, scale: 2, nullable: false),
                    DepozitoIadeEdildi = table.Column<bool>(type: "INTEGER", nullable: false),
                    Durum = table.Column<int>(type: "INTEGER", nullable: false),
                    HasarNotu = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kiralamalar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Kiralamalar_Araclar_AracId",
                        column: x => x.AracId,
                        principalTable: "Araclar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Kiralamalar_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Kiralamalar_Musteriler_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "Musteriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Odemeler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    KiralamaId = table.Column<int>(type: "INTEGER", nullable: false),
                    Tutar = table.Column<decimal>(type: "TEXT", precision: 12, scale: 2, nullable: false),
                    OdemeTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    OdemeYontemi = table.Column<int>(type: "INTEGER", nullable: false),
                    OdemeTipi = table.Column<int>(type: "INTEGER", nullable: false),
                    Aciklama = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Odemeler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Odemeler_Kiralamalar_KiralamaId",
                        column: x => x.KiralamaId,
                        principalTable: "Kiralamalar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AiSorgulari_KullaniciId",
                table: "AiSorgulari",
                column: "KullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Araclar_Plaka",
                table: "Araclar",
                column: "Plaka",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Araclar_SubeId",
                table: "Araclar",
                column: "SubeId");

            migrationBuilder.CreateIndex(
                name: "IX_BakimKayitlari_AracId",
                table: "BakimKayitlari",
                column: "AracId");

            migrationBuilder.CreateIndex(
                name: "IX_BelgeUyarilari_AracId",
                table: "BelgeUyarilari",
                column: "AracId");

            migrationBuilder.CreateIndex(
                name: "IX_Kiralamalar_AracId",
                table: "Kiralamalar",
                column: "AracId");

            migrationBuilder.CreateIndex(
                name: "IX_Kiralamalar_KullaniciId",
                table: "Kiralamalar",
                column: "KullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Kiralamalar_MusteriId",
                table: "Kiralamalar",
                column: "MusteriId");

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_KullaniciAdi",
                table: "Kullanicilar",
                column: "KullaniciAdi",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Musteriler_TcKimlikNo",
                table: "Musteriler",
                column: "TcKimlikNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Odemeler_KiralamaId",
                table: "Odemeler",
                column: "KiralamaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AiSorgulari");

            migrationBuilder.DropTable(
                name: "BakimKayitlari");

            migrationBuilder.DropTable(
                name: "BelgeUyarilari");

            migrationBuilder.DropTable(
                name: "Odemeler");

            migrationBuilder.DropTable(
                name: "Kiralamalar");

            migrationBuilder.DropTable(
                name: "Araclar");

            migrationBuilder.DropTable(
                name: "Kullanicilar");

            migrationBuilder.DropTable(
                name: "Musteriler");

            migrationBuilder.DropTable(
                name: "Subeler");
        }
    }
}

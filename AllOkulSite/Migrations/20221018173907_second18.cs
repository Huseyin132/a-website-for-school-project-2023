using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AllOkulSite.Migrations
{
    public partial class second18 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DenemeAnahtarForms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DenemeId = table.Column<int>(type: "int", nullable: false),
                    Kitapcik = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CevapFormu = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DenemeAnahtarForms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DenemeDersBolumAnahtarForms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DenemeAnahtarFormId = table.Column<int>(type: "int", nullable: false),
                    DersBolumId = table.Column<int>(type: "int", nullable: false),
                    DersBolumAdi = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DenemeDersBolumAnahtarForms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DenemeDersBolumOgrenciForms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OgrenciId = table.Column<int>(type: "int", nullable: false),
                    DenemeOgrenciFormId = table.Column<int>(type: "int", nullable: false),
                    DenemeDersBolumAnahtarFormId = table.Column<int>(type: "int", nullable: false),
                    DersBolumId = table.Column<int>(type: "int", nullable: false),
                    DersBolumAdi = table.Column<int>(type: "int", nullable: false),
                    Dogrusay = table.Column<int>(type: "int", nullable: false),
                    Yanlissay = table.Column<int>(type: "int", nullable: false),
                    Bossay = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DenemeDersBolumOgrenciForms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DenemeOgrenciForms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DenemeId = table.Column<int>(type: "int", nullable: false),
                    OgrenciId = table.Column<int>(type: "int", nullable: false),
                    Kitapcik = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CevapFormu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Dogrusay = table.Column<int>(type: "int", nullable: false),
                    Yanlissay = table.Column<int>(type: "int", nullable: false),
                    Bossay = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DenemeOgrenciForms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Denemes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    YayinEvi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OkulAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SinavTürü = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Metin = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Denemes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DenemeSoruAnahtars",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DenemeDersBolumAnahtarFormId = table.Column<int>(type: "int", nullable: false),
                    KonuId = table.Column<int>(type: "int", nullable: false),
                    KonuAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cevap = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SoruNo = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DenemeSoruAnahtars", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DenemeSoruOgrencis",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DenemeDersBolumOgrenciFormId = table.Column<int>(type: "int", nullable: false),
                    DenemeSoruAnahtarId = table.Column<int>(type: "int", nullable: false),
                    KonuId = table.Column<int>(type: "int", nullable: false),
                    KonuAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OgrenciId = table.Column<int>(type: "int", nullable: false),
                    SoruNo = table.Column<int>(type: "int", nullable: false),
                    Cevap = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Durum = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DenemeSoruOgrencis", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DersBolumus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Bolum = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sinif = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DersBolumus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DersProgramis",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OgrenciId = table.Column<int>(type: "int", nullable: false),
                    Kayit = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DersProgramis", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Konus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    konu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DersBolumuId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Konus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "odevs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DersBolumu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Metin = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OgretmenId = table.Column<int>(type: "int", nullable: false),
                    OgrenciId = table.Column<int>(type: "int", nullable: false),
                    OdevVerilmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Teslimtarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_odevs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Ogrencis",
                columns: table => new
                {
                    UserBaseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Sinifi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Subesi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OgrenciNo = table.Column<int>(type: "int", nullable: false),
                    YaramazlikPuani = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ogrencis", x => x.UserBaseId);
                });

            migrationBuilder.CreateTable(
                name: "Ogretmens",
                columns: table => new
                {
                    UserBaseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DersBolumu = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ogretmens", x => x.UserBaseId);
                });

            migrationBuilder.CreateTable(
                name: "RandevuBosSaatlers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OgretmenId = table.Column<int>(type: "int", nullable: false),
                    IdareciId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RandevuBosSaatlers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Randevus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TalepOlusturulmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OgrenciId = table.Column<int>(type: "int", nullable: false),
                    Onaylandi = table.Column<bool>(type: "bit", nullable: false),
                    Yazi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OgretmenId = table.Column<int>(type: "int", nullable: false),
                    IdareciId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Randevus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SoruHavuzu_Cevaps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CevaplayanOgrenciId = table.Column<int>(type: "int", nullable: false),
                    SoruId = table.Column<int>(type: "int", nullable: false),
                    GonderildigiTarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Metin = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResimYolu = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SoruHavuzu_Cevaps", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SoruHavuzu_Sorus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GonderenOgrenciId = table.Column<int>(type: "int", nullable: false),
                    Sinif = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GonderildigiTarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FotografYolu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Metin = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TestKitapAdi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SorununSayfasi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SorununNo = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SoruHavuzu_Sorus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TestSonucus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    YuklenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OgrenciId = table.Column<int>(type: "int", nullable: false),
                    Sinif = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OkulAdi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DogruSay = table.Column<int>(type: "int", nullable: false),
                    YanlisSay = table.Column<int>(type: "int", nullable: false),
                    BosSay = table.Column<int>(type: "int", nullable: false),
                    TestKonusuId = table.Column<int>(type: "int", nullable: false),
                    DenemeSonucuId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestSonucus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserBases",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TelefonNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OkulIleIlişkisiKesildi = table.Column<bool>(type: "bit", nullable: false),
                    KullaniciTuru = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserBases", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Velis",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OgrenciIleIlişkisi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OgrenciId = table.Column<int>(type: "int", nullable: false),
                    Meslek = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserBaseId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Velis", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DenemeAnahtarForms");

            migrationBuilder.DropTable(
                name: "DenemeDersBolumAnahtarForms");

            migrationBuilder.DropTable(
                name: "DenemeDersBolumOgrenciForms");

            migrationBuilder.DropTable(
                name: "DenemeOgrenciForms");

            migrationBuilder.DropTable(
                name: "Denemes");

            migrationBuilder.DropTable(
                name: "DenemeSoruAnahtars");

            migrationBuilder.DropTable(
                name: "DenemeSoruOgrencis");

            migrationBuilder.DropTable(
                name: "DersBolumus");

            migrationBuilder.DropTable(
                name: "DersProgramis");

            migrationBuilder.DropTable(
                name: "Konus");

            migrationBuilder.DropTable(
                name: "odevs");

            migrationBuilder.DropTable(
                name: "Ogrencis");

            migrationBuilder.DropTable(
                name: "Ogretmens");

            migrationBuilder.DropTable(
                name: "RandevuBosSaatlers");

            migrationBuilder.DropTable(
                name: "Randevus");

            migrationBuilder.DropTable(
                name: "SoruHavuzu_Cevaps");

            migrationBuilder.DropTable(
                name: "SoruHavuzu_Sorus");

            migrationBuilder.DropTable(
                name: "TestSonucus");

            migrationBuilder.DropTable(
                name: "UserBases");

            migrationBuilder.DropTable(
                name: "Velis");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

namespace AllOkulSite.Migrations
{
    public partial class _29_03 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DenemeAnahtarForms");

            migrationBuilder.DropTable(
                name: "DenemeDersBolumAnahtarForms");

            migrationBuilder.DropTable(
                name: "DenemeDersBolumOgrenciForms");

            migrationBuilder.DropTable(
                name: "DenemeSoruAnahtars");

            migrationBuilder.DropTable(
                name: "DenemeSoruOgrencis");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Velis",
                table: "Velis");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "Velis");

            migrationBuilder.AlterColumn<int>(
                name: "UserBaseId",
                table: "Velis",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Velis",
                table: "Velis",
                column: "UserBaseId");

            migrationBuilder.CreateTable(
                name: "DenemeBolums",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DersBolumuId = table.Column<int>(type: "int", nullable: false),
                    DersBolumuName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DenemeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DenemeBolums", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DenemeCevapForms",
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
                    table.PrimaryKey("PK_DenemeCevapForms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DenemeSoruCevabis",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DenemeOgranciFormId = table.Column<int>(type: "int", nullable: false),
                    KonuId = table.Column<int>(type: "int", nullable: false),
                    Konuadi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DenemeSorusuId = table.Column<int>(type: "int", nullable: false),
                    DenemeId = table.Column<int>(type: "int", nullable: false),
                    OgrenciId = table.Column<int>(type: "int", nullable: false),
                    Cevap = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Durum = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DenemeSoruCevabis", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DenemeSorusus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DenemeBolumId = table.Column<int>(type: "int", nullable: false),
                    DenemeId = table.Column<int>(type: "int", nullable: false),
                    CevapFormId = table.Column<int>(type: "int", nullable: false),
                    KonuId = table.Column<int>(type: "int", nullable: false),
                    DogruCevap = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DenemeSorusus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Idarecis",
                columns: table => new
                {
                    UserBaseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Bolum = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Idarecis", x => x.UserBaseId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DenemeBolums");

            migrationBuilder.DropTable(
                name: "DenemeCevapForms");

            migrationBuilder.DropTable(
                name: "DenemeSoruCevabis");

            migrationBuilder.DropTable(
                name: "DenemeSorusus");

            migrationBuilder.DropTable(
                name: "Idarecis");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Velis",
                table: "Velis");

            migrationBuilder.AlterColumn<int>(
                name: "UserBaseId",
                table: "Velis",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "Velis",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Velis",
                table: "Velis",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "DenemeAnahtarForms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CevapFormu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DenemeId = table.Column<int>(type: "int", nullable: false),
                    Kitapcik = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                    DersBolumAdi = table.Column<int>(type: "int", nullable: false),
                    DersBolumId = table.Column<int>(type: "int", nullable: false)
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
                    Bossay = table.Column<int>(type: "int", nullable: false),
                    DenemeDersBolumAnahtarFormId = table.Column<int>(type: "int", nullable: false),
                    DenemeOgrenciFormId = table.Column<int>(type: "int", nullable: false),
                    DersBolumAdi = table.Column<int>(type: "int", nullable: false),
                    DersBolumId = table.Column<int>(type: "int", nullable: false),
                    Dogrusay = table.Column<int>(type: "int", nullable: false),
                    OgrenciId = table.Column<int>(type: "int", nullable: false),
                    Yanlissay = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DenemeDersBolumOgrenciForms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DenemeSoruAnahtars",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Cevap = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DenemeDersBolumAnahtarFormId = table.Column<int>(type: "int", nullable: false),
                    KonuAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KonuId = table.Column<int>(type: "int", nullable: false),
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
                    Cevap = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DenemeDersBolumOgrenciFormId = table.Column<int>(type: "int", nullable: false),
                    DenemeSoruAnahtarId = table.Column<int>(type: "int", nullable: false),
                    Durum = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KonuAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KonuId = table.Column<int>(type: "int", nullable: false),
                    OgrenciId = table.Column<int>(type: "int", nullable: false),
                    SoruNo = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DenemeSoruOgrencis", x => x.Id);
                });
        }
    }
}

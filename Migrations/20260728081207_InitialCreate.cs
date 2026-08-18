using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Proje.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BelgeTurleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BelgeTurleri", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Birimler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Birimler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Etiketler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Etiketler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roller",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roller", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Kullanicilar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: true),
                    Eposta = table.Column<string>(type: "TEXT", nullable: true),
                    ParolaHash = table.Column<string>(type: "TEXT", nullable: true),
                    AktifMi = table.Column<bool>(type: "INTEGER", nullable: false),
                    RolId = table.Column<int>(type: "INTEGER", nullable: false),
                    BirimId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanicilar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Kullanicilar_Birimler_BirimId",
                        column: x => x.BirimId,
                        principalTable: "Birimler",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Kullanicilar_Roller_RolId",
                        column: x => x.RolId,
                        principalTable: "Roller",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Belgeler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Baslik = table.Column<string>(type: "TEXT", nullable: true),
                    Aciklama = table.Column<string>(type: "TEXT", nullable: true),
                    KayitTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    KayitNumarasi = table.Column<string>(type: "TEXT", nullable: true),
                    Gonderici = table.Column<string>(type: "TEXT", nullable: true),
                    AliciBirim = table.Column<string>(type: "TEXT", nullable: true),
                    IslemDurumu = table.Column<string>(type: "TEXT", nullable: true),
                    BelgeId = table.Column<int>(type: "INTEGER", nullable: false),
                    BelgeTUruId = table.Column<int>(type: "INTEGER", nullable: true),
                    BirimId = table.Column<int>(type: "INTEGER", nullable: false),
                    KullaniciId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Belgeler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Belgeler_BelgeTurleri_BelgeTUruId",
                        column: x => x.BelgeTUruId,
                        principalTable: "BelgeTurleri",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Belgeler_Birimler_BirimId",
                        column: x => x.BirimId,
                        principalTable: "Birimler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Belgeler_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BelgeEtiketleri",
                columns: table => new
                {
                    BelgeId = table.Column<int>(type: "INTEGER", nullable: false),
                    EtiketId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BelgeEtiketleri", x => new { x.BelgeId, x.EtiketId });
                    table.ForeignKey(
                        name: "FK_BelgeEtiketleri_Belgeler_BelgeId",
                        column: x => x.BelgeId,
                        principalTable: "Belgeler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BelgeEtiketleri_Etiketler_EtiketId",
                        column: x => x.EtiketId,
                        principalTable: "Etiketler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BelgeVersiyonlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Versiyon = table.Column<string>(type: "TEXT", nullable: true),
                    DosyaYolu = table.Column<string>(type: "TEXT", nullable: true),
                    YuklemeTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    BelgeId = table.Column<int>(type: "INTEGER", nullable: false),
                    YukleyenId = table.Column<int>(type: "INTEGER", nullable: false),
                    YukleyenKullaniciId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BelgeVersiyonlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BelgeVersiyonlari_Belgeler_BelgeId",
                        column: x => x.BelgeId,
                        principalTable: "Belgeler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BelgeVersiyonlari_Kullanicilar_YukleyenKullaniciId",
                        column: x => x.YukleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "IslemGecmisleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    IslemTuru = table.Column<string>(type: "TEXT", nullable: true),
                    Aciklama = table.Column<string>(type: "TEXT", nullable: true),
                    Tarih = table.Column<DateTime>(type: "TEXT", nullable: false),
                    KullaniciId = table.Column<int>(type: "INTEGER", nullable: false),
                    BelgeId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IslemGecmisleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IslemGecmisleri_Belgeler_BelgeId",
                        column: x => x.BelgeId,
                        principalTable: "Belgeler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IslemGecmisleri_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BelgeEtiketleri_EtiketId",
                table: "BelgeEtiketleri",
                column: "EtiketId");

            migrationBuilder.CreateIndex(
                name: "IX_Belgeler_BelgeTUruId",
                table: "Belgeler",
                column: "BelgeTUruId");

            migrationBuilder.CreateIndex(
                name: "IX_Belgeler_BirimId",
                table: "Belgeler",
                column: "BirimId");

            migrationBuilder.CreateIndex(
                name: "IX_Belgeler_KullaniciId",
                table: "Belgeler",
                column: "KullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_BelgeVersiyonlari_BelgeId",
                table: "BelgeVersiyonlari",
                column: "BelgeId");

            migrationBuilder.CreateIndex(
                name: "IX_BelgeVersiyonlari_YukleyenKullaniciId",
                table: "BelgeVersiyonlari",
                column: "YukleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_IslemGecmisleri_BelgeId",
                table: "IslemGecmisleri",
                column: "BelgeId");

            migrationBuilder.CreateIndex(
                name: "IX_IslemGecmisleri_KullaniciId",
                table: "IslemGecmisleri",
                column: "KullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_BirimId",
                table: "Kullanicilar",
                column: "BirimId");

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_RolId",
                table: "Kullanicilar",
                column: "RolId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BelgeEtiketleri");

            migrationBuilder.DropTable(
                name: "BelgeVersiyonlari");

            migrationBuilder.DropTable(
                name: "IslemGecmisleri");

            migrationBuilder.DropTable(
                name: "Etiketler");

            migrationBuilder.DropTable(
                name: "Belgeler");

            migrationBuilder.DropTable(
                name: "BelgeTurleri");

            migrationBuilder.DropTable(
                name: "Kullanicilar");

            migrationBuilder.DropTable(
                name: "Birimler");

            migrationBuilder.DropTable(
                name: "Roller");
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Proje.Models;

namespace Proje.Data
{
    public class UygulamaDbContext : DbContext
    {
        public UygulamaDbContext(DbContextOptions<UygulamaDbContext> options) : base(options)
        {
        }

        // 1. Veritabanı Tabloları (DbSet)
        public DbSet<Belge> Belgeler { get; set; } = null!;
        public DbSet<BelgeTuru> BelgeTurleri { get; set; } = null!;
        public DbSet<BelgeVersiyon> BelgeVersiyonlari { get; set; } = null!;
        public DbSet<Birim> Birimler { get; set; } = null!;
        public DbSet<Kullanici> Kullanicilar { get; set; } = null!;
        public DbSet<Rol> Roller { get; set; } = null!;
        public DbSet<Etiket> Etiketler { get; set; } = null!;
        public DbSet<BelgeEtiket> BelgeEtiketleri { get; set; } = null!;
        public DbSet<IslemGecmisi> IslemGecmisleri { get; set; } = null!;

        // 2. Tablo İlişkileri ve Özel Kısıtlamalar (Fluent API)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // A) BelgeEtiket (Çoka-Çok İlişki Köprü Tablosu)
            modelBuilder.Entity<BelgeEtiket>()
                .HasKey(be => new { be.BelgeId, be.EtiketId });

            modelBuilder.Entity<BelgeEtiket>()
                .HasOne(be => be.Belge)
                .WithMany(b => b.BelgeEtiketleri)
                .HasForeignKey(be => be.BelgeId);

            modelBuilder.Entity<BelgeEtiket>()
                .HasOne(be => be.Etiket)
                .WithMany(e => e.BelgeEtiketleri)
                .HasForeignKey(be => be.EtiketId);

            // B) IslemGecmisi - Belge İlişkisi (Logların silinmesini engeller)
            modelBuilder.Entity<IslemGecmisi>()
                .HasOne(ig => ig.Belge)
                .WithMany(b => b.IslemGecmisleri)
                .HasForeignKey(ig => ig.BelgeId)
                .OnDelete(DeleteBehavior.Restrict);

            // C) IslemGecmisi - Kullanici İlişkisi (Logların silinmesini engeller)
            modelBuilder.Entity<IslemGecmisi>()
                .HasOne(ig => ig.Kullanici)
                .WithMany(k => k.IslemGecmisleri)
                .HasForeignKey(ig => ig.KullaniciId)
                .OnDelete(DeleteBehavior.Restrict);

            // D) BelgeVersiyon - Belge İlişkisi
            modelBuilder.Entity<BelgeVersiyon>()
                .HasOne(bv => bv.Belge)
                .WithMany(b => b.Versiyonlar)
                .HasForeignKey(bv => bv.BelgeId)
                .OnDelete(DeleteBehavior.Cascade);


            // 1. Önce Rolleri Ekliyoruz (RolId zorunlu olduğu için)
            modelBuilder.Entity<Rol>().HasData(
                new Rol { Id = 1, Ad = "Admin" },
                new Rol { Id = 2, Ad = "Kullanıcı" }
            );

            // 2. Birimleri Ekliyoruz
            modelBuilder.Entity<Birim>().HasData(
                new Birim { Id = 1, Ad = "Yazılım Geliştirme" },
                new Birim { Id = 2, Ad = "İnsan Kaynakları" }
            );

            // 3. Kullanıcıları Ekliyoruz (Senin model alanlarına birebir uygun!)
            modelBuilder.Entity<Kullanici>().HasData(
                new Kullanici
                {
                    Id = 1,
                    Name = "Ahmet Yılmaz",
                    Eposta = "ahmet@test.com",
                    ParolaHash = "123456", // Test için temsili hash
                    RolId = 1,             // Admin rolü
                    BirimId = 1,           // Yazılım birimi
                    AktifMi = true
                },
                new Kullanici
                {
                    Id = 2,
                    Name = "Ayşe Kaya",
                    Eposta = "ayse@test.com",
                    ParolaHash = "123456",
                    RolId = 2,             // Kullanıcı rolü
                    BirimId = 2,           // İnsan Kaynakları
                    AktifMi = true
                }
            );
        }
    }
}
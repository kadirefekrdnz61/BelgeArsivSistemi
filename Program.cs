using System;
using System.Linq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Proje.Data;
using Proje.Models;

namespace Proje
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var host = CreateHostBuilder(args).Build();

            using (var scope = host.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    var context = services.GetRequiredService<UygulamaDbContext>();

                    // 1. Veritabanı yoksa oluşturur
                    context.Database.EnsureCreated();

                    // 2. Controller'lar ile %100 uyumlu seed verilerini ekler
                    SeedVerileriniEkle(context);
                }
                catch (Exception ex)
                {
                    var logger = services.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "Veritabanı oluşturulurken hata meydana geldi.");
                }
            }

            host.Run();
        }

        private static void SeedVerileriniEkle(UygulamaDbContext context)
        {
            // 1. Rol Ekleme
            if (!context.Roller.Any())
            {
                context.Roller.Add(new Rol { Ad = "Admin" });
                context.Roller.Add(new Rol { Ad = "Kullanici" });
                context.SaveChanges();
            }

            // 2. Birim Ekleme
            if (!context.Birimler.Any())
            {
                context.Birimler.Add(new Birim { Ad = "Bilgi İşlem Dairesi Başkanlığı" });
                context.Birimler.Add(new Birim { Ad = "Yazılım Şube Müdürlüğü" });
                context.SaveChanges();
            }

            // 3. Belge Türü Ekleme (BelgeTuruController ve DTO ile tam uyumlu)
            if (!context.BelgeTurleri.Any())
            {
                context.BelgeTurleri.Add(new BelgeTuru { Ad = "Dilekçe", Aciklama = "Genel dilekçeler ve resmi talepler" });
                context.BelgeTurleri.Add(new BelgeTuru { Ad = "Rapor", Aciklama = "Teknik ve idari faaliyet raporları" });
                context.BelgeTurleri.Add(new BelgeTuru { Ad = "Evrak", Aciklama = "Kurum içi ve dışı resmi yazışmalar" });
                context.SaveChanges();
            }

            // 4. Admin Kullanıcısı Ekleme (AuthController ve KullaniciController BCrypt yapısıyla birebir uyumlu)
            if (!context.Kullanicilar.Any())
            {
                var adminRol = context.Roller.First(r => r.Ad == "Admin");
                var varsayilanBirim = context.Birimler.First();

                // KullaniciController ve AuthController'da kullanılan BCrypt hashleme metodu
                string bcryptSifre = BCrypt.Net.BCrypt.HashPassword("123456");

                context.Kullanicilar.Add(new Kullanici
                {
                    Name = "Kadir Efe Karadeniz",
                    Eposta = "admin@test.com",
                    ParolaHash = bcryptSifre,
                    AktifMi = true,
                    RolId = adminRol.Id,
                    BirimId = varsayilanBirim.Id
                });

                context.SaveChanges();
            }
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}
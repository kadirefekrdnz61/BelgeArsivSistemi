using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Proje.Data;
using FluentValidation;
using System.Reflection;
using Microsoft.AspNetCore.Authentication.Cookies; // 🍪 Cookie desteği için eklendi

namespace Proje
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<UygulamaDbContext>(options =>
                options.UseSqlite(Configuration.GetConnectionString("DefaultConnection")));

            services.AddControllersWithViews();

            // 🍪 COOKIE AUTHENTICATION HİZMETİ (EKLENEN KISIM)
            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Auth/Login";     // Yetkisiz kullanıcı buraya yönlendirilir
                    options.LogoutPath = "/Auth/Logout";   // Çıkış adresi
                    options.ExpireTimeSpan = TimeSpan.FromHours(2); // Oturum 2 saat geçerli
                    options.Cookie.Name = "KullaniciOturumCookie";
                });

            // Projedeki tüm Validator sınıflarını (KullaniciCreateDtoValidator vb.) sisteme kaydeder.
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            // ⚠️ KRİTİK SIRALAMA: UseAuthentication HER ZAMAN UseAuthorization'dan ÖNCE GELMELİDİR!
            app.UseAuthentication(); // 🍪 1. Kimlik Doğrulama (Sen kimsin?)
            app.UseAuthorization();  // 🔑 2. Yetkilendirme (Nereye girmene izin var?)

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Auth}/{action=Login}/{id?}");
            });
        }
    }
}
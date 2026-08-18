using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proje.Data;
using Proje.DTOs;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Proje.Controllers
{
    public class AuthController : Controller
    {
        private readonly UygulamaDbContext _context;

        public AuthController(UygulamaDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            // 1. Kullanıcıyı ve Rol bilgilerini çekiyoruz
            var kullanici = await _context.Kullanicilar
                .Include(k => k.Rol)
                .FirstOrDefaultAsync(k => k.Eposta == dto.Eposta);

            if (kullanici == null ||
                string.IsNullOrEmpty(kullanici.ParolaHash) ||
                string.IsNullOrEmpty(dto.Parola))
            {
                ModelState.AddModelError("", "E-posta adresi veya şifre hatalı!");
                return View(dto);
            }

            // 🛡️ BCrypt kaldırıldı, doğrudan düz metin şifre kontrolü yapılıyor
            bool sifreDogruMu = (dto.Parola == kullanici.ParolaHash);

            if (!sifreDogruMu)
            {
                ModelState.AddModelError("", "E-posta adresi veya şifre hatalı!");
                return View(dto);
            }

            if (!kullanici.AktifMi)
            {
                ModelState.AddModelError("", "Hesabınız pasif durumdadır. Yöneticinizle iletişime geçin.");
                return View(dto);
            }

            // 2. Claim (Kimlik Bilgileri ve Rol) Hazırlığı
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, kullanici.Id.ToString()),
                new Claim(ClaimTypes.Name, kullanici.Name ?? ""),
                new Claim(ClaimTypes.Email, kullanici.Eposta),
                new Claim(ClaimTypes.Role, kullanici.Rol?.Ad ?? "Kullanici")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true
            };

            // 3. Oturumu Başlat (Cookie Oluştur)
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            // 🔄 DEĞİŞİKLİK: Kullanıcı listesi yerine doğrudan Ana Sayfaya (Home/Index) yönlendiriyoruz
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Auth");
        }
    }
}
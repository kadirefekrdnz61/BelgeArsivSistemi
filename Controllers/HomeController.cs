using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proje.Data;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Proje.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly UygulamaDbContext _context;

        public HomeController(UygulamaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // 1. Kullanıcı İstatistikleri
            ViewBag.ToplamKullanici = await _context.Kullanicilar.CountAsync();
            ViewBag.AktifKullanici = await _context.Kullanicilar.CountAsync(k => k.AktifMi);

            // 2. Gerçek Belge İstatistikleri
            ViewBag.ToplamBelge = await _context.Belgeler.CountAsync();

            var buAy = DateTime.Now.Month;
            var buYil = DateTime.Now.Year;
            ViewBag.BuAyEklenen = await _context.Belgeler
                .Where(b => b.KayitTarihi.Month == buAy && b.KayitTarihi.Year == buYil)
                .CountAsync();

            // 3. Son Yüklenen 5 Belgeyi Çekiyoruz (Yükleyen bilgisiyle beraber)
            var sonBelgeler = await _context.Belgeler
                .Include(b => b.Kullanici)
                .OrderByDescending(b => b.KayitTarihi)
                .Take(5)
                .ToListAsync();

            // Veriyi (sonBelgeler listesini) View'a gönderiyoruz
            return View(sonBelgeler);
        }
    }
}
using System;
using System.IO;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proje.Data;
using Proje.DTOs;
using Proje.Models;

namespace Proje.Controllers
{
    public class BelgeController : Controller
    {
        private readonly UygulamaDbContext _context;
        private readonly IWebHostEnvironment _env;

        public BelgeController(UygulamaDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: /Belge/Index (Arşiv Listesi, Arama ve Tümünü Gör)
        [HttpGet]
        public async Task<IActionResult> Index(string aramaMetni)
        {
            var sorgu = _context.Belgeler
                .Include(b => b.Kullanici)
                .Include(b => b.Birim)
                .AsQueryable();

            // Arama kutusuna bir şey yazıldıysa filtreleme yapıyoruz
            if (!string.IsNullOrEmpty(aramaMetni))
            {
                sorgu = sorgu.Where(b => b.Baslik.Contains(aramaMetni) ||
                                         b.KayitNumarasi.Contains(aramaMetni) ||
                                         b.Gonderici.Contains(aramaMetni));
                ViewBag.AramaMetni = aramaMetni;
            }

            var belgeler = await sorgu.OrderByDescending(b => b.KayitTarihi).ToListAsync();
            return View(belgeler);
        }

        // GET: /Belge/Detay/{id} (Belge İnceleme Sayfası)
        [HttpGet]
        public async Task<IActionResult> Detay(int id)
        {
            var belge = await _context.Belgeler
                .Include(b => b.Kullanici)
                .Include(b => b.Birim)
                .Include(b => b.Versiyonlar)
                .Include(b => b.IslemGecmisleri)
                    .ThenInclude(ig => ig.Kullanici)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (belge == null)
            {
                return NotFound();
            }

            return View(belge);
        }

        // GET: /Belge/Sil/{id} (Silme Onay Sayfası)
        [HttpGet]
        public async Task<IActionResult> Sil(int id)
        {
            var belge = await _context.Belgeler
                .Include(b => b.Birim)
                .Include(b => b.Versiyonlar)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (belge == null)
            {
                return NotFound();
            }

            return View(belge);
        }

        // POST: /Belge/Sil/{id} (Kesin Silme İşlemi)
        [HttpPost, ActionName("Sil")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SilConfirmed(int id)
        {
            var belge = await _context.Belgeler
                .Include(b => b.Versiyonlar)
                .Include(b => b.IslemGecmisleri)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (belge != null)
            {
                // 1. Fiziksel Dosyaları (wwwroot/uploads altındakileri) silme
                if (belge.Versiyonlar != null)
                {
                    foreach (var versiyon in belge.Versiyonlar)
                    {
                        if (!string.IsNullOrEmpty(versiyon.DosyaYolu))
                        {
                            var tamYol = Path.Combine(_env.WebRootPath, versiyon.DosyaYolu.TrimStart('/'));
                            if (System.IO.File.Exists(tamYol))
                            {
                                System.IO.File.Delete(tamYol);
                            }
                        }
                    }
                }

                // 2. Veritabanından İlişkili Kayıtları ve Belgeyi Kaldırma
                _context.BelgeVersiyonlari.RemoveRange(belge.Versiyonlar);
                _context.IslemGecmisleri.RemoveRange(belge.IslemGecmisleri);
                _context.Belgeler.Remove(belge);

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: /Belge/Yukle veya /Belge/Create
        [HttpGet]
        [Route("Belge/Yukle")]
        [Route("Belge/Create")]
        public async Task<IActionResult> Yukle()
        {
            await DropdownlariYukleAsync();
            return View();
        }

        // POST: /Belge/Yukle veya /Belge/Create
        [HttpPost]
        [Route("Belge/Yukle")]
        [Route("Belge/Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Yukle(BelgeYukleDto dto)
        {
            if (!ModelState.IsValid)
            {
                await DropdownlariYukleAsync();
                return View(dto);
            }

            if (dto.Dosya != null && dto.Dosya.Length > 0)
            {
                // 1. Fiziksel Dosya Kaydı (wwwroot/uploads)
                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var uniqueFileName = Guid.NewGuid().ToString() + "_" + dto.Dosya.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.Dosya.CopyToAsync(stream);
                }

                // Aktif Kullanıcı Tespiti (Veritabanındaki ilk kullanıcı kullanılır)[cite: 2]
                var mevcutKullanici = await _context.Kullanicilar.FirstOrDefaultAsync();
                int kullaniciId = mevcutKullanici != null ? mevcutKullanici.Id : 1;

                // 2. Belge Tablosu Kaydı (Modeldeki alan adlarıyla birebir)[cite: 2]
                var yeniBelge = new Belge
                {
                    Baslik = dto.Baslik,
                    Aciklama = dto.Aciklama ?? string.Empty,
                    KayitTarihi = DateTime.Now,
                    KayitNumarasi = string.IsNullOrWhiteSpace(dto.KayitNumarasi)
                        ? "EVK-" + DateTime.Now.ToString("yyyyMMddHHmmss")
                        : dto.KayitNumarasi,
                    Gonderici = dto.Gonderici ?? string.Empty,
                    AliciBirim = dto.AliciBirim ?? string.Empty,
                    IslemDurumu = "Yeni",
                    BelgeId = dto.BelgeTuruId, // Belge.cs içindeki Foreign Key[cite: 2]
                    BirimId = dto.BirimId,
                    KullaniciId = kullaniciId
                };

                _context.Belgeler.Add(yeniBelge);
                await _context.SaveChangesAsync();

                // 3. BelgeVersiyon Kaydı (BelgeVersiyon.cs ile tam uyumlu)[cite: 2]
                var ilkVersiyon = new BelgeVersiyon
                {
                    BelgeId = yeniBelge.Id,
                    Versiyon = "v1.0",
                    DosyaYolu = "/uploads/" + uniqueFileName,
                    YuklemeTarihi = DateTime.Now,
                    YukleyenId = kullaniciId
                };

                _context.BelgeVersiyonlari.Add(ilkVersiyon);

                // 4. IslemGecmisi Kaydı (IslemGecmisi.cs ile tam uyumlu)[cite: 2]
                var islemKaydi = new IslemGecmisi
                {
                    BelgeId = yeniBelge.Id,
                    KullaniciId = kullaniciId,
                    IslemTuru = "Yukleme",
                    Aciklama = $"'{dto.Baslik}' isimli belge v1.0 olarak yüklendi.",
                    Tarih = DateTime.Now
                };

                _context.IslemGecmisleri.Add(islemKaydi);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", "Lütfen geçerli bir dosya seçiniz.");
            await DropdownlariYukleAsync();
            return View(dto);
        }

        // Belge Türleri ve Birimleri Dropdown Doldurma Yardımcı Metodu
        private async Task DropdownlariYukleAsync()
        {
            var belgeTurleri = await _context.BelgeTurleri.ToListAsync();
            var birimler = await _context.Birimler.ToListAsync();

            ViewBag.BelgeTurleri = new SelectList(belgeTurleri, "Id", "Ad");
            ViewBag.Birimler = new SelectList(birimler, "Id", "Ad");
        }
    }
}
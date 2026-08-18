using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proje.Data;
using Proje.DTOs;
using Proje.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Proje.Controllers
{
    [Authorize] // 🔒 Giriş yapmış tüm kullanıcılar bu Controller'a erişebilir
    public class KullaniciController : Controller
    {
        private readonly UygulamaDbContext _context;
        private readonly IValidator<KullaniciCreateDto> _createValidator;

        public KullaniciController(UygulamaDbContext context, IValidator<KullaniciCreateDto> createValidator)
        {
            _context = context;
            _createValidator = createValidator;
        }

        // 1. KULLANICI LİSTELEME (Giriş yapmış HER KULLANICI görebilir)
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var kullanicilar = await _context.Kullanicilar
                .Include(k => k.Birim)
                .Include(k => k.Rol)
                .ToListAsync();

            return View(kullanicilar);
        }

        // 🟢 2. YENİ KULLANICI EKLEME FORMU (Sadece Admin)
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Birimler = await _context.Birimler.ToListAsync();
            ViewBag.Roller = await _context.Roller.ToListAsync();
            return View();
        }

        // 🟢 YENİ KULLANICI EKLEME (Sadece Admin)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(KullaniciCreateDto dto)
        {
            var validationResult = await _createValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                foreach (var error in validationResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }

                ViewBag.Birimler = await _context.Birimler.ToListAsync();
                ViewBag.Roller = await _context.Roller.ToListAsync();
                return View(dto);
            }

            // BCrypt Kaldırıldı, şifre doğrudan metin olarak atanıyor
            string hashedPassword = dto.Sifre;

            var yeniKullanici = new Kullanici
            {
                Name = dto.Name,
                Eposta = dto.Eposta,
                ParolaHash = hashedPassword,
                BirimId = dto.BirimId,
                RolId = dto.RolId,
                AktifMi = dto.AktifMi
            };

            _context.Kullanicilar.Add(yeniKullanici);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // 🟡 3. KULLANICI DÜZENLEME FORMU (Sadece Admin)
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var kullanici = await _context.Kullanicilar.FindAsync(id);

            if (kullanici == null)
            {
                return NotFound();
            }

            var dto = new KullaniciUpdateDto
            {
                Id = kullanici.Id,
                Name = kullanici.Name,
                Eposta = kullanici.Eposta,
                BirimId = kullanici.BirimId,
                RolId = kullanici.RolId,
                AktifMi = kullanici.AktifMi
            };

            ViewBag.Birimler = await _context.Birimler.ToListAsync();
            ViewBag.Roller = await _context.Roller.ToListAsync();

            return View(dto);
        }

        // 🟡 KULLANICI DÜZENLEME (Sadece Admin)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Edit(KullaniciUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Birimler = await _context.Birimler.ToListAsync();
                ViewBag.Roller = await _context.Roller.ToListAsync();
                return View(dto);
            }

            var kullanici = await _context.Kullanicilar.FindAsync(dto.Id);
            if (kullanici == null)
            {
                return NotFound();
            }

            kullanici.Name = dto.Name;
            kullanici.Eposta = dto.Eposta;
            kullanici.BirimId = dto.BirimId;
            kullanici.RolId = dto.RolId;
            kullanici.AktifMi = dto.AktifMi;

            // BCrypt Kaldırıldı, şifre boş değilse doğrudan metin olarak kaydediliyor
            if (!string.IsNullOrEmpty(dto.Sifre))
            {
                kullanici.ParolaHash = dto.Sifre;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // 🔴 4. KULLANICI SİLME (Sadece Admin)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var kullanici = await _context.Kullanicilar.FindAsync(id);

            if (kullanici != null)
            {
                _context.Kullanicilar.Remove(kullanici);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proje.Data;
using Proje.DTOs;
using Proje.Models;
using System.Threading.Tasks;

namespace Proje.Controllers
{
    [Authorize]
    public class BelgeTuruController : Controller
    {
        private readonly UygulamaDbContext _context;

        public BelgeTuruController(UygulamaDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var liste = await _context.BelgeTurleri.ToListAsync();
            return View(liste);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromForm] BelgeTuruDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var belgeTuru = new BelgeTuru
            {
                Ad = dto.Ad,
                Aciklama = dto.Aciklama
            };

            _context.BelgeTurleri.Add(belgeTuru);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Belge türü eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var belgeTuru = await _context.BelgeTurleri.FindAsync(id);
            if (belgeTuru == null)
            {
                return NotFound();
            }

            var dto = new BelgeTuruDto
            {
                Id = belgeTuru.Id,
                Ad = belgeTuru.Ad,
                Aciklama = belgeTuru.Aciklama
            };

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [FromForm] BelgeTuruDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var belgeTuru = await _context.BelgeTurleri.FindAsync(id);
            if (belgeTuru == null)
            {
                return NotFound();
            }

            belgeTuru.Ad = dto.Ad;
            belgeTuru.Aciklama = dto.Aciklama;

            _context.BelgeTurleri.Update(belgeTuru);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Belge türü güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var belgeTuru = await _context.BelgeTurleri.FindAsync(id);
            if (belgeTuru == null)
            {
                return NotFound();
            }

            _context.BelgeTurleri.Remove(belgeTuru);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Belge türü silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}                                                                                                            
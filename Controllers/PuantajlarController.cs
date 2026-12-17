using GDTasarim.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GDTasarim.Web.Controllers
{
    public class PuantajlarController(GdtasarimDbContext context) : Controller
    {
        private readonly GdtasarimDbContext _context = context;

        private bool IkYetkisiVarMi()
        {
            return HesapController.ModülYetkisiVarMi(HttpContext, "İnsan Kaynakları");
        }

        private async Task ListeleriYukleAsync(int? seciliPersonelId = null, int? seciliSantiyeId = null)
        {
            var personeller = await _context.Personellers
                .Where(p => p.AktifMi)
                .OrderBy(p => p.Ad)
                .ThenBy(p => p.Soyad)
                .Select(p => new
                {
                    p.PersonelId,
                    AdSoyad = p.Ad + " " + p.Soyad
                })
                .ToListAsync();

            var santiyeler = await _context.Santiyelers
                .OrderBy(s => s.SantiyeAdi)
                .ToListAsync();

            ViewBag.Personeller = new SelectList(personeller, "PersonelId", "AdSoyad", seciliPersonelId);
            ViewBag.Santiyeler = new SelectList(santiyeler, "SantiyeId", "SantiyeAdi", seciliSantiyeId);
        }

        public async Task<IActionResult> Index()
        {
            if (!IkYetkisiVarMi())
            {
                TempData["Hata"] = "Puantaj ekranına yalnızca Şirket Sahibi ve İnsan Kaynakları erişebilir.";
                return RedirectToAction("Index", "Home");
            }

            await ListeleriYukleAsync();

            var kayitlar = await _context.Puantajlars
                .Include(p => p.Personel)
                .Include(p => p.Santiye)
                .OrderByDescending(p => p.Tarih)
                .ThenByDescending(p => p.PuantajId)
                .ToListAsync();

            ViewBag.VarsayilanTarih = DateOnly.FromDateTime(DateTime.Today).ToString("yyyy-MM-dd");
            return View(kayitlar);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Puantajlar model)
        {
            if (!IkYetkisiVarMi())
            {
                TempData["Hata"] = "Puantaj ekleme yetkisi yalnızca Şirket Sahibi ve İnsan Kaynaklarına aittir.";
                return RedirectToAction("Index", "Home");
            }

            if (model.PersonelId <= 0 || model.SantiyeId <= 0)
            {
                TempData["Hata"] = "Personel ve şantiye seçimi zorunludur.";
                return RedirectToAction(nameof(Index));
            }

            _context.Puantajlars.Add(model);
            await _context.SaveChangesAsync();

            TempData["Basari"] = "Puantaj kaydı eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IkYetkisiVarMi())
            {
                TempData["Hata"] = "Puantaj silme yetkisi yalnızca Şirket Sahibi ve İnsan Kaynaklarına aittir.";
                return RedirectToAction("Index", "Home");
            }

            var kayit = await _context.Puantajlars.FindAsync(id);
            if (kayit != null)
            {
                _context.Puantajlars.Remove(kayit);
                await _context.SaveChangesAsync();
                TempData["Basari"] = "Puantaj kaydı silindi.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
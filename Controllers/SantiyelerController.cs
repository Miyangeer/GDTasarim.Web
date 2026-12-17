using GDTasarim.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GDTasarim.Web.Controllers
{
    public class SantiyelerController(GdtasarimDbContext context) : Controller
    {
        private readonly GdtasarimDbContext _context = context;

        private bool MuhasebeYetkisiVarMi()
        {
            return HesapController.ModülYetkisiVarMi(HttpContext, "Muhasebe");
        }

        public async Task<IActionResult> Index()
        {
            if (!MuhasebeYetkisiVarMi())
            {
                TempData["Hata"] = "Şantiyeler ekranına yalnızca Şirket Sahibi ve Muhasebe erişebilir.";
                return RedirectToAction("Index", "Home");
            }

            var santiyeler = await _context.Santiyelers
                .OrderByDescending(s => s.SantiyeId)
                .ToListAsync();

            return View(santiyeler);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Santiyeler model)
        {
            if (!MuhasebeYetkisiVarMi())
            {
                TempData["Hata"] = "Şantiye ekleme yetkisi yalnızca Şirket Sahibi ve Muhasebeye aittir.";
                return RedirectToAction("Index", "Home");
            }

            if (string.IsNullOrWhiteSpace(model.SantiyeAdi))
            {
                TempData["Hata"] = "Şantiye adı boş bırakılamaz.";
                return RedirectToAction(nameof(Index));
            }

            model.SantiyeAdi = model.SantiyeAdi.Trim();
            if (string.IsNullOrWhiteSpace(model.Durum))
                model.Durum = "DevamEdiyor";

            _context.Santiyelers.Add(model);
            await _context.SaveChangesAsync();

            TempData["Basari"] = "Yeni şantiye kaydı eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (!MuhasebeYetkisiVarMi())
            {
                TempData["Hata"] = "Şantiye silme yetkisi yalnızca Şirket Sahibi ve Muhasebeye aittir.";
                return RedirectToAction("Index", "Home");
            }

            var santiye = await _context.Santiyelers.FindAsync(id);
            if (santiye != null)
            {
                try
                {
                    _context.Santiyelers.Remove(santiye);
                    await _context.SaveChangesAsync();
                    TempData["Basari"] = "Şantiye kaydı silindi.";
                }
                catch
                {
                    TempData["Hata"] = "Bu şantiyeye bağlı kayıtlar olduğu için silinemedi.";
                }
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
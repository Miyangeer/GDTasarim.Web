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

        private static string NormalizeDurum(string? durum)
        {
            return durum?.Trim() switch
            {
                "Aktif" or "Devam Ediyor" or "DevamEdiyor" or "" or null => "DevamEdiyor",
                "Beklemede" => "Beklemede",
                "Tamamlandı" or "Tamamlandi" => "Tamamlandi",
                _ => "DevamEdiyor"
            };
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

            try
            {
                model.SantiyeAdi = model.SantiyeAdi.Trim();
                model.Konum = string.IsNullOrWhiteSpace(model.Konum) ? "-" : model.Konum.Trim();
                model.Durum = NormalizeDurum(model.Durum);

                if (model.ToplamProjeKari < 0)
                    model.ToplamProjeKari = 0;

                if (model.PrimDagitimOrani < 0)
                    model.PrimDagitimOrani = 0;

                _context.Santiyelers.Add(model);
                await _context.SaveChangesAsync();

                TempData["Basari"] = "Yeni şantiye kaydı eklendi.";
            }
            catch (Exception ex)
            {
                var icHata = ex.InnerException?.Message ?? ex.Message;
                TempData["Hata"] = $"Şantiye eklenirken hata oluştu: {icHata}";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DurumGuncelle(int id, string durum)
        {
            if (!MuhasebeYetkisiVarMi())
            {
                TempData["Hata"] = "Şantiye durumu güncelleme yetkisi yalnızca Şirket Sahibi ve Muhasebeye aittir.";
                return RedirectToAction("Index", "Home");
            }

            var santiye = await _context.Santiyelers.FindAsync(id);
            if (santiye == null)
            {
                TempData["Hata"] = "Şantiye kaydı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                santiye.Durum = NormalizeDurum(durum);
                await _context.SaveChangesAsync();
                TempData["Basari"] = "Şantiye durumu güncellendi.";
            }
            catch (Exception ex)
            {
                var icHata = ex.InnerException?.Message ?? ex.Message;
                TempData["Hata"] = $"Durum güncellenirken hata oluştu: {icHata}";
            }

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
using System.Globalization;
using GDTasarim.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GDTasarim.Web.Controllers
{
    public class AvanslarController(GdtasarimDbContext context) : Controller
    {
        private readonly GdtasarimDbContext _context = context;

        private bool YetkiliMi()
        {
            return HesapController.ModülYetkisiVarMi(HttpContext, "Şirket Sahibi", "Muhasebe");
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? seciliPersonelId = null)
        {
            if (!YetkiliMi())
            {
                TempData["Hata"] = "Avans ekranına yalnızca Şirket Sahibi ve Muhasebe erişebilir.";
                return RedirectToAction("Index", "Home");
            }

            await HazirlaPersoneller(seciliPersonelId);

            var avanslar = await _context.Avanslars
                .OrderByDescending(a => a.AvansId)
                .ToListAsync();

            var personeller = await _context.Personellers.ToListAsync();
            ViewBag.PersonelAdSozlugu = personeller.ToDictionary(
                p => p.PersonelId,
                p => $"{p.Ad} {p.Soyad}".Trim()
            );

            return View(avanslar);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Kaydet(int PersonelId, DateTime Tarih, string Tutar, string? Aciklama)
        {
            if (!YetkiliMi())
            {
                TempData["Hata"] = "Avans kaydetme yetkiniz bulunmuyor.";
                return RedirectToAction("Index", "Home");
            }

            if (PersonelId <= 0)
            {
                TempData["Hata"] = "Lütfen bir personel seçin.";
                return RedirectToAction(nameof(Index));
            }

            var hamTutar = (Tutar ?? string.Empty).Trim();
            if (hamTutar.Contains('.') && hamTutar.Contains(','))
            {
                hamTutar = hamTutar.Replace(".", "").Replace(",", ".");
            }
            else if (hamTutar.Contains('.'))
            {
                var parcalar = hamTutar.Split('.');
                if (parcalar.Length == 2 && parcalar[1].Length == 3)
                {
                    hamTutar = hamTutar.Replace(".", "");
                }
                else
                {
                    hamTutar = hamTutar.Replace(",", ".");
                }
            }
            else
            {
                hamTutar = hamTutar.Replace(",", ".");
            }

            if (!decimal.TryParse(hamTutar, NumberStyles.Any, CultureInfo.InvariantCulture, out var tutarDegeri) || tutarDegeri <= 0)
            {
                TempData["Hata"] = "Lütfen geçerli bir avans tutarı girin.";
                return RedirectToAction(nameof(Index), new { seciliPersonelId = PersonelId });
            }

            try
            {
                var yeniAvans = new Avanslar
                {
                    PersonelId = PersonelId,
                    Tarih = DateOnly.FromDateTime(Tarih),
                    Tutar = tutarDegeri,
                    Aciklama = string.IsNullOrWhiteSpace(Aciklama) ? null : Aciklama.Trim()
                };

                _context.Avanslars.Add(yeniAvans);
                await _context.SaveChangesAsync();

                TempData["Basari"] = $"{tutarDegeri:N2} ₺ tutarında avans kaydedildi.";
            }
            catch (Exception ex)
            {
                TempData["Hata"] = $"Avans kaydedilemedi: {ex.GetBaseException().Message}";
            }

            return RedirectToAction(nameof(Index), new { seciliPersonelId = PersonelId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            if (!YetkiliMi())
            {
                TempData["Hata"] = "Avans silme yetkiniz bulunmuyor.";
                return RedirectToAction("Index", "Home");
            }

            try
            {
                var kayit = await _context.Avanslars.FindAsync(id);
                if (kayit != null)
                {
                    _context.Avanslars.Remove(kayit);
                    await _context.SaveChangesAsync();
                    TempData["Basari"] = "Avans kaydı silindi.";
                }
            }
            catch (Exception ex)
            {
                TempData["Hata"] = $"Avans silinemedi: {ex.GetBaseException().Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task HazirlaPersoneller(int? seciliPersonelId)
        {
            var personeller = await _context.Personellers
                .OrderBy(p => p.Ad)
                .ThenBy(p => p.Soyad)
                .Select(p => new
                {
                    p.PersonelId,
                    AdSoyad = $"{p.Ad} {p.Soyad}".Trim()
                })
                .ToListAsync();

            ViewBag.Personeller = new SelectList(personeller, "PersonelId", "AdSoyad", seciliPersonelId);
        }
    }
}
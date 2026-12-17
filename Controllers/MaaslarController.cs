using GDTasarim.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GDTasarim.Web.Controllers
{
    public class MaaslarController(GdtasarimDbContext context) : Controller
    {
        private readonly GdtasarimDbContext _context = context;

        private bool YetkiliMi()
        {
            return HesapController.ModülYetkisiVarMi(HttpContext, "Şirket Sahibi", "Muhasebe");
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? seciliPersonelId = null, int? seciliSantiyeId = null)
        {
            if (!YetkiliMi())
            {
                TempData["Hata"] = "Bu sayfaya erişim yetkiniz bulunmuyor.";
                return RedirectToAction("Index", "Home");
            }

            await HazirlaViewBag(seciliPersonelId, seciliSantiyeId);

            var maaslar = await _context.MaasOdemeleris
                .OrderByDescending(m => m.OdemeId)
                .ToListAsync();

            var personeller = await _context.Personellers.ToListAsync();
            ViewBag.PersonelAdSozlugu = personeller.ToDictionary(
                p => p.PersonelId,
                p => $"{p.Ad} {p.Soyad}".Trim()
            );

            return View(maaslar);
        }

        [HttpGet]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MaasHesaplaSp(int personelId, DateTime baslangic, DateTime bitis, string periyot = "Aylik")
        {
            if (!YetkiliMi())
            {
                TempData["Hata"] = "Maaş hesaplama yetkiniz bulunmuyor.";
                return RedirectToAction("Index", "Home");
            }

            if (Request.Method == HttpMethods.Get)
            {
                return RedirectToAction(nameof(Index));
            }

            try
            {
                if (personelId <= 0)
                {
                    TempData["Hata"] = "Lütfen bir personel seçin.";
                    return RedirectToAction(nameof(Index));
                }

                if (bitis < baslangic)
                {
                    TempData["Hata"] = "Bitiş tarihi başlangıç tarihinden küçük olamaz.";
                    return RedirectToAction(nameof(Index), new { seciliPersonelId = personelId });
                }

                await _context.Database.ExecuteSqlInterpolatedAsync(
                    $"EXEC dbo.sp_DonemMaasHesapla @PersonelID={personelId}, @DonemBaslangic={baslangic:yyyy-MM-dd}, @DonemBitis={bitis:yyyy-MM-dd}");

                TempData["Basari"] = $"Dönem maaş hesaplama ({periyot}) işlemi tamamlandı.";
            }
            catch (Exception ex)
            {
                TempData["Hata"] = $"Maaş hesaplama sırasında hata oluştu: {ex.GetBaseException().Message}";
            }

            return RedirectToAction(nameof(Index), new { seciliPersonelId = personelId });
        }

        [HttpGet]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PrimDagitSp(int santiyeId)
        {
            if (!YetkiliMi())
            {
                TempData["Hata"] = "Prim dağıtma yetkiniz bulunmuyor.";
                return RedirectToAction("Index", "Home");
            }

            if (Request.Method == HttpMethods.Get)
            {
                return RedirectToAction(nameof(Index));
            }

            try
            {
                if (santiyeId <= 0)
                {
                    TempData["Hata"] = "Lütfen prim dağıtılacak şantiyeyi seçin.";
                    return RedirectToAction(nameof(Index));
                }

                await _context.Database.ExecuteSqlInterpolatedAsync(
                    $"EXEC dbo.sp_IsSonuPrimDagit @SantiyeID={santiyeId}");

                TempData["Basari"] = "Şantiye iş sonu prim dağıtımı tamamlandı.";
            }
            catch (Exception ex)
            {
                TempData["Hata"] = $"Prim dağıtımı sırasında hata oluştu: {ex.GetBaseException().Message}";
            }

            return RedirectToAction(nameof(Index), new { seciliSantiyeId = santiyeId });
        }

        private async Task HazirlaViewBag(int? seciliPersonelId, int? seciliSantiyeId)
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

            var santiyeler = await _context.Santiyelers
                .OrderByDescending(s => s.SantiyeId)
                .ToListAsync();

            ViewBag.Personeller = new SelectList(personeller, "PersonelId", "AdSoyad", seciliPersonelId);
            ViewBag.Santiyeler = new SelectList(santiyeler, "SantiyeId", "SantiyeAdi", seciliSantiyeId);
        }
    }
}
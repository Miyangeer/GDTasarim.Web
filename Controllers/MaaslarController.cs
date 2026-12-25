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

            var santiyeler = await _context.Santiyelers.ToListAsync();
            ViewBag.SantiyeAdSozlugu = santiyeler.ToDictionary(
                s => s.SantiyeId,
                s => s.SantiyeAdi
            );

            var primler = await _context.IsSonuPrimleris
                .OrderByDescending(p => p.PrimId)
                .ToListAsync();
            ViewBag.IsSonuPrimleri = primler;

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

                if (bitis.Date < baslangic.Date)
                {
                    TempData["Hata"] = "Bitiş tarihi başlangıç tarihinden küçük olamaz.";
                    return RedirectToAction(nameof(Index), new { seciliPersonelId = personelId });
                }

                var baslangicTarih = DateOnly.FromDateTime(baslangic);
                var bitisTarih = DateOnly.FromDateTime(bitis);
                var normalizePeriyot = string.IsNullOrWhiteSpace(periyot) ? "Aylik" : periyot.Trim();

                bool mevcutKayit = await _context.MaasOdemeleris.AnyAsync(m =>
                    m.PersonelId == personelId &&
                    m.DonemBaslangic == baslangicTarih &&
                    m.DonemBitis == bitisTarih &&
                    m.OdemePeriyodu == normalizePeriyot);

                if (mevcutKayit)
                {
                    TempData["Hata"] = "Bu çalışan ve dönem için maaş hesaplaması zaten yapılmış.";
                    return RedirectToAction(nameof(Index), new { seciliPersonelId = personelId });
                }

                await _context.Database.ExecuteSqlInterpolatedAsync(
                    $"EXEC dbo.sp_DonemMaasHesapla @PersonelID={personelId}, @DonemBaslangic={baslangicTarih:yyyy-MM-dd}, @DonemBitis={bitisTarih:yyyy-MM-dd}");

                TempData["Basari"] = $"Dönem maaş hesaplama ({normalizePeriyot}) işlemi tamamlandı.";
            }
            catch (DbUpdateException)
            {
                TempData["Hata"] = "Bu çalışan ve dönem için maaş hesaplaması zaten yapılmış.";
            }
            catch (Exception ex)
            {
                var mesaj = ex.GetBaseException().Message;
                if (mesaj.Contains("UX_MaasOdemeleri_Personel_Donem", StringComparison.OrdinalIgnoreCase) ||
                    mesaj.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase))
                {
                    TempData["Hata"] = "Bu çalışan ve dönem için maaş hesaplaması zaten yapılmış.";
                }
                else
                {
                    TempData["Hata"] = $"Maaş hesaplama sırasında hata oluştu: {mesaj}";
                }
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

                bool primDagitilmisMi = await _context.IsSonuPrimleris
                    .AnyAsync(p => p.SantiyeId == santiyeId);

                if (primDagitilmisMi)
                {
                    TempData["Hata"] = "Bu şantiye için iş sonu prim dağıtımı zaten yapılmış.";
                    return RedirectToAction(nameof(Index), new { seciliSantiyeId = santiyeId });
                }

                await _context.Database.ExecuteSqlInterpolatedAsync(
                    $"EXEC dbo.sp_IsSonuPrimDagit @SantiyeID={santiyeId}");

                TempData["Basari"] = "Şantiye iş sonu prim dağıtımı tamamlandı.";
            }
            catch (DbUpdateException)
            {
                TempData["Hata"] = "Bu şantiye için iş sonu prim dağıtımı zaten yapılmış.";
            }
            catch (Exception ex)
            {
                var mesaj = ex.GetBaseException().Message;
                if (mesaj.Contains("UX_IsSonuPrimleri_Santiye_Personel", StringComparison.OrdinalIgnoreCase) ||
                    mesaj.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase))
                {
                    TempData["Hata"] = "Bu şantiye için iş sonu prim dağıtımı zaten yapılmış.";
                }
                else
                {
                    TempData["Hata"] = $"Prim dağıtımı sırasında hata oluştu: {mesaj}";
                }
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
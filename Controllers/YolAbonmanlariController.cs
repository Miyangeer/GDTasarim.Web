using GDTasarim.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GDTasarim.Web.Controllers
{
    public class YolAbonmanlariController(GdtasarimDbContext context) : Controller
    {
        private readonly GdtasarimDbContext _context = context;

        private bool IkYetkisiVarMi()
        {
            return HesapController.ModülYetkisiVarMi(HttpContext, "İnsan Kaynakları");
        }

        public static string DurumHesapla(int yil, int ay, bool teminEdildiMi)
        {
            if (!teminEdildiMi)
                return "Bekliyor";

            var bugun = DateTime.Today;
            var donemBaslangic = new DateTime(yil, ay, 1);
            var donemBitis = donemBaslangic.AddMonths(1).AddDays(-1);

            if (bugun > donemBitis)
                return "Süresi Bitti";

            if ((donemBitis - bugun).TotalDays <= 5)
                return "Bitmek Üzere";

            return "Temin Edildi";
        }

        private async Task PersonelListesiniYukleAsync(int? seciliPersonelId = null)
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

            ViewBag.Personeller = new SelectList(personeller, "PersonelId", "AdSoyad", seciliPersonelId);
        }

        public async Task<IActionResult> Index()
        {
            if (!IkYetkisiVarMi())
            {
                TempData["Hata"] = "Yol abonmanı ekranına yalnızca Şirket Sahibi ve İnsan Kaynakları erişebilir.";
                return RedirectToAction("Index", "Home");
            }

            await PersonelListesiniYukleAsync();

            var kayitlar = await _context.YolAbonmanlaris
                .Include(y => y.Personel)
                .OrderByDescending(y => y.Yil)
                .ThenByDescending(y => y.Ay)
                .ThenByDescending(y => y.AbonmanId)
                .ToListAsync();

            var durumSozlugu = kayitlar.ToDictionary(
                k => k.AbonmanId,
                k => DurumHesapla(k.Yil, k.Ay, k.TeminEdildiMi)
            );

            ViewBag.DurumSozlugu = durumSozlugu;
            ViewBag.VarsayilanYil = DateTime.Today.Year;
            ViewBag.VarsayilanAy = DateTime.Today.Month;
            ViewBag.VarsayilanTarih = DateTime.Today.ToString("yyyy-MM-dd");

            return View(kayitlar);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(YolAbonmanlari model)
        {
            if (!IkYetkisiVarMi())
            {
                TempData["Hata"] = "Abonman ekleme yetkisi yalnızca Şirket Sahibi ve İnsan Kaynaklarına aittir.";
                return RedirectToAction("Index", "Home");
            }

            if (model.PersonelId <= 0 || string.IsNullOrWhiteSpace(model.AbonmanTipi))
            {
                TempData["Hata"] = "Personel ve abonman tipi zorunludur.";
                return RedirectToAction(nameof(Index));
            }

            model.AbonmanTipi = model.AbonmanTipi.Trim();
            if (model.TeminEdildiMi && model.TeminTarihi == default)
            {
                model.TeminTarihi = DateOnly.FromDateTime(DateTime.Today);
            }

            _context.YolAbonmanlaris.Add(model);
            await _context.SaveChangesAsync();

            TempData["Basari"] = "Yol abonmanı kaydı eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DurumDegistir(int id)
        {
            if (!IkYetkisiVarMi())
            {
                TempData["Hata"] = "Abonman durumu değiştirme yetkisi yalnızca Şirket Sahibi ve İnsan Kaynaklarına aittir.";
                return RedirectToAction("Index", "Home");
            }

            var kayit = await _context.YolAbonmanlaris.FindAsync(id);
            if (kayit != null)
            {
                kayit.TeminEdildiMi = !kayit.TeminEdildiMi;
                if (kayit.TeminEdildiMi && kayit.TeminTarihi == default)
                {
                    kayit.TeminTarihi = DateOnly.FromDateTime(DateTime.Today);
                }

                await _context.SaveChangesAsync();
                TempData["Basari"] = "Abonman temin durumu güncellendi.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IkYetkisiVarMi())
            {
                TempData["Hata"] = "Abonman silme yetkisi yalnızca Şirket Sahibi ve İnsan Kaynaklarına aittir.";
                return RedirectToAction("Index", "Home");
            }

            var kayit = await _context.YolAbonmanlaris.FindAsync(id);
            if (kayit != null)
            {
                _context.YolAbonmanlaris.Remove(kayit);
                await _context.SaveChangesAsync();
                TempData["Basari"] = "Abonman kaydı silindi.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
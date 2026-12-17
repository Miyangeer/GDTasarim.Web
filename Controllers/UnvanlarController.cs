using GDTasarim.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GDTasarim.Web.Controllers
{
    public class UnvanlarController(GdtasarimDbContext context) : Controller
    {
        private readonly GdtasarimDbContext _context = context;

        private bool IkYetkisiVarMi()
        {
            return HesapController.ModülYetkisiVarMi(HttpContext, "İnsan Kaynakları");
        }

        public async Task<IActionResult> Index()
        {
            if (!IkYetkisiVarMi())
            {
                TempData["Hata"] = "Ünvanlar ekranına yalnızca Şirket Sahibi ve İnsan Kaynakları erişebilir.";
                return RedirectToAction("Index", "Home");
            }

            var liste = await _context.Unvanlars
                .OrderByDescending(u => u.AktifMi)
                .ThenBy(u => u.UnvanAdi)
                .ToListAsync();

            return View(liste);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Unvanlar model)
        {
            if (!IkYetkisiVarMi())
            {
                TempData["Hata"] = "Ünvan ekleme yetkisi yalnızca Şirket Sahibi ve İnsan Kaynaklarına aittir.";
                return RedirectToAction("Index", "Home");
            }

            if (string.IsNullOrWhiteSpace(model.UnvanAdi))
            {
                TempData["Hata"] = "Ünvan adı boş bırakılamaz.";
                return RedirectToAction(nameof(Index));
            }

            model.UnvanAdi = model.UnvanAdi.Trim();
            model.AktifMi = true;

            _context.Unvanlars.Add(model);
            await _context.SaveChangesAsync();

            TempData["Basari"] = "Yeni ünvan başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Guncelle(int id, string unvanAdi, decimal varsayilanGunlukYevmiye, decimal saatlikMesaiUcreti)
        {
            if (!IkYetkisiVarMi())
            {
                TempData["Hata"] = "Ünvan güncelleme yetkisi yalnızca Şirket Sahibi ve İnsan Kaynaklarına aittir.";
                return RedirectToAction("Index", "Home");
            }

            if (string.IsNullOrWhiteSpace(unvanAdi))
            {
                TempData["Hata"] = "Ünvan adı boş bırakılamaz.";
                return RedirectToAction(nameof(Index));
            }

            var unvan = await _context.Unvanlars.FindAsync(id);
            if (unvan == null)
            {
                TempData["Hata"] = "Ünvan kaydı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            unvan.UnvanAdi = unvanAdi.Trim();
            unvan.VarsayilanGunlukYevmiye = varsayilanGunlukYevmiye;
            unvan.SaatlikMesaiUcreti = saatlikMesaiUcreti;

            await _context.SaveChangesAsync();
            TempData["Basari"] = $"{unvan.UnvanAdi} ünvanı güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DurumDegistir(int id)
        {
            if (!IkYetkisiVarMi())
            {
                TempData["Hata"] = "Ünvan durumu değiştirme yetkisi yalnızca Şirket Sahibi ve İnsan Kaynaklarına aittir.";
                return RedirectToAction("Index", "Home");
            }

            var unvan = await _context.Unvanlars.FindAsync(id);
            if (unvan != null)
            {
                unvan.AktifMi = !unvan.AktifMi;
                await _context.SaveChangesAsync();
                TempData["Basari"] = $"{unvan.UnvanAdi} durumu {(unvan.AktifMi ? "Aktif" : "Pasif")} yapıldı.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IkYetkisiVarMi())
            {
                TempData["Hata"] = "Ünvan silme yetkisi yalnızca Şirket Sahibi ve İnsan Kaynaklarına aittir.";
                return RedirectToAction("Index", "Home");
            }

            var unvan = await _context.Unvanlars.FindAsync(id);
            if (unvan != null)
            {
                try
                {
                    _context.Unvanlars.Remove(unvan);
                    await _context.SaveChangesAsync();
                    TempData["Basari"] = "Ünvan silindi.";
                }
                catch
                {
                    TempData["Hata"] = "Bu ünvana bağlı personel bulunduğu için silinemedi.";
                }
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
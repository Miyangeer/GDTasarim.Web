using GDTasarim.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GDTasarim.Web.Controllers
{
    public class PersonellerController(GdtasarimDbContext context) : Controller
    {
        private readonly GdtasarimDbContext _context = context;

        private bool YetkiliMi()
        {
            return HesapController.ModülYetkisiVarMi(HttpContext, "Şirket Sahibi", "İnsan Kaynakları");
        }

        private async Task HazirlaUnvanlar(int? seciliUnvanId = null)
        {
            var unvanlar = await _context.Unvanlars
                .OrderBy(u => u.UnvanAdi)
                .ToListAsync();

            ViewBag.Unvanlar = new SelectList(unvanlar, "UnvanId", "UnvanAdi", seciliUnvanId);
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? arama = null, bool? sadeceAktif = null)
        {
            if (!YetkiliMi())
            {
                TempData["Hata"] = "Personel ekranına yalnızca Şirket Sahibi ve İnsan Kaynakları erişebilir.";
                return RedirectToAction("Index", "Home");
            }

            await HazirlaUnvanlar();

            var sorgu = _context.Personellers
                .Include(p => p.Unvan)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(arama))
            {
                var k = arama.Trim();
                sorgu = sorgu.Where(p =>
                    p.Ad.Contains(k) ||
                    p.Soyad.Contains(k) ||
                    p.KimlikNo.Contains(k) ||
                    (p.Telefon != null && p.Telefon.Contains(k)));
            }

            if (sadeceAktif.HasValue)
            {
                sorgu = sorgu.Where(p => p.AktifMi == sadeceAktif.Value);
            }

            ViewBag.Arama = arama;
            ViewBag.SadeceAktif = sadeceAktif;

            var liste = await sorgu
                .OrderByDescending(p => p.AktifMi)
                .ThenBy(p => p.Ad)
                .ThenBy(p => p.Soyad)
                .ToListAsync();

            return View(liste);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            string Ad,
            string Soyad,
            string KimlikTuru,
            string KimlikNo,
            string Uyruk,
            string? Telefon,
            string? KanGrubu,
            string? SaglikDurumu,
            string? KullandigiIlaclar,
            string? Adres,
            string? SigortaBilgisi,
            string? SonIzinBilgisi,
            int UnvanId,
            string? PozisyonDetay,
            decimal? GunlukYevmiye,
            decimal? SaatlikMesaiUcreti,
            DateOnly IseGirisTarihi,
            int? Yil,
            int? Ay,
            string? OdemePeriyodu)
        {
            if (!YetkiliMi())
            {
                TempData["Hata"] = "Personel ekleme yetkisi yalnızca Şirket Sahibi ve İnsan Kaynaklarına aittir.";
                return RedirectToAction("Index", "Home");
            }

            var unvan = await _context.Unvanlars.FindAsync(UnvanId);
            if (unvan == null)
            {
                TempData["Hata"] = "Lütfen geçerli bir ünvan seçin.";
                return RedirectToAction(nameof(Index));
            }

            var yevmiye = GunlukYevmiye is > 0 ? GunlukYevmiye.Value : unvan.VarsayilanGunlukYevmiye;
            var mesai = SaatlikMesaiUcreti is > 0 ? SaatlikMesaiUcreti.Value : unvan.SaatlikMesaiUcreti;

            try
            {
                var yeniPersonel = new Personeller
                {
                    Ad = Ad.Trim(),
                    Soyad = Soyad.Trim(),
                    KimlikTuru = string.IsNullOrWhiteSpace(KimlikTuru) ? "TC" : KimlikTuru.Trim(),
                    KimlikNo = KimlikNo.Trim(),
                    Uyruk = string.IsNullOrWhiteSpace(Uyruk) ? "TC" : Uyruk.Trim(),
                    Telefon = string.IsNullOrWhiteSpace(Telefon) ? null : Telefon.Trim(),
                    KanGrubu = string.IsNullOrWhiteSpace(KanGrubu) ? null : KanGrubu.Trim(),
                    SaglikDurumu = string.IsNullOrWhiteSpace(SaglikDurumu) ? null : SaglikDurumu.Trim(),
                    KullandigiIlaclar = string.IsNullOrWhiteSpace(KullandigiIlaclar) ? null : KullandigiIlaclar.Trim(),
                    Adres = string.IsNullOrWhiteSpace(Adres) ? null : Adres.Trim(),
                    SigortaBilgisi = string.IsNullOrWhiteSpace(SigortaBilgisi) ? null : SigortaBilgisi.Trim(),
                    SonIzinBilgisi = string.IsNullOrWhiteSpace(SonIzinBilgisi) ? null : SonIzinBilgisi.Trim(),
                    UnvanId = UnvanId,
                    PozisyonDetay = string.IsNullOrWhiteSpace(PozisyonDetay) ? null : PozisyonDetay.Trim(),
                    GunlukYevmiye = yevmiye,
                    SaatlikMesaiUcreti = mesai,
                    IseGirisTarihi = IseGirisTarihi,
                    AktifMi = true,
                    OlusturmaTarihi = DateTime.Now
                };

                _context.Personellers.Add(yeniPersonel);
                await _context.SaveChangesAsync();

                if (!string.IsNullOrWhiteSpace(OdemePeriyodu))
                {
                    byte ayDegeri = (byte)(Ay is >= 1 and <= 12 ? Ay.Value : DateTime.Today.Month);
                    var tercih = new PersonelOdemeTercihleri
                    {
                        PersonelId = yeniPersonel.PersonelId,
                        Yil = Yil is > 0 ? Yil.Value : DateTime.Today.Year,
                        Ay = ayDegeri,
                        OdemePeriyodu = OdemePeriyodu.Trim()
                    };
                    _context.PersonelOdemeTercihleris.Add(tercih);
                    await _context.SaveChangesAsync();
                }

                TempData["Basari"] = $"{yeniPersonel.Ad} {yeniPersonel.Soyad} sisteme eklendi.";
                return RedirectToAction(nameof(Detay), new { id = yeniPersonel.PersonelId });
            }
            catch (Exception ex)
            {
                TempData["Hata"] = $"Personel eklenemedi: {ex.GetBaseException().Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (!YetkiliMi())
            {
                TempData["Hata"] = "Personel silme yetkisi yalnızca Şirket Sahibi ve İnsan Kaynaklarına aittir.";
                return RedirectToAction("Index", "Home");
            }

            try
            {
                var personel = await _context.Personellers.FindAsync(id);
                if (personel != null)
                {
                    _context.Personellers.Remove(personel);
                    await _context.SaveChangesAsync();
                    TempData["Basari"] = "Personel kaydı silindi.";
                }
            }
            catch (Exception ex)
            {
                TempData["Hata"] = $"Personel silinemedi: {ex.GetBaseException().Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Detay(int id)
        {
            if (!YetkiliMi())
            {
                TempData["Hata"] = "Personel detay ekranına yalnızca Şirket Sahibi ve İnsan Kaynakları erişebilir.";
                return RedirectToAction("Index", "Home");
            }

            var personel = await _context.Personellers
                .Include(p => p.Unvan)
                .Include(p => p.Puantajlars)
                .Include(p => p.Avanslars)
                .Include(p => p.MaasOdemeleris)
                .Include(p => p.IsSonuPrimleris)
                .FirstOrDefaultAsync(p => p.PersonelId == id);

            if (personel == null)
            {
                TempData["Hata"] = "Personel kaydı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            var bugun = DateOnly.FromDateTime(DateTime.Today);
            var birHaftaOnce = bugun.AddDays(-7);
            var birAyOnce = bugun.AddMonths(-1);
            var birYilOnce = bugun.AddYears(-1);

            var tumPuantajlar = personel.Puantajlars
                .OrderByDescending(x => x.Tarih)
                .ToList();

            var izinKayitlari = tumPuantajlar
                .Where(x => !string.IsNullOrWhiteSpace(x.CalismaDurumu) &&
                            x.CalismaDurumu.Contains("izin", StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(x => x.Tarih)
                .ToList();

            ViewBag.HaftalikPuantajSayisi = tumPuantajlar.Count(x => x.Tarih >= birHaftaOnce);
            ViewBag.HaftalikFazlaMesai = tumPuantajlar.Where(x => x.Tarih >= birHaftaOnce).Sum(x => x.FazlaMesaiSaati);

            ViewBag.AylikPuantajSayisi = tumPuantajlar.Count(x => x.Tarih >= birAyOnce);
            ViewBag.AylikFazlaMesai = tumPuantajlar.Where(x => x.Tarih >= birAyOnce).Sum(x => x.FazlaMesaiSaati);

            ViewBag.YillikPuantajSayisi = tumPuantajlar.Count(x => x.Tarih >= birYilOnce);
            ViewBag.YillikFazlaMesai = tumPuantajlar.Where(x => x.Tarih >= birYilOnce).Sum(x => x.FazlaMesaiSaati);

            ViewBag.IzinKayitlari = izinKayitlari;
            ViewBag.ToplamAvans = personel.Avanslars.Sum(x => x.Tutar);
            ViewBag.ToplamPrim = personel.IsSonuPrimleris.Sum(x => x.PrimTutari);
            ViewBag.SonPuantajlar = tumPuantajlar.Take(30).ToList();
            ViewBag.AvansListesi = personel.Avanslars.OrderByDescending(x => x.Tarih).ToList();
            ViewBag.PrimListesi = personel.IsSonuPrimleris.OrderByDescending(x => x.PrimId).ToList();

            return View(personel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BilgileriGuncelle(
            int PersonelId,
            string? Telefon,
            string? KanGrubu,
            string? SaglikDurumu,
            string? KullandigiIlaclar,
            string? Adres,
            string? SigortaBilgisi,
            string? SonIzinBilgisi,
            string? PozisyonDetay,
            decimal GunlukYevmiye,
            decimal SaatlikMesaiUcreti,
            bool AktifMi)
        {
            if (!YetkiliMi())
            {
                TempData["Hata"] = "Personel güncelleme yetkisi yalnızca Şirket Sahibi ve İnsan Kaynaklarına aittir.";
                return RedirectToAction("Index", "Home");
            }

            var personel = await _context.Personellers.FindAsync(PersonelId);
            if (personel == null)
            {
                TempData["Hata"] = "Personel bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            personel.Telefon = string.IsNullOrWhiteSpace(Telefon) ? null : Telefon.Trim();
            personel.KanGrubu = string.IsNullOrWhiteSpace(KanGrubu) ? null : KanGrubu.Trim();
            personel.SaglikDurumu = string.IsNullOrWhiteSpace(SaglikDurumu) ? null : SaglikDurumu.Trim();
            personel.KullandigiIlaclar = string.IsNullOrWhiteSpace(KullandigiIlaclar) ? null : KullandigiIlaclar.Trim();
            personel.Adres = string.IsNullOrWhiteSpace(Adres) ? null : Adres.Trim();
            personel.SigortaBilgisi = string.IsNullOrWhiteSpace(SigortaBilgisi) ? null : SigortaBilgisi.Trim();
            personel.SonIzinBilgisi = string.IsNullOrWhiteSpace(SonIzinBilgisi) ? null : SonIzinBilgisi.Trim();
            personel.PozisyonDetay = string.IsNullOrWhiteSpace(PozisyonDetay) ? null : PozisyonDetay.Trim();
            personel.GunlukYevmiye = GunlukYevmiye;
            personel.SaatlikMesaiUcreti = SaatlikMesaiUcreti;
            personel.AktifMi = AktifMi;

            await _context.SaveChangesAsync();
            TempData["Basari"] = "Personel özlük, sağlık ve iletişim bilgileri güncellendi.";
            return RedirectToAction(nameof(Detay), new { id = PersonelId });
        }
    }
}
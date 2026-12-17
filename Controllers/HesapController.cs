using GDTasarim.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GDTasarim.Web.Controllers
{
    public class HesapController(GdtasarimDbContext context) : Controller
    {
        private readonly GdtasarimDbContext _context = context;

        public static readonly string[] TumRoller =
        [
            "Şirket Sahibi",
            "İnsan Kaynakları",
            "Muhasebe"
        ];

        private static readonly HashSet<int> PasifKullaniciIdleri = [];

        public static bool KullaniciAktifMi(int userId) => !PasifKullaniciIdleri.Contains(userId);

        public static bool PatronMu(HttpContext ctx)
        {
            var userId = ctx.Session.GetInt32("UserId");
            var rol = ctx.Session.GetString("UserRole");
            return userId != null && KullaniciAktifMi(userId.Value) && rol == "Şirket Sahibi";
        }

        public static bool ModülYetkisiVarMi(HttpContext ctx, params string[] izinliRoller)
        {
            var userId = ctx.Session.GetInt32("UserId");
            var rol = ctx.Session.GetString("UserRole");
            if (userId == null || !KullaniciAktifMi(userId.Value) || string.IsNullOrWhiteSpace(rol))
                return false;

            if (rol == "Şirket Sahibi")
                return true;

            return izinliRoller.Contains(rol);
        }

        [HttpGet]
        public IActionResult Giris()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var rol = HttpContext.Session.GetString("UserRole");
            if (userId != null && KullaniciAktifMi(userId.Value) && !string.IsNullOrWhiteSpace(rol) && TumRoller.Contains(rol))
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Giris(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                TempData["Hata"] = "E-posta ve şifre boş bırakılamaz.";
                return View();
            }

            var kullanici = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email.Trim() && u.Password == password);

            if (kullanici == null)
            {
                TempData["Hata"] = "E-posta veya şifre hatalı.";
                return View();
            }

            if (PasifKullaniciIdleri.Contains(kullanici.UserId))
            {
                TempData["Hata"] = "Bu kullanıcının sistem yetkisi devre dışı bırakılmıştır.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(kullanici.UserRole) || !TumRoller.Contains(kullanici.UserRole))
            {
                TempData["Hata"] = "Bu sisteme yalnızca yetkili kullanıcılar girebilir.";
                return View();
            }

            HttpContext.Session.SetInt32("UserId", kullanici.UserId);
            HttpContext.Session.SetString("FullName", kullanici.FullName);
            HttpContext.Session.SetString("UserRole", kullanici.UserRole);

            TempData["Basari"] = $"Hoş geldin {kullanici.FullName}.";
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult SifreDegistir()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || !KullaniciAktifMi(userId.Value))
            {
                TempData["Hata"] = "Şifre değiştirmek için önce giriş yapmalısınız.";
                return RedirectToAction(nameof(Giris));
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SifreDegistir(string mevcutSifre, string yeniSifre, string yeniSifreTekrar)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || !KullaniciAktifMi(userId.Value))
            {
                TempData["Hata"] = "Şifre değiştirmek için önce giriş yapmalısınız.";
                return RedirectToAction(nameof(Giris));
            }

            if (string.IsNullOrWhiteSpace(mevcutSifre) || string.IsNullOrWhiteSpace(yeniSifre) || string.IsNullOrWhiteSpace(yeniSifreTekrar))
            {
                TempData["Hata"] = "Tüm şifre alanlarını doldurmalısınız.";
                return View();
            }

            if (yeniSifre.Length < 6)
            {
                TempData["Hata"] = "Yeni şifre en az 6 karakter olmalıdır.";
                return View();
            }

            if (yeniSifre != yeniSifreTekrar)
            {
                TempData["Hata"] = "Yeni şifre ile tekrarı uyuşmuyor.";
                return View();
            }

            var kullanici = await _context.Users.FindAsync(userId.Value);
            if (kullanici == null)
            {
                TempData["Hata"] = "Kullanıcı kaydı bulunamadı.";
                return RedirectToAction(nameof(Giris));
            }

            if (kullanici.Password != mevcutSifre)
            {
                TempData["Hata"] = "Mevcut şifreniz hatalı.";
                return View();
            }

            if (kullanici.Password == yeniSifre)
            {
                TempData["Hata"] = "Yeni şifre mevcut şifrenizle aynı olamaz.";
                return View();
            }

            kullanici.Password = yeniSifre;
            await _context.SaveChangesAsync();

            TempData["Basari"] = "Şifreniz başarıyla güncellendi.";
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> KullaniciYonetimi()
        {
            bool hicKullaniciYok = !await _context.Users.AnyAsync();
            if (!PatronMu(HttpContext) && !hicKullaniciYok)
            {
                TempData["Hata"] = "Yetkili kullanıcı yönetimi yalnızca Şirket Sahibine aittir.";
                return RedirectToAction("Index", "Home");
            }

            var kullanicilar = await _context.Users
                .OrderBy(u => u.UserId)
                .ToListAsync();

            ViewBag.Roller = TumRoller;
            ViewBag.IlkKurulumMu = hicKullaniciYok;
            ViewBag.PasifIdler = PasifKullaniciIdleri;

            var tamYol = System.IO.Path.Combine(Directory.GetCurrentDirectory(), "Views", "Hesap", "KullaniciYonetimi.cshtml");
            if (System.IO.File.Exists(tamYol))
                return View("~/Views/Hesap/KullaniciYonetimi.cshtml", kullanicilar);

            var oHarfliYol = System.IO.Path.Combine(Directory.GetCurrentDirectory(), "Views", "Hesap", "KullaniciYönetimi.cshtml");
            if (System.IO.File.Exists(oHarfliYol))
                return View("~/Views/Hesap/KullaniciYönetimi.cshtml", kullanicilar);

            return View(kullanicilar);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KullaniciEkle(string FullName, string Email, string Password, string UserRole)
        {
            ModelState.Clear();

            bool hicKullaniciYok = !await _context.Users.AnyAsync();
            if (!PatronMu(HttpContext) && !hicKullaniciYok)
            {
                TempData["Hata"] = "Yeni kullanıcı ekleme yetkisi yalnızca Şirket Sahibine aittir.";
                return RedirectToAction(nameof(Giris));
            }

            if (string.IsNullOrWhiteSpace(FullName) ||
                string.IsNullOrWhiteSpace(Email) ||
                string.IsNullOrWhiteSpace(Password) ||
                string.IsNullOrWhiteSpace(UserRole))
            {
                TempData["Hata"] = "Ad soyad, e-posta, şifre ve rol zorunludur.";
                return RedirectToAction(nameof(KullaniciYonetimi));
            }

            if (!TumRoller.Contains(UserRole))
            {
                TempData["Hata"] = "Geçersiz rol seçimi.";
                return RedirectToAction(nameof(KullaniciYonetimi));
            }

            var temizMail = Email.Trim();
            var mailVarMi = await _context.Users.AnyAsync(u => u.Email == temizMail);
            if (mailVarMi)
            {
                TempData["Hata"] = "Bu e-posta adresi zaten kayıtlı.";
                return RedirectToAction(nameof(KullaniciYonetimi));
            }

            var yeniKullanici = new User
            {
                FullName = FullName.Trim(),
                Email = temizMail,
                Password = Password,
                UserRole = UserRole,
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(yeniKullanici);
            await _context.SaveChangesAsync();

            TempData["Basari"] = $"{yeniKullanici.FullName} yetkili hesabı eklendi.";
            return hicKullaniciYok ? RedirectToAction(nameof(Giris)) : RedirectToAction(nameof(KullaniciYonetimi));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SifreSifirla(int id, string yeniSifre)
        {
            if (!PatronMu(HttpContext))
            {
                TempData["Hata"] = "Kullanıcı şifresi sıfırlama yetkisi yalnızca Şirket Sahibine aittir.";
                return RedirectToAction("Index", "Home");
            }

            if (string.IsNullOrWhiteSpace(yeniSifre) || yeniSifre.Length < 6)
            {
                TempData["Hata"] = "Yeni şifre en az 6 karakter olmalıdır.";
                return RedirectToAction(nameof(KullaniciYonetimi));
            }

            var kullanici = await _context.Users.FindAsync(id);
            if (kullanici == null)
            {
                TempData["Hata"] = "Kullanıcı bulunamadı.";
                return RedirectToAction(nameof(KullaniciYonetimi));
            }

            kullanici.Password = yeniSifre;
            await _context.SaveChangesAsync();

            TempData["Basari"] = $"{kullanici.FullName} kullanıcısının şifresi güncellendi.";
            return RedirectToAction(nameof(KullaniciYonetimi));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult YetkiDurumDegistir(int id)
        {
            if (!PatronMu(HttpContext))
            {
                TempData["Hata"] = "Kullanıcı yetkisini değiştirme yetkisi yalnızca Şirket Sahibine aittir.";
                return RedirectToAction("Index", "Home");
            }

            var aktifKullaniciId = HttpContext.Session.GetInt32("UserId");
            if (aktifKullaniciId == id)
            {
                TempData["Hata"] = "Kendi oturumunuzu buradan devre dışı bırakamazsınız.";
                return RedirectToAction(nameof(KullaniciYonetimi));
            }

            if (!PasifKullaniciIdleri.Remove(id))
            {
                PasifKullaniciIdleri.Add(id);
                TempData["Basari"] = "Kullanıcının sistem yetkisi devre dışı bırakıldı.";
            }
            else
            {
                TempData["Basari"] = "Kullanıcının sistem yetkisi yeniden aktif edildi.";
            }

            return RedirectToAction(nameof(KullaniciYonetimi));
        }

        public IActionResult Cikis()
        {
            HttpContext.Session.Clear();
            TempData["Basari"] = "Çıkış yapıldı.";
            return RedirectToAction(nameof(Giris));
        }
    }
}
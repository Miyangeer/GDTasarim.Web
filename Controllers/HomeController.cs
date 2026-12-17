using GDTasarim.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GDTasarim.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly GdtasarimDbContext _context;

        public HomeController(GdtasarimDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Giris", "Hesap");
            }

            ViewBag.PersonelSayisi = await _context.Personellers.CountAsync(p => p.AktifMi);
            ViewBag.SantiyeSayisi = await _context.Santiyelers.CountAsync();
            ViewBag.TamamlananSantiyeSayisi = await _context.Santiyelers.CountAsync(s => s.Durum == "Tamamlandi");
            ViewBag.ToplamAvans = await _context.Avanslars.SumAsync(a => (decimal?)a.Tutar) ?? 0m;

            var santiyeler = await _context.VwSantiyePrimVeMaliyets.ToListAsync();
            ViewBag.Santiyeler = santiyeler;

            return View();
        }
    }
}
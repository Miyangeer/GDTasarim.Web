using System;
using System.Collections.Generic;

namespace GDTasarim.Web.Models;

public partial class VwPersonelGuncelDurum
{
    public int PersonelId { get; set; }

    public string AdSoyad { get; set; } = null!;

    public string KimlikTuru { get; set; } = null!;

    public string KimlikNo { get; set; } = null!;

    public string Uyruk { get; set; } = null!;

    public string UnvanAdi { get; set; } = null!;

    public string? PozisyonDetay { get; set; }

    public DateOnly IseGirisTarihi { get; set; }

    public string? KidemSuresi { get; set; }

    public decimal GunlukYevmiye { get; set; }

    public decimal SaatlikMesaiUcreti { get; set; }

    public string BuAyOdemeTercihi { get; set; } = null!;

    public string YolAbonmani { get; set; } = null!;

    public decimal YolAbonmanTutari { get; set; }

    public bool YolTeminEdildiMi { get; set; }

    public bool AktifMi { get; set; }
}

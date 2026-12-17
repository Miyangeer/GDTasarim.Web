using System;
using System.Collections.Generic;

namespace GDTasarim.Web.Models;

public partial class Puantajlar
{
    public int PuantajId { get; set; }

    public int PersonelId { get; set; }

    public int SantiyeId { get; set; }

    public DateOnly Tarih { get; set; }

    public string CalismaDurumu { get; set; } = null!;

    public decimal FazlaMesaiSaati { get; set; }

    public bool YemekVerildiMi { get; set; }

    public decimal GunlukYemekUcreti { get; set; }

    public string? Aciklama { get; set; }

    public virtual Personeller Personel { get; set; } = null!;

    public virtual Santiyeler Santiye { get; set; } = null!;
}

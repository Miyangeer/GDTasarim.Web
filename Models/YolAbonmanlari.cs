using System;
using System.Collections.Generic;

namespace GDTasarim.Web.Models;

public partial class YolAbonmanlari
{
    public int AbonmanId { get; set; }

    public int PersonelId { get; set; }

    public int Yil { get; set; }

    public byte Ay { get; set; }

    public string AbonmanTipi { get; set; } = null!;

    public decimal Tutar { get; set; }

    public bool TeminEdildiMi { get; set; }

    public DateOnly TeminTarihi { get; set; }

    public virtual Personeller Personel { get; set; } = null!;
}

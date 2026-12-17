using System;
using System.Collections.Generic;

namespace GDTasarim.Web.Models;

public partial class MaasOdemeleri
{
    public int OdemeId { get; set; }

    public int PersonelId { get; set; }

    public DateOnly DonemBaslangic { get; set; }

    public DateOnly DonemBitis { get; set; }

    public string OdemePeriyodu { get; set; } = null!;

    public decimal YevmiyeToplami { get; set; }

    public decimal MesaiToplami { get; set; }

    public decimal YemekToplami { get; set; }

    public decimal PrimToplami { get; set; }

    public decimal KesilenAvansToplami { get; set; }

    public decimal NetOdenecekTutar { get; set; }

    public bool OdendiMi { get; set; }

    public DateOnly? OdemeTarihi { get; set; }

    public DateTime OlusturmaTarihi { get; set; }

    public virtual Personeller Personel { get; set; } = null!;
}

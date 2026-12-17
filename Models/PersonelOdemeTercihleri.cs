using System;
using System.Collections.Generic;

namespace GDTasarim.Web.Models;

public partial class PersonelOdemeTercihleri
{
    public int TercihId { get; set; }

    public int PersonelId { get; set; }

    public int Yil { get; set; }

    public byte Ay { get; set; }

    public string OdemePeriyodu { get; set; } = null!;

    public DateTime GuncellemeTarihi { get; set; }

    public virtual Personeller Personel { get; set; } = null!;
}

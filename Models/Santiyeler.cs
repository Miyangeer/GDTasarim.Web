using System;
using System.Collections.Generic;

namespace GDTasarim.Web.Models;

public partial class Santiyeler
{
    public int SantiyeId { get; set; }

    public string SantiyeAdi { get; set; } = null!;

    public string Konum { get; set; } = null!;

    public string? SantiyeSefi { get; set; }

    public DateOnly BaslangicTarihi { get; set; }

    public DateOnly? BitisTarihi { get; set; }

    public string Durum { get; set; } = null!;

    public decimal ToplamProjeKari { get; set; }

    public decimal PrimDagitimOrani { get; set; }

    public bool PrimDagitildiMi { get; set; }

    public virtual ICollection<IsSonuPrimleri> IsSonuPrimleris { get; set; } = new List<IsSonuPrimleri>();

    public virtual ICollection<Puantajlar> Puantajlars { get; set; } = new List<Puantajlar>();
}

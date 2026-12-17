using System;
using System.Collections.Generic;

namespace GDTasarim.Web.Models;

public partial class VwSantiyePrimVeMaliyet
{
    public int SantiyeId { get; set; }

    public string SantiyeAdi { get; set; } = null!;

    public string Konum { get; set; } = null!;

    public string Durum { get; set; } = null!;

    public DateOnly BaslangicTarihi { get; set; }

    public DateOnly? BitisTarihi { get; set; }

    public decimal ToplamProjeKari { get; set; }

    public decimal PrimDagitimOrani { get; set; }

    public decimal? PrimHavuzu { get; set; }

    public bool PrimDagitildiMi { get; set; }

    public int? CalisanPersonelSayisi { get; set; }

    public decimal ToplamCalismaGunu { get; set; }

    public decimal TahminiIscilikMaliyeti { get; set; }
}

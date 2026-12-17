using System;
using System.Collections.Generic;

namespace GDTasarim.Web.Models;

public partial class Avanslar
{
    public int AvansId { get; set; }

    public int PersonelId { get; set; }

    public DateOnly Tarih { get; set; }

    public decimal Tutar { get; set; }

    public string? Aciklama { get; set; }

    public virtual Personeller Personel { get; set; } = null!;
}

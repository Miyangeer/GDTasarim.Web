using System;
using System.Collections.Generic;

namespace GDTasarim.Web.Models;

public partial class SistemLoglari
{
    public int LogId { get; set; }

    public string TabloAdi { get; set; } = null!;

    public string IslemTipi { get; set; } = null!;

    public string? KayitId { get; set; }

    public string Aciklama { get; set; } = null!;

    public DateTime IslemTarihi { get; set; }
}

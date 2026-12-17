using System;
using System.Collections.Generic;

namespace GDTasarim.Web.Models;

public partial class IsSonuPrimleri
{
    public int PrimId { get; set; }

    public int SantiyeId { get; set; }

    public int PersonelId { get; set; }

    public decimal CalisilanGunEsdegeri { get; set; }

    public decimal PrimTutari { get; set; }

    public bool OdendiMi { get; set; }

    public DateTime OlusturmaTarihi { get; set; }

    public virtual Personeller Personel { get; set; } = null!;

    public virtual Santiyeler Santiye { get; set; } = null!;
}

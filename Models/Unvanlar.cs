using System;
using System.Collections.Generic;

namespace GDTasarim.Web.Models;

public partial class Unvanlar
{
    public int UnvanId { get; set; }

    public string UnvanAdi { get; set; } = null!;

    public decimal VarsayilanGunlukYevmiye { get; set; }

    public decimal SaatlikMesaiUcreti { get; set; }

    public bool AktifMi { get; set; }

    public virtual ICollection<Personeller> Personellers { get; set; } = new List<Personeller>();
}

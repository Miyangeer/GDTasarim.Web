using System;
using System.Collections.Generic;

namespace GDTasarim.Web.Models;

public partial class Personeller
{
    public int PersonelId { get; set; }

    public string Ad { get; set; } = null!;

    public string Soyad { get; set; } = null!;

    public string KimlikTuru { get; set; } = null!;

    public string KimlikNo { get; set; } = null!;

    public string Uyruk { get; set; } = null!;

    public string? Telefon { get; set; }

    public string? KanGrubu { get; set; }

    public string? SaglikDurumu { get; set; }

    public string? KullandigiIlaclar { get; set; }

    public string? Adres { get; set; }

    public string? SigortaBilgisi { get; set; }

    public string? SonIzinBilgisi { get; set; }

    public int UnvanId { get; set; }

    public string? PozisyonDetay { get; set; }

    public DateOnly IseGirisTarihi { get; set; }

    public DateOnly? IstenCikisTarihi { get; set; }

    public decimal GunlukYevmiye { get; set; }

    public decimal SaatlikMesaiUcreti { get; set; }

    public bool AktifMi { get; set; }

    public DateTime OlusturmaTarihi { get; set; }

    public virtual ICollection<Avanslar> Avanslars { get; set; } = new List<Avanslar>();

    public virtual ICollection<IsSonuPrimleri> IsSonuPrimleris { get; set; } = new List<IsSonuPrimleri>();

    public virtual ICollection<MaasOdemeleri> MaasOdemeleris { get; set; } = new List<MaasOdemeleri>();

    public virtual ICollection<PersonelOdemeTercihleri> PersonelOdemeTercihleris { get; set; } = new List<PersonelOdemeTercihleri>();

    public virtual ICollection<Puantajlar> Puantajlars { get; set; } = new List<Puantajlar>();

    public virtual Unvanlar Unvan { get; set; } = null!;

    public virtual ICollection<YolAbonmanlari> YolAbonmanlaris { get; set; } = new List<YolAbonmanlari>();
}
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace GDTasarim.Web.Models;

public partial class GdtasarimDbContext : DbContext
{
    public GdtasarimDbContext(DbContextOptions<GdtasarimDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Avanslar> Avanslars { get; set; }

    public virtual DbSet<IsSonuPrimleri> IsSonuPrimleris { get; set; }

    public virtual DbSet<MaasOdemeleri> MaasOdemeleris { get; set; }

    public virtual DbSet<PersonelOdemeTercihleri> PersonelOdemeTercihleris { get; set; }

    public virtual DbSet<Personeller> Personellers { get; set; }

    public virtual DbSet<Puantajlar> Puantajlars { get; set; }

    public virtual DbSet<Santiyeler> Santiyelers { get; set; }

    public virtual DbSet<SistemLoglari> SistemLoglaris { get; set; }

    public virtual DbSet<Unvanlar> Unvanlars { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<VwPersonelGuncelDurum> VwPersonelGuncelDurums { get; set; }

    public virtual DbSet<VwSantiyePrimVeMaliyet> VwSantiyePrimVeMaliyets { get; set; }

    public virtual DbSet<YolAbonmanlari> YolAbonmanlaris { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Avanslar>(entity =>
        {
            entity.HasKey(e => e.AvansId).HasName("PK__Avanslar__60CB1686E14AC993");

            entity.ToTable("Avanslar", tb => tb.HasTrigger("trg_AvansYariMaasKontrol"));

            entity.HasIndex(e => new { e.PersonelId, e.Tarih }, "IX_Avanslar_Personel_Tarih");

            entity.Property(e => e.AvansId).HasColumnName("AvansID");
            entity.Property(e => e.Aciklama).HasMaxLength(250);
            entity.Property(e => e.PersonelId).HasColumnName("PersonelID");
            entity.Property(e => e.Tarih).HasDefaultValueSql("(CONVERT([date],sysdatetime()))");
            entity.Property(e => e.Tutar).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Personel).WithMany(p => p.Avanslars)
                .HasForeignKey(d => d.PersonelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Avanslar__Person__7F2BE32F");
        });

        modelBuilder.Entity<IsSonuPrimleri>(entity =>
        {
            entity.HasKey(e => e.PrimId).HasName("PK__IsSonuPr__E3E2401ABB1D11C2");

            entity.ToTable("IsSonuPrimleri");

            entity.HasIndex(e => new { e.SantiyeId, e.PersonelId }, "UQ_IsSonuPrim_Santiye_Personel").IsUnique();

            entity.Property(e => e.PrimId).HasColumnName("PrimID");
            entity.Property(e => e.CalisilanGunEsdegeri).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.OlusturmaTarihi).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.PersonelId).HasColumnName("PersonelID");
            entity.Property(e => e.PrimTutari).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SantiyeId).HasColumnName("SantiyeID");

            entity.HasOne(d => d.Personel).WithMany(p => p.IsSonuPrimleris)
                .HasForeignKey(d => d.PersonelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__IsSonuPri__Perso__05D8E0BE");

            entity.HasOne(d => d.Santiye).WithMany(p => p.IsSonuPrimleris)
                .HasForeignKey(d => d.SantiyeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__IsSonuPri__Santi__04E4BC85");
        });

        modelBuilder.Entity<MaasOdemeleri>(entity =>
        {
            entity.HasKey(e => e.OdemeId).HasName("PK__MaasOdem__B11B66ADA9A101AF");

            entity.ToTable("MaasOdemeleri");

            entity.Property(e => e.OdemeId).HasColumnName("OdemeID");
            entity.Property(e => e.KesilenAvansToplami).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MesaiToplami).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.NetOdenecekTutar).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.OdemePeriyodu).HasMaxLength(20);
            entity.Property(e => e.OlusturmaTarihi).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.PersonelId).HasColumnName("PersonelID");
            entity.Property(e => e.PrimToplami).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.YemekToplami).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.YevmiyeToplami).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Personel).WithMany(p => p.MaasOdemeleris)
                .HasForeignKey(d => d.PersonelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__MaasOdeme__Perso__0C85DE4D");
        });

        modelBuilder.Entity<PersonelOdemeTercihleri>(entity =>
        {
            entity.HasKey(e => e.TercihId).HasName("PK__Personel__B5C65ADBAC8ED97B");

            entity.ToTable("PersonelOdemeTercihleri");

            entity.HasIndex(e => new { e.PersonelId, e.Yil, e.Ay }, "UQ_Personel_Yil_Ay_Tercih").IsUnique();

            entity.Property(e => e.TercihId).HasColumnName("TercihID");
            entity.Property(e => e.GuncellemeTarihi).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.OdemePeriyodu).HasMaxLength(20);
            entity.Property(e => e.PersonelId).HasColumnName("PersonelID");

            entity.HasOne(d => d.Personel).WithMany(p => p.PersonelOdemeTercihleris)
                .HasForeignKey(d => d.PersonelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PersonelO__Perso__5BE2A6F2");
        });

        modelBuilder.Entity<Personeller>(entity =>
        {
            entity.HasKey(e => e.PersonelId).HasName("PK__Personel__0F0C57512B8AD01E");

            entity.ToTable("Personeller");

            entity.HasIndex(e => e.KimlikNo, "UQ__Personel__F4D91899D3C82363").IsUnique();

            entity.Property(e => e.PersonelId).HasColumnName("PersonelID");
            entity.Property(e => e.Ad).HasMaxLength(80);
            entity.Property(e => e.AktifMi).HasDefaultValue(true);
            entity.Property(e => e.GunlukYevmiye).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.KimlikNo).HasMaxLength(30);
            entity.Property(e => e.KimlikTuru).HasMaxLength(20);
            entity.Property(e => e.OlusturmaTarihi).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.PozisyonDetay).HasMaxLength(150);
            entity.Property(e => e.SaatlikMesaiUcreti).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Soyad).HasMaxLength(80);
            entity.Property(e => e.Telefon).HasMaxLength(25);
            entity.Property(e => e.UnvanId).HasColumnName("UnvanID");
            entity.Property(e => e.Uyruk)
                .HasMaxLength(60)
                .HasDefaultValue("T.C.");

            entity.HasOne(d => d.Unvan).WithMany(p => p.Personellers)
                .HasForeignKey(d => d.UnvanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Personell__Unvan__534D60F1");
        });

        modelBuilder.Entity<Puantajlar>(entity =>
        {
            entity.HasKey(e => e.PuantajId).HasName("PK__Puantajl__F5EAEFF1F6324C64");

            entity.ToTable("Puantajlar", tb => tb.HasTrigger("trg_PuantajAuditLog"));

            entity.HasIndex(e => new { e.PersonelId, e.Tarih }, "IX_Puantajlar_Personel_Tarih");

            entity.HasIndex(e => new { e.SantiyeId, e.CalismaDurumu }, "IX_Puantajlar_Santiye");

            entity.HasIndex(e => new { e.PersonelId, e.Tarih }, "UQ_Puantaj_Personel_Tarih").IsUnique();

            entity.Property(e => e.PuantajId).HasColumnName("PuantajID");
            entity.Property(e => e.Aciklama).HasMaxLength(250);
            entity.Property(e => e.CalismaDurumu).HasMaxLength(20);
            entity.Property(e => e.FazlaMesaiSaati).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.GunlukYemekUcreti).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PersonelId).HasColumnName("PersonelID");
            entity.Property(e => e.SantiyeId).HasColumnName("SantiyeID");
            entity.Property(e => e.YemekVerildiMi).HasDefaultValue(true);

            entity.HasOne(d => d.Personel).WithMany(p => p.Puantajlars)
                .HasForeignKey(d => d.PersonelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Puantajla__Perso__75A278F5");

            entity.HasOne(d => d.Santiye).WithMany(p => p.Puantajlars)
                .HasForeignKey(d => d.SantiyeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Puantajla__Santi__76969D2E");
        });

        modelBuilder.Entity<Santiyeler>(entity =>
        {
            entity.HasKey(e => e.SantiyeId).HasName("PK__Santiyel__9581FA4CD71D1944");

            entity.ToTable("Santiyeler");

            entity.Property(e => e.SantiyeId).HasColumnName("SantiyeID");
            entity.Property(e => e.Durum)
                .HasMaxLength(20)
                .HasDefaultValue("DevamEdiyor");
            entity.Property(e => e.Konum).HasMaxLength(200);
            entity.Property(e => e.PrimDagitimOrani)
                .HasDefaultValue(1000m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SantiyeAdi).HasMaxLength(150);
            entity.Property(e => e.SantiyeSefi).HasMaxLength(120);
            entity.Property(e => e.ToplamProjeKari).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<SistemLoglari>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__SistemLo__5E5499A80A2CAFFF");

            entity.ToTable("SistemLoglari");

            entity.Property(e => e.LogId).HasColumnName("LogID");
            entity.Property(e => e.Aciklama).HasMaxLength(500);
            entity.Property(e => e.IslemTarihi).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.IslemTipi).HasMaxLength(30);
            entity.Property(e => e.KayitId)
                .HasMaxLength(60)
                .HasColumnName("KayitID");
            entity.Property(e => e.TabloAdi).HasMaxLength(60);
        });

        modelBuilder.Entity<Unvanlar>(entity =>
        {
            entity.HasKey(e => e.UnvanId).HasName("PK__Unvanlar__2343138A101C1EF7");

            entity.ToTable("Unvanlar");

            entity.HasIndex(e => e.UnvanAdi, "UQ__Unvanlar__A882A820848EA80B").IsUnique();

            entity.Property(e => e.UnvanId).HasColumnName("UnvanID");
            entity.Property(e => e.AktifMi).HasDefaultValue(true);
            entity.Property(e => e.SaatlikMesaiUcreti).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UnvanAdi).HasMaxLength(100);
            entity.Property(e => e.VarsayilanGunlukYevmiye).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CCACB6069538");

            entity.HasIndex(e => e.Email, "UQ__Users__A9D10534A4ECF0B5").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.City).HasMaxLength(50);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.UserRole)
                .HasMaxLength(20)
                .HasDefaultValue("User");
        });

        modelBuilder.Entity<VwPersonelGuncelDurum>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_PersonelGuncelDurum");

            entity.Property(e => e.AdSoyad).HasMaxLength(161);
            entity.Property(e => e.BuAyOdemeTercihi).HasMaxLength(20);
            entity.Property(e => e.GunlukYevmiye).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.KidemSuresi).HasMaxLength(80);
            entity.Property(e => e.KimlikNo).HasMaxLength(30);
            entity.Property(e => e.KimlikTuru).HasMaxLength(20);
            entity.Property(e => e.PersonelId).HasColumnName("PersonelID");
            entity.Property(e => e.PozisyonDetay).HasMaxLength(150);
            entity.Property(e => e.SaatlikMesaiUcreti).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UnvanAdi).HasMaxLength(100);
            entity.Property(e => e.Uyruk).HasMaxLength(60);
            entity.Property(e => e.YolAbonmanTutari).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.YolAbonmani).HasMaxLength(100);
        });

        modelBuilder.Entity<VwSantiyePrimVeMaliyet>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_SantiyePrimVeMaliyet");

            entity.Property(e => e.Durum).HasMaxLength(20);
            entity.Property(e => e.Konum).HasMaxLength(200);
            entity.Property(e => e.PrimDagitimOrani).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PrimHavuzu).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SantiyeAdi).HasMaxLength(150);
            entity.Property(e => e.SantiyeId).HasColumnName("SantiyeID");
            entity.Property(e => e.TahminiIscilikMaliyeti).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.ToplamCalismaGunu).HasColumnType("numeric(38, 1)");
            entity.Property(e => e.ToplamProjeKari).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<YolAbonmanlari>(entity =>
        {
            entity.HasKey(e => e.AbonmanId).HasName("PK__YolAbonm__E94243967876C941");

            entity.ToTable("YolAbonmanlari");

            entity.HasIndex(e => new { e.PersonelId, e.Yil, e.Ay }, "UQ_YolAbonman_Personel_Yil_Ay").IsUnique();

            entity.Property(e => e.AbonmanId).HasColumnName("AbonmanID");
            entity.Property(e => e.AbonmanTipi)
                .HasMaxLength(100)
                .HasDefaultValue("Aylik Kart / Abonman");
            entity.Property(e => e.PersonelId).HasColumnName("PersonelID");
            entity.Property(e => e.TeminEdildiMi).HasDefaultValue(true);
            entity.Property(e => e.TeminTarihi).HasDefaultValueSql("(CONVERT([date],sysdatetime()))");
            entity.Property(e => e.Tutar).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Personel).WithMany(p => p.YolAbonmanlaris)
                .HasForeignKey(d => d.PersonelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__YolAbonma__Perso__6C190EBB");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
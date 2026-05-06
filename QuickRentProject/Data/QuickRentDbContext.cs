using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using QuickRentProject.Models;
using QuickRentProject.Models.Entities;

namespace QuickRentProject.Data;

public partial class QuickRentDbContext : DbContext
{
    public QuickRentDbContext()
    {
    }

    public QuickRentDbContext(DbContextOptions<QuickRentDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Arabalar> Arabalars { get; set; }

    public virtual DbSet<Cezalar> Cezalars { get; set; }

    public virtual DbSet<Islemler> Islemlers { get; set; }

    public virtual DbSet<Kiralamalar> Kiralamalars { get; set; }

    public virtual DbSet<Kullanicilar> Kullanicilars { get; set; }

    public virtual DbSet<Loglar> Loglars { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=QuickRentDB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Arabalar>(entity =>
        {
            entity.ToTable("Arabalar");

            entity.Property(e => e.Aciklama)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Durum)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.GunlukFiyat).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.Marka)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Model)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.OlusturmaTarihi).HasColumnType("datetime");
            entity.Property(e => e.Plaka)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SonDegisiklik).HasColumnType("datetime");
            entity.Property(e => e.Tip)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Vin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("VIN");
            entity.Property(e => e.Yil).HasColumnType("datetime");
        });

        modelBuilder.Entity<Cezalar>(entity =>
        {
            entity.ToTable("Cezalar");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CezaTutari).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.HasarAciklama)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.OlusturmaTarihi).HasColumnType("datetime");

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Cezalar)
                .HasForeignKey<Cezalar>(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Cezalar_Kullanicilar");

            entity.HasOne(d => d.KiralamaFk).WithMany(p => p.Cezalars)
                .HasForeignKey(d => d.KiralamaFkId)
                .HasConstraintName("FK_Cezalar_Kiralamalar");
        });

        modelBuilder.Entity<Islemler>(entity =>
        {
            entity.ToTable("Islemler");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Durum)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.IslemKodu)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.IslemTarihi).HasColumnType("datetime");
            entity.Property(e => e.Tutar).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.KiralamaFk).WithMany(p => p.Islemlers)
                .HasForeignKey(d => d.KiralamaFkId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Islemler_Kiralamalar");
        });

        modelBuilder.Entity<Kiralamalar>(entity =>
        {
            entity.ToTable("Kiralamalar");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Durum)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.KiralamaTarihi).HasColumnType("datetime");
            entity.Property(e => e.TeslimTarihi).HasColumnType("datetime");
            entity.Property(e => e.ToplamTutar).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.ArabaFk).WithMany(p => p.Kiralamalars)
                .HasForeignKey(d => d.ArabaFkId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Kiralamalar_Arabalar");

            entity.HasOne(d => d.OnaylayanCalisanFk).WithMany(p => p.Kiralamalars)
                .HasForeignKey(d => d.OnaylayanCalisanFkId)
                .HasConstraintName("FK_Kiralamalar_Kullanicilar");
        });

        modelBuilder.Entity<Kullanicilar>(entity =>
        {
            entity.ToTable("Kullanicilar");

            entity.Property(e => e.Ad)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.Eposta)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.OlusturmaTarihi).HasColumnType("datetime");
            entity.Property(e => e.Rol)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Sifre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SonGirisTarihi).HasColumnType("datetime");
            entity.Property(e => e.Soyad)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.Telefon)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Loglar>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Loglar");

            entity.Property(e => e.Aciklama)
                .HasMaxLength(120)
                .IsUnicode(false);
            entity.Property(e => e.Kategori)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.Konu)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.OlusturmaTarihi).HasColumnType("datetime");
            entity.Property(e => e.Oncelik)
                .HasMaxLength(15)
                .IsUnicode(false);

            entity.HasOne(d => d.Olusturan).WithMany()
                .HasForeignKey(d => d.OlusturanId)
                .HasConstraintName("FK_Loglar_Kullanicilar");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

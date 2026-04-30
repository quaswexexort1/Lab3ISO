using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Kursa4API.Models;

public partial class KursovayaaContext : DbContext
{
    public KursovayaaContext(DbContextOptions<KursovayaaContext> options)
    : base(options)
    {
    }


    public virtual DbSet<AbonimentnieKartochki> AbonimentnieKartochkis { get; set; }

    public virtual DbSet<Chitateli> Chitatelis { get; set; }

    public virtual DbSet<Ekzemplyari> Ekzemplyaris { get; set; }

    public virtual DbSet<KatalogKnig> KatalogKnigs { get; set; }

    public virtual DbSet<KnigiVnalichii> KnigiVnalichiis { get; set; }

    public virtual DbSet<VidachaKnig> VidachaKnigs { get; set; }

    public virtual DbSet<Person> Persons { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Person>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.ToTable("Admin");
            entity.Property(e => e.Email)
            .HasMaxLength(50)
            .IsUnicode(true);
            entity.Property(e => e.Password)
            .HasMaxLength(2000)
            .IsUnicode(true);

        });

        modelBuilder.Entity<AbonimentnieKartochki>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                  .ValueGeneratedOnAdd();

            entity.HasOne(e => e.Chitatel)
                  .WithMany()
                  .HasForeignKey(e => e.ChitatelId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Chitateli>(entity =>
        {
            entity.HasKey(e => e.ChitatelId);

            entity.ToTable("Chitateli");

            entity.Property(e => e.Address)
                .HasMaxLength(100)
                .IsUnicode(true);
            entity.Property(e => e.Email)
                .HasMaxLength(30)
                .IsUnicode(true);
            entity.Property(e => e.FirstName)
                .HasMaxLength(20)
                .IsUnicode(true);
            entity.Property(e => e.LastName)
                .HasMaxLength(20)
                .IsUnicode(true);
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(true);

        });

        modelBuilder.Entity<Ekzemplyari>(entity =>
        {
            entity.HasKey(e => e.IdKniga);

            entity.ToTable("Ekzemplyari");

            entity.Property(e => e.Kolichestvo)
                .HasMaxLength(50)
                .IsUnicode(true);
            entity.Property(e => e.Nazvanie)
                .HasMaxLength(50)
                .IsUnicode(true);
        });

        modelBuilder.Entity<KatalogKnig>(entity =>
        {
            entity.HasKey(e => e.IdKniga);

            entity.ToTable("KatalogKnig");

            entity.Property(e => e.Author)
                .HasMaxLength(50)
                .IsUnicode(true);
            entity.Property(e => e.Genre)
                .HasMaxLength(20)
                .IsUnicode(true);
            entity.Property(e => e.Publisher)
                .HasMaxLength(50)
                .IsUnicode(true);
            entity.Property(e => e.Title)
                .HasMaxLength(50)
                .IsUnicode(true);
        });

        modelBuilder.Entity<KnigiVnalichii>(entity =>
        {
            entity.ToTable("KnigiVNalichii");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd();

            entity.Property(e => e.Nazvanie)
                .HasMaxLength(50)
                .IsUnicode(true);
        });
        modelBuilder.Entity<VidachaKnig>(entity =>
        {
            entity.ToTable("VidachaKnig");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nazvanie).HasColumnName("nazvanie");
            entity.Property(e => e.DataVidachi).HasColumnName("dataVidachi");
            entity.Property(e => e.DataVozvrata).HasColumnName("dataVozvrata");
            entity.Property(e => e.DataVozvrata).HasColumnName("dataVozvrata");
            entity.Property(e => e.IdKniga).HasColumnName("idKniga");


        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

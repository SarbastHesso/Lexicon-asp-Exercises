using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;

namespace ContactApp.Terminal.Entities;

public partial class ContactsContext : DbContext
{

    public virtual DbSet<Adress> Adresses { get; set; }

    public virtual DbSet<Kontakt> Kontakts { get; set; }

    public virtual DbSet<Kontaktmetod> Kontaktmetods { get; set; }

    public virtual DbSet<Kontakttyp> Kontakttyps { get; set; }

    public virtual DbSet<Ort> Orts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Finnish_Swedish_CI_AI");

        modelBuilder.Entity<Adress>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Adress__3214EC276B80EDD8");

            entity.ToTable("Adress");

            entity.HasIndex(e => new { e.Gata, e.Gatunummer, e.Postnummer }, "UQ__Adress__984739F8FBB11F51").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Gata).HasMaxLength(30);
            entity.Property(e => e.OrtId).HasColumnName("OrtID");
            entity.Property(e => e.Postnummer).HasMaxLength(6);

            entity.HasOne(d => d.Ort).WithMany(p => p.Adresses)
                .HasForeignKey(d => d.OrtId)
                .HasConstraintName("FK__Adress__OrtID__3D5E1FD2");
        });

        modelBuilder.Entity<Kontakt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Kontakt__3214EC274C82B237");

            entity.ToTable("Kontakt");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AdressId).HasColumnName("AdressID");
            entity.Property(e => e.Efternamn).HasMaxLength(30);
            entity.Property(e => e.Förnamn).HasMaxLength(30);

            entity.HasOne(d => d.Adress).WithMany(p => p.Kontakts)
                .HasForeignKey(d => d.AdressId)
                .HasConstraintName("FK__Kontakt__AdressI__403A8C7D");
        });

        modelBuilder.Entity<Kontaktmetod>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Kontaktm__3214EC2798EA869C");

            entity.ToTable("Kontaktmetod");

            entity.HasIndex(e => e.Kontaktdata, "UQ__Kontaktm__F6CACBD715425D4C").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.KontaktId).HasColumnName("KontaktID");
            entity.Property(e => e.Kontaktdata).HasMaxLength(30);
            entity.Property(e => e.KontakttypId).HasColumnName("KontakttypID");

            entity.HasOne(d => d.Kontakt).WithMany(p => p.Kontaktmetods)
                .HasForeignKey(d => d.KontaktId)
                .HasConstraintName("FK__Kontaktme__Konta__44FF419A");

            entity.HasOne(d => d.Kontakttyp).WithMany(p => p.Kontaktmetods)
                .HasForeignKey(d => d.KontakttypId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Kontaktme__Konta__440B1D61");
        });

        modelBuilder.Entity<Kontakttyp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Kontaktt__3214EC272710E312");

            entity.ToTable("Kontakttyp");

            entity.HasIndex(e => e.Kontakttyp1, "UQ__Kontaktt__80D53880E955D32A").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Kontakttyp1)
                .HasMaxLength(30)
                .HasColumnName("Kontakttyp");
        });

        modelBuilder.Entity<Ort>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Ort__3214EC27BD09E5B9");

            entity.ToTable("Ort");

            entity.HasIndex(e => e.Ortsnamn, "UQ__Ort__61418957097BC4DA").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Beskrivning).HasMaxLength(60);
            entity.Property(e => e.Ortsnamn).HasMaxLength(30);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

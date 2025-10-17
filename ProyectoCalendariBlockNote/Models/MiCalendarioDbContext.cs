using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ProyectoCalendariBlockNote.Models;

public partial class MiCalendarioDbContext : DbContext
{
    public MiCalendarioDbContext()
    {
    }

    public MiCalendarioDbContext(DbContextOptions<MiCalendarioDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<NotaCalendario> NotaCalendarios { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }




    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<NotaCalendario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__NotaCale__3214EC074033B898");

            entity.ToTable("NotaCalendario");

            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha");
            entity.Property(e => e.FechaEstimada).HasColumnName("fechaEstimada");

            entity.HasOne(d => d.Usuario).WithMany(p => p.NotaCalendarios)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK_NotaCalendario_Usuario");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Usuario__3214EC0775F4D077");

            entity.ToTable("Usuario");

            entity.Property(e => e.Clave)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Correo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Nombres).HasMaxLength(150);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

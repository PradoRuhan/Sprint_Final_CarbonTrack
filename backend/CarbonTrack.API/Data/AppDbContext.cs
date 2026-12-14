using CarbonTrack.API.Models;
using Microsoft.EntityFrameworkCore;

namespace CarbonTrack.API.Data;

public class AppDbContext : DbContext
{
  public AppDbContext(
      DbContextOptions<AppDbContext> options)
      : base(options)
  {
  }

  public DbSet<Usuario> Usuarios => Set<Usuario>();

  public DbSet<Propriedade> Propriedades
      => Set<Propriedade>();

  public DbSet<Projeto> Projetos => Set<Projeto>();

  public DbSet<Simulacao> Simulacoes => Set<Simulacao>();

  public DbSet<HistoricoStatus> HistoricosStatus
      => Set<HistoricoStatus>();

  public DbSet<Documento> Documentos => Set<Documento>();

  protected override void OnModelCreating(
      ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    // E-mail único
    modelBuilder.Entity<Usuario>()
        .HasIndex(u => u.Email)
        .IsUnique();

    // Usuário e propriedades
    modelBuilder.Entity<Propriedade>()
        .HasOne(p => p.Usuario)
        .WithMany(u => u.Propriedades)
        .HasForeignKey(p => p.UsuarioId)
        .OnDelete(DeleteBehavior.Restrict);

    // Propriedade e projetos
    modelBuilder.Entity<Projeto>()
        .HasOne(p => p.Propriedade)
        .WithMany(p => p.Projetos)
        .HasForeignKey(p => p.PropriedadeId)
        .OnDelete(DeleteBehavior.Restrict);

    // Propriedade e simulações
    modelBuilder.Entity<Simulacao>()
        .HasOne(s => s.Propriedade)
        .WithMany(p => p.Simulacoes)
        .HasForeignKey(s => s.PropriedadeId)
        .OnDelete(DeleteBehavior.Restrict);

    // Projeto e histórico
    modelBuilder.Entity<HistoricoStatus>()
        .HasOne(h => h.Projeto)
        .WithMany(p => p.Historicos)
        .HasForeignKey(h => h.ProjetoId)
        .OnDelete(DeleteBehavior.Restrict);

    // Responsável pela alteração
    modelBuilder.Entity<HistoricoStatus>()
        .HasOne(h => h.Responsavel)
        .WithMany()
        .HasForeignKey(h => h.ResponsavelId)
        .OnDelete(DeleteBehavior.Restrict);

    // Projeto e documentos
    modelBuilder.Entity<Documento>()
        .HasOne(d => d.Projeto)
        .WithMany(p => p.Documentos)
        .HasForeignKey(d => d.ProjetoId)
        .OnDelete(DeleteBehavior.Restrict);
  }
}

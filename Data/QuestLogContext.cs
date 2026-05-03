using Microsoft.EntityFrameworkCore;
using QuestLog.Models;

namespace QuestLog.Data;

public class QuestLogContext : DbContext
{
    public QuestLogContext(DbContextOptions<QuestLogContext> options)
        : base(options)
    {
    }
    
    public DbSet<Joueur> Joueurs { get; set; }
    public DbSet<Quete> Quetes { get; set; }
    public DbSet<QueteCulturelle> QuetesCulturelles { get; set; }
    public DbSet<QueteMathematique> QuetesMathematiques { get; set; }
    public DbSet<Badge> Badges { get; set; }
    public DbSet<JoueurBadge> JoueurBadges { get; set; }
    public DbSet<Utilisateur> Utilisateurs { get; set; }
    public DbSet<FavoriQuete> FavorisQuetes { get; set; }
    public DbSet<SignalementQuete> SignalementsQuetes { get; set; }
    public DbSet<SessionQuete> SessionsQuetes { get; set; }
    public DbSet<StatistiqueJoueur> StatistiquesJoueurs { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Quete>()
            .HasDiscriminator<string>("CategorieQuete")
            .HasValue<QueteCulturelle>("Culturelle")
            .HasValue<QueteMathematique>("Mathematique");
        
        modelBuilder.Entity<JoueurBadge>()
            .HasOne(jb => jb.Joueur)
            .WithMany(j => j.JoueurBadges)
            .HasForeignKey(jb => jb.JoueurId)
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<JoueurBadge>()
            .HasOne(jb => jb.Badge)
            .WithMany(b => b.JoueurBadges)
            .HasForeignKey(jb => jb.BadgeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Utilisateur>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Utilisateur>()
            .HasOne(u => u.Joueur)
            .WithOne(j => j.Utilisateur)
            .HasForeignKey<Joueur>(j => j.UtilisateurId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<SessionQuete>()
            .HasOne(s => s.Joueur)
            .WithMany(j => j.SessionsQuetes)
            .HasForeignKey(s => s.JoueurId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<SessionQuete>()
            .HasOne(s => s.Quete)
            .WithMany(q => q.SessionsQuetes)
            .HasForeignKey(s => s.QueteId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<FavoriQuete>()
            .HasIndex(f => new { f.JoueurId, f.QueteId })
            .IsUnique();

        modelBuilder.Entity<FavoriQuete>()
            .HasOne(f => f.Joueur)
            .WithMany(j => j.FavorisQuetes)
            .HasForeignKey(f => f.JoueurId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<FavoriQuete>()
            .HasOne(f => f.Quete)
            .WithMany(q => q.FavorisQuetes)
            .HasForeignKey(f => f.QueteId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<SignalementQuete>()
            .HasOne(s => s.Joueur)
            .WithMany(j => j.SignalementsQuetes)
            .HasForeignKey(s => s.JoueurId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<SignalementQuete>()
            .HasOne(s => s.Quete)
            .WithMany(q => q.SignalementsQuetes)
            .HasForeignKey(s => s.QueteId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<StatistiqueJoueur>()
            .HasIndex(s => s.JoueurId)
            .IsUnique();

        modelBuilder.Entity<StatistiqueJoueur>()
            .HasOne(s => s.Joueur)
            .WithOne(j => j.StatistiqueJoueur)
            .HasForeignKey<StatistiqueJoueur>(s => s.JoueurId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

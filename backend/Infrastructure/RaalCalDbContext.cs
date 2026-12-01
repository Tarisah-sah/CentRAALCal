using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class RaalCalDbContext : DbContext
{
    public RaalCalDbContext(DbContextOptions<RaalCalDbContext> options) : base(options) { }

    public DbSet<Service> Services => Set<Service>();
    public DbSet<Utilisateur> Utilisateurs => Set<Utilisateur>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<EventParticipant> EventParticipants => Set<EventParticipant>();
    public DbSet<Publication> Publications => Set<Publication>();
    public DbSet<Projet> Projets => Set<Projet>();
    public DbSet<Tache> Taches => Set<Tache>();
    public DbSet<TacheParticipant> TacheParticipants => Set<TacheParticipant>();
    public DbSet<TacheCommentaire> TacheCommentaires => Set<TacheCommentaire>();
    public DbSet<Horaire> Horaires => Set<Horaire>();
    public DbSet<Entree> Entrees => Set<Entree>();
    public DbSet<RendezVous> RendezVous => Set<RendezVous>();
    public DbSet<RdvParticipant> RdvParticipants => Set<RdvParticipant>();
    public DbSet<RdvTache> RdvTaches => Set<RdvTache>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // --- Mapping explicite des noms de tables au singulier ---
        modelBuilder.Entity<Service>().ToTable("Service");
        modelBuilder.Entity<Utilisateur>().ToTable("Utilisateur");
        modelBuilder.Entity<Event>().ToTable("Event");
        modelBuilder.Entity<EventParticipant>().ToTable("EventParticipant");
        modelBuilder.Entity<Publication>().ToTable("Publication");
        modelBuilder.Entity<Projet>().ToTable("Projet");
        modelBuilder.Entity<Tache>().ToTable("Tache");
        modelBuilder.Entity<TacheParticipant>().ToTable("TacheParticipant");
        modelBuilder.Entity<TacheCommentaire>().ToTable("TacheCommentaire");
        modelBuilder.Entity<Horaire>().ToTable("Horaire");
        modelBuilder.Entity<Entree>().ToTable("Entree");
        modelBuilder.Entity<RendezVous>().ToTable("RendezVous");
        modelBuilder.Entity<RdvParticipant>().ToTable("RdvParticipant");
        modelBuilder.Entity<RdvTache>().ToTable("RdvTache");

        // --- Service & Utilisateur ---
        modelBuilder.Entity<Utilisateur>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();

            // Organigramme : chaque personne a au plus un supérieur direct (N+1)
            entity.HasOne(u => u.Manager)
                  .WithMany(m => m.Subordonnes)
                  .HasForeignKey(u => u.ManagerId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(u => u.Service)
                  .WithMany(s => s.Utilisateurs)
                  .HasForeignKey(u => u.ServiceId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // --- Event & EventParticipant ---
        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasOne(e => e.Utilisateur)
                  .WithMany(u => u.EventsCrees)
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<EventParticipant>(entity =>
        {
            entity.HasKey(ep => new { ep.EventId, ep.UserId });

            entity.HasOne(ep => ep.Event)
                  .WithMany(e => e.EventParticipants)
                  .HasForeignKey(ep => ep.EventId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(ep => ep.Utilisateur)
                  .WithMany(u => u.EventParticipants)
                  .HasForeignKey(ep => ep.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // --- Publication ---
        modelBuilder.Entity<Publication>(entity =>
        {
            entity.HasOne(p => p.Createur)
                  .WithMany(u => u.Publications)
                  .HasForeignKey(p => p.CreateurId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.Event)
                  .WithMany(e => e.Publications)
                  .HasForeignKey(p => p.EventId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // --- Projet, Tache & TacheParticipant ---
        modelBuilder.Entity<Tache>(entity =>
        {
            entity.HasOne(t => t.Responsable)
                  .WithMany(u => u.TachesAssignees)
                  .HasForeignKey(t => t.ResponsableId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(t => t.Projet)
                  .WithMany(p => p.Taches)
                  .HasForeignKey(t => t.ProjetId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<TacheParticipant>(entity =>
        {
            entity.HasKey(tp => new { tp.TacheId, tp.UserId });

            entity.HasOne(tp => tp.Tache)
                  .WithMany(t => t.TacheParticipants)
                  .HasForeignKey(tp => tp.TacheId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(tp => tp.Utilisateur)
                  .WithMany(u => u.TacheParticipants)
                  .HasForeignKey(tp => tp.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TacheCommentaire>(entity =>
        {
            entity.HasOne(c => c.Tache)
                  .WithMany(t => t.Commentaires)
                  .HasForeignKey(c => c.TacheId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(c => c.Utilisateur)
                  .WithMany()
                  .HasForeignKey(c => c.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // --- Horaires ---
        modelBuilder.Entity<Horaire>(entity =>
        {
            entity.HasOne(h => h.Utilisateur)
                  .WithMany(u => u.Horaires)
                  .HasForeignKey(h => h.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // --- Entree ---
        modelBuilder.Entity<Entree>(entity =>
        {
            entity.HasOne(e => e.Utilisateur)
                  .WithMany(u => u.Entrees)
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // --- RendezVous, RdvParticipant & RdvTache ---
        modelBuilder.Entity<RendezVous>(entity =>
        {
            entity.HasOne(r => r.Utilisateur)
                  .WithMany(u => u.RendezVousCrees)
                  .HasForeignKey(r => r.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<RdvParticipant>(entity =>
        {
            entity.HasKey(rp => new { rp.RdvId, rp.UserId });

            entity.HasOne(rp => rp.RendezVous)
                  .WithMany(r => r.RdvParticipants)
                  .HasForeignKey(rp => rp.RdvId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(rp => rp.Utilisateur)
                  .WithMany(u => u.RdvParticipants)
                  .HasForeignKey(rp => rp.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<RdvTache>(entity =>
        {
            entity.HasKey(rt => new { rt.RdvId, rt.TacheId });

            entity.HasOne(rt => rt.RendezVous)
                  .WithMany(r => r.RdvTaches)
                  .HasForeignKey(rt => rt.RdvId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(rt => rt.Tache)
                  .WithMany(t => t.RdvTaches)
                  .HasForeignKey(rt => rt.TacheId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}

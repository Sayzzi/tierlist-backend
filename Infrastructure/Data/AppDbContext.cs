using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Element> Elements { get; set; }
    public DbSet<TierList> TierLists { get; set; }
    public DbSet<TierListElement> TierListElements { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configuration User
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Nom).IsRequired().HasMaxLength(50);
            entity.Property(u => u.Prenom).IsRequired().HasMaxLength(50);
        });

        // Configuration Element
        modelBuilder.Entity<Element>(entity =>
        {
            entity.ToTable("Element");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nom_Element).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Categorie).IsRequired().HasMaxLength(20);
        });

        // Configuration TierList
        modelBuilder.Entity<TierList>(entity =>
        {
            entity.ToTable("TierList");
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Nom_TierList).IsRequired().HasMaxLength(200);

            // Relation TierList -> User
            entity.HasOne(t => t.User)
                .WithMany()
                .HasForeignKey(t => t.IdUtilisateur)
                .OnDelete(DeleteBehavior.NoAction);
        });

        // Configuration TierListElement
        modelBuilder.Entity<TierListElement>(entity =>
        {
            entity.ToTable("TierListElement");
            entity.HasKey(tle => tle.Id);
            entity.Property(tle => tle.Tier).IsRequired().HasMaxLength(20);

            // Relation TierListElement -> TierList (CASCADE DELETE)
            entity.HasOne(tle => tle.TierList)
                .WithMany()
                .HasForeignKey(tle => tle.TierListId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relation TierListElement -> Element
            entity.HasOne(tle => tle.Element)
                .WithMany()
                .HasForeignKey(tle => tle.ElementId)
                .OnDelete(DeleteBehavior.NoAction);

            // Contrainte UNIQUE (TierListId, ElementId)
            entity.HasIndex(tle => new { tle.TierListId, tle.ElementId }).IsUnique();
        });
    }
}

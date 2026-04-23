using Microsoft.EntityFrameworkCore;
using TpEntity.Models;


public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {

    }

    public DbSet<Pilote> Pilotes { get; set; }
    public DbSet<Avion> Avions { get; set; }
    public DbSet<Vol> Vols { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Vol>()
            .HasOne(v => v.pilote)
            .WithMany(p => p.vols)
            .HasForeignKey(v => v.PiloteID)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Vol>()
            .HasOne(v => v.avion)
            .WithMany(a => a.vols)
            .HasForeignKey(v => v.avionId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}


using api.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : IdentityDbContext<AppUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Compte> Comptes { get; set; }
    public DbSet<Employe> Employes { get; set; }
    public DbSet<Contrat> Contrats { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // Relation 1-1 Compte ↔ Employe
        modelBuilder.Entity<Compte>()
            .HasOne(c => c.Employe)
            .WithOne(e => e.Compte)
            .HasForeignKey<Employe>(e => e.CompteId);

        // Relation 1-N Employe ↔ Contrats
        modelBuilder.Entity<Employe>()
            .HasMany(e => e.Contrats)
            .WithOne(c => c.Employe)
            .HasForeignKey(c => c.EmployeId);
        modelBuilder.Entity<Compte>()
        .HasOne(c => c.AppUser)
        .WithOne(u => u.Compte)
        .HasForeignKey<Compte>(c => c.UserId);
        modelBuilder.Entity<Contrat>()
        .Property(c => c.Salaire)
        .HasColumnType("decimal(18,2)"); // 18 digits total, 2 digits after decimal
    }
}

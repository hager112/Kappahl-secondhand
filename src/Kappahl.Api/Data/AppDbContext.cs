using Kappahl.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Kappahl.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Store> Stores => Set<Store>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Submission> Submissions => Set<Submission>();
    public DbSet<Garment> Garments => Set<Garment>();
    public DbSet<ChangeLog> ChangeLogs => Set<ChangeLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Samma e-post får bara finnas en gång (US-4.1)
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

        // Varje plaggnummer är unikt
        modelBuilder.Entity<Garment>().HasIndex(g => g.Number).IsUnique();

        // Spara enum som text i databasen, t.ex. "Butikspersonal" i stället för 0
        modelBuilder.Entity<User>().Property(u => u.Role).HasConversion<string>();
        modelBuilder.Entity<Garment>().Property(g => g.Brand).HasConversion<string>();
        modelBuilder.Entity<Garment>().Property(g => g.Condition).HasConversion<string>();
        modelBuilder.Entity<Garment>().Property(g => g.Status).HasConversion<string>();
    }
}
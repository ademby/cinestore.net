using CineStore.Interceptors;
using CineStore.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CineStore.Data;

public class ApplicationDbContext(DbContextOptions options, AuditInterceptor auditInterceptor)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Movie> Movies { get; set; }
    public DbSet<Genre> Genres { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<MembershipType> MembershipTypes { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<Cart> Carts { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.AddInterceptors(auditInterceptor);
    }


    private static void JsonSeedFromFile<T>(ModelBuilder modelBuilder, string fileName) where T : class
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Data", fileName);
        var json = File.ReadAllText(path);
        var dataFromJson = System.Text.Json.JsonSerializer.Deserialize<List<T>>(json);
        if (dataFromJson != null)
            modelBuilder.Entity<T>()
                .HasData(dataFromJson);
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        JsonSeedFromFile<Genre>(modelBuilder, "Genres.json");
        JsonSeedFromFile<Movie>(modelBuilder, "Movies.json");
        JsonSeedFromFile<MembershipType>(modelBuilder, "MembershipTypes.json");
        JsonSeedFromFile<Customer>(modelBuilder, "Customers.json");
        
        modelBuilder.Entity<Customer>()
            .HasOne(c => c.MembershipType)
            .WithMany(m => m.Customers)
            .HasForeignKey(c => c.MembershipTypeId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Movie>()
            .HasOne(m => m.Genre)
            .WithMany(g => g.Movies)
            .HasForeignKey(m => m.GenreId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>()
            .HasData(
                new Product
                {
                    Id = 1,
                    ProductName = "Laptop",
                    CreatedBy = "System",
                    CreatedOn = DateTime.UtcNow
                },
                new Product
                {
                    Id = 2,
                    ProductName = "Mouse",
                    CreatedBy = "System",
                    CreatedOn = DateTime.UtcNow
                },
                
            new Product
            {
                Id = 3,
                ProductName = "Keyboard",
                CreatedBy = "System",
                CreatedOn = DateTime.UtcNow
        }
            );
    }
}

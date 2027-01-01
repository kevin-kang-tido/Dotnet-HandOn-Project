using KangUMS.Core;
using Microsoft.EntityFrameworkCore;

namespace KangUMS.Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(e =>
        {
            e.Property(c => c.Name).HasMaxLength(100);
            e.Property(c => c.Email).HasMaxLength(150);
            e.Property(c => c.Phone).HasMaxLength(30);
            e.HasIndex(c => c.Email).IsUnique();
        });
    }
}
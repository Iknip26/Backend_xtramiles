using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Optional: konfigurasi entitas jika dibutuhkan
        // Contoh jika kamu ingin buat constraint, index, dll
        // modelBuilder.Entity<Student>().HasIndex(s => s.Email).IsUnique();
    }
}

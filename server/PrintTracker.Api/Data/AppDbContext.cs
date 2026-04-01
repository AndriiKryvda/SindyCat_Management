using Microsoft.EntityFrameworkCore;
using PrintTracker.Api.Models;

namespace PrintTracker.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Commitment> Commitments => Set<Commitment>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<User>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
        });

        mb.Entity<Order>(e =>
        {
            e.HasIndex(o => o.IsActive);
        });

        mb.Entity<Commitment>(e =>
        {
            e.HasOne(c => c.Order)
             .WithMany(o => o.Commitments)
             .HasForeignKey(c => c.OrderId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(c => c.User)
             .WithMany(u => u.Commitments)
             .HasForeignKey(c => c.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // Seed default admin (password: Admin123!)
        mb.Entity<User>().HasData(new User
        {
            Id = 1,
            Email = "admin@printtracker.local",
            Nickname = "Admin",
            PasswordHash = "$2b$11$asnwxhUZB02bVAMIyvlO2.exn0MOBDrOpmUVOcrhoKWqQXnBrkOPS",
            Role = "Admin",
            IsActive = true,
            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        });
    }
}

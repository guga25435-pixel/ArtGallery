using ArtGallery.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ArtGallery.Data;

// Контекст бази даних: таблиці предметної області + таблиці ASP.NET Core Identity
public class AppDbContext : IdentityDbContext<IdentityUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Painter> Painters => Set<Painter>();
    public DbSet<Painting> Paintings => Set<Painting>();
    public DbSet<PurchaseRequest> PurchaseRequests => Set<PurchaseRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);          // обов'язково: конфігурація таблиць Identity

        modelBuilder.Entity<Painter>(e =>
        {
            e.HasIndex(p => p.Name).IsUnique();      // ім'я художника унікальне (маршрут /Painters/Info/{name})
        });

        modelBuilder.Entity<Painting>(e =>
        {
            e.HasOne(p => p.Painter)
             .WithMany(a => a.Paintings)
             .HasForeignKey(p => p.PainterId)
             .OnDelete(DeleteBehavior.Restrict);     // не видаляти художника, що має картини
            e.HasIndex(p => new { p.PainterId, p.Title }).IsUnique();  // одна назва в межах художника
            e.HasIndex(p => p.Year);
        });

        modelBuilder.Entity<PurchaseRequest>(e =>
        {
            e.HasOne(r => r.Painting)
             .WithMany()
             .HasForeignKey(r => r.PaintingId)
             .OnDelete(DeleteBehavior.Cascade);      // заявки видаляються разом з картиною
            e.HasOne<IdentityUser>()
             .WithMany()
             .HasForeignKey(r => r.UserId)
             .OnDelete(DeleteBehavior.Cascade);
            // Повторна заявка того самого користувача на ту саму картину заборонена (рівень БД)
            e.HasIndex(r => new { r.UserId, r.PaintingId }).IsUnique();
            e.Property(r => r.Status).HasConversion<int>();
        });

        SeedData.Seed(modelBuilder);                 // початкові дані (HasData)
    }
}

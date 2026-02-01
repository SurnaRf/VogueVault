using System;
using Common.Entities;
using Common.Services;
using Microsoft.EntityFrameworkCore;

namespace Common;

public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<ClothingItem> ClothingItems { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Outfit> Outfits { get; set; }
    public DbSet<OutfitItem> OutfitItems { get; set; }
    public DbSet<FavouriteItems> FavouriteItems { get; set; }
    public DbSet<Brand> Brands { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder
            .UseLazyLoadingProxies()
            .UseSqlServer(@"
                    Server=localhost;
                    Database=VogueVaultDb;
                    User Id=memi;
                    Password=memi123;
                    TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        var admin = new User
        {
            Id = 1,
            Username = "admin",
            FirstName = "Admini",
            LastName = "Strator",
            Email = "admin@example.com",
            PasswordHash = "AQAAAAIAAYagAAAAEDnTu1zGyj3EogNsL+kHOIRRvJ/acgrkK7BAw+AE4NmRk3VRaJqOZe+AAuHjr7qvLA=="
        };

        modelBuilder.Entity<User>().HasData(admin);

        modelBuilder.Entity<OutfitItem>()
            .HasKey(oi => new { oi.OutfitId, oi.ClothingItemId });

        modelBuilder.Entity<FavouriteItems>()
            .HasKey(fi => new { fi.UserId, fi.ClothingItemId });

        modelBuilder.Entity<User>()
            .HasMany(u => u.ClothingItems)
            .WithOne(ci => ci.User)
            .HasForeignKey(ci => ci.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<User>()
            .HasMany(u => u.Outfits)
            .WithOne(o => o.User)
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<FavouriteItems>()
            .HasOne(fi => fi.User)
            .WithMany(u => u.FavouriteItems)
            .HasForeignKey(fi => fi.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<FavouriteItems>()
            .HasOne(fi => fi.ClothingItem)
            .WithMany()
            .HasForeignKey(fi => fi.ClothingItemId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Brand>()
            .HasMany(b => b.ClothingItems)
            .WithOne(ci => ci.Brand)
            .HasForeignKey(ci => ci.BrandId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ClothingItem>()
            .HasOne(ci => ci.Category)
            .WithMany()
            .HasForeignKey(ci => ci.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Outfit>()
            .HasMany(o => o.OutfitItems)
            .WithOne(oi => oi.Outfit)
            .HasForeignKey(oi => oi.OutfitId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OutfitItem>()
            .HasOne(oi => oi.ClothingItem)
            .WithMany()
            .HasForeignKey(oi => oi.ClothingItemId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Category>()
            .Property(c => c.IsSeasonal)
            .HasDefaultValue(false);
    }
}

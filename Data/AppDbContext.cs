using Microsoft.EntityFrameworkCore;
using System.Data;
using API_Cafe.Models;

namespace API_Cafe.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<MenuItem> MenuItems => Set<MenuItem>();
        public DbSet<Customization> Customizations => Set<Customization>();
        public DbSet<CustomizationOption> CustomizationOptions => Set<CustomizationOption>();
        public DbSet<Addon> Addons => Set<Addon>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            // MenuItem
            mb.Entity<MenuItem>(e =>
            {
                e.Property(x => x.Price).HasColumnType("decimal(10,2)");
                e.Property(x => x.Cost).HasColumnType("decimal(10,2)");

                e.HasOne(x => x.Category)
                 .WithMany(c => c.MenuItems)
                 .HasForeignKey(x => x.CategoryId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasMany(x => x.Customizations)
                 .WithMany(c => c.MenuItems)
                 .UsingEntity("MenuItemCustomizations");

                e.HasMany(x => x.Addons)
                 .WithMany(a => a.MenuItems)
                 .UsingEntity("MenuItemAddons");
            });

            // CustomizationOption
            mb.Entity<CustomizationOption>(e =>
            {
                e.Property(x => x.PriceModifier).HasColumnType("decimal(10,2)");
                e.HasOne(x => x.Customization)
                 .WithMany(c => c.Options)
                 .HasForeignKey(x => x.CustomizationId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // Addon
            mb.Entity<Addon>(e =>
            {
                e.Property(x => x.Price).HasColumnType("decimal(10,2)");
            });
        }
    }
}

using System;
using AuraPerfume.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AuraPerfume.Database
{
    public class AppDbContext : IdentityDbContext<User>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<DriverProfile> DriverProfiles { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<UserPortfolio> UserPortfolios { get; set; }
        public DbSet<VendorProfile> VendorProfiles { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder); 

            // 1. DriverProfile Relationship
            builder.Entity<DriverProfile>()
                .HasOne(d => d.user) 
                .WithOne(u => u.driverProfile) 
                .HasForeignKey<DriverProfile>(d => d.UserId);

            // 2. VendorProfile Relationship
            builder.Entity<VendorProfile>()
                .HasOne(v => v.user)
                .WithOne(u => u.vendorProfile)
                .HasForeignKey<VendorProfile>(v => v.UserId);

            // 3. UserPortfolio Relationship
            builder.Entity<UserPortfolio>()
                .HasOne(p => p.user) 
                .WithOne(u => u.userPortfolio) 
                .HasForeignKey<UserPortfolio>(p => p.UserId);
        }
    }
}
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using AUCTIONSYSTEM.Models;

namespace AUCTIONSYSTEM.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { }

        public DbSet<Item> Items { get; set; }
        public DbSet<Bid> Bids { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // FIX MULTIPLE CASCADE PATH ERROR (Kept for database integrity)
            builder.Entity<Item>()
                .HasOne(i => i.Winner)
                .WithMany()
                .HasForeignKey(i => i.WinnerId)
                .OnDelete(DeleteBehavior.Restrict);   // Prevents cascade delete

            builder.Entity<Item>()
                .HasOne(i => i.Seller)
                .WithMany()
                .HasForeignKey(i => i.SellerId)
                .OnDelete(DeleteBehavior.Restrict);   // Prevents cascade delete
        }
    }
}
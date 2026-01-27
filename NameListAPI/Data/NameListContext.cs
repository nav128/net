using Microsoft.EntityFrameworkCore;
using NameListAPI.Models;

namespace NameListAPI.Data
{
    public class NameListContext : DbContext
    {
        public NameListContext(DbContextOptions<NameListContext> options) : base(options)
        {
        }

        public DbSet<Name> Names { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // modelBuilder.Entity<Name>()
            //     .HasKey(n => n.Id);

            modelBuilder.Entity<Name>()
                .Property(n => n.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Name>()
                .Property(n => n.LastName)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Name>()
                .Property(n => n.Email)
                .HasMaxLength(255);
        }
    }
}

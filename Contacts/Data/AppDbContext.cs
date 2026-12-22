using Contacts.Models;
using Microsoft.EntityFrameworkCore;

namespace Contacts.Data
{
    /// <summary>
    /// Entity Framework Core database context managing Contacts and dictionary tables.
    /// </summary>
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Subcategory> Subcategories { get; set; }

        /// <summary>
        /// Configures database indexes, uniqueness constraints, and initial dictionary seed data.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Enforce uniqueness on Email and Phone columns
            modelBuilder.Entity<Contact>().HasIndex(c => c.Email).IsUnique();
            modelBuilder.Entity<Contact>().HasIndex(c => c.Phone).IsUnique();

            // Seed predefined contact categories into the database
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Sluzbowy" },
                new Category { Id = 2, Name = "Inny" },
                new Category { Id = 3, Name = "Prywatny" }
            );

            // Seed predefined business subcategories into the database
            modelBuilder.Entity<Subcategory>().HasData(
                new Subcategory { Id = 1, Name = "Szef" },
                new Subcategory { Id = 2, Name = "Klient" },
                new Subcategory { Id = 3, Name = "Wspolpracownik" }
            );
        }
    }
}

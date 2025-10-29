using Microsoft.EntityFrameworkCore;
using OneToOneAPIDemo.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace OneToOneAPIDemo.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Person> Persons { get; set; }
        public DbSet<Passport> Passports { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Define One-to-One relationship explicitly
            modelBuilder.Entity<Person>()
                .HasOne(p => p.Passport)
                .WithOne(ps => ps.Person)
                .HasForeignKey<Passport>(ps => ps.PersonId);

            base.OnModelCreating(modelBuilder);
        }
    }
}

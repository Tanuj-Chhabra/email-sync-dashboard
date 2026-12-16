using Emailsync.Api.Models;
using Microsoft.EntityFrameworkCore;
using Emailsync.Api.Models;

namespace Emailsync.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<User> Users => Set<User>();
        public DbSet<MigrationJob> MigrationJobs => Set<MigrationJob>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<MigrationJob>().Property(j=>j.status).HasConversion<string>();
        }
    }
}

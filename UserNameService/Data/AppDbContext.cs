using Microsoft.EntityFrameworkCore;
using UserNameService.Models;

namespace UserNameService.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<UserAccount> UserAccounts => Set<UserAccount>();

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserAccount>()
                .HasKey(x => x.AccountId);

            modelBuilder.Entity<UserAccount>()
                .HasIndex(x => x.Username)
                .IsUnique();
        }
    }
}

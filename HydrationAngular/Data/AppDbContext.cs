using HydrationAngular.Models;
using Microsoft.EntityFrameworkCore;

namespace HydrationAngular.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // optional: seed an initial admin user
            modelBuilder.Entity<User>().HasData(new User
            {
                Id = 1,
                Username = "admin",
                PasswordHash = "admin123hashed", // use a real hash in prod
                Role = "Admin"
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}

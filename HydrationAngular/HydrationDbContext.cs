
using HydrationAngular.Entities;
using Microsoft.EntityFrameworkCore;

namespace HydrationAngular
{
    public class HydrationDbContext : DbContext
    {
        public HydrationDbContext(DbContextOptions<HydrationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<HydrationEntry> HydrationEntries { get; set; }
    }
}

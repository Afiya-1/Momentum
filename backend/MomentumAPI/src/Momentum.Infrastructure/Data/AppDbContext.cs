using Microsoft.EntityFrameworkCore;

namespace Momentum.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // DbSet<Activity> Activities will go here once you build
        // your first entity in Sprint 1 — leave this comment as a reminder.
    }
}
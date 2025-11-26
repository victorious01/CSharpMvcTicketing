using Microsoft.EntityFrameworkCore;

namespace TicketingSystem.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<TicketData> Issues { get; set; }
    }
}

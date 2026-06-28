using Microsoft.EntityFrameworkCore;

namespace ReactWithASP.Server.Server.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) 
            : base(options) 
        { 
        }

        public DbSet<Ticket> Tickets { get; set;  }
    }
}

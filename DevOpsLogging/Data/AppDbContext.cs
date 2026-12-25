using Microsoft.EntityFrameworkCore;
using DevOpsLogging.Models;

namespace DevOpsLogging.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<ActionLog> ActionLogs { get; set; }
    }
}

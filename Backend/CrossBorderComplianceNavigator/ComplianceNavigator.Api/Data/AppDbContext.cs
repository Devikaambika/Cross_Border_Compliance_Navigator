using Microsoft.EntityFrameworkCore;
using ComplianceNavigator.Api.Models; // your BusinessAction model

namespace ComplianceNavigator.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // ✅ Add your tables here
        public DbSet<BusinessAction> BusinessActions { get; set; }
        public DbSet<Regulation> Regulations { get; set; }
    }
}

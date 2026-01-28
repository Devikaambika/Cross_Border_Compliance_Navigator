using Microsoft.EntityFrameworkCore;
using ComplianceNavigator.Api.Models;

namespace ComplianceNavigator.Api.Data
{
    // Ippo indha DbContext original Entity Framework-la irundhu load aagum
    public class ComplianceDbContext : DbContext
    {
        public ComplianceDbContext(DbContextOptions<ComplianceDbContext> options)
            : base(options)
        {

        }

        public DbSet<BusinessAction> BusinessActions { get; set; }
        public DbSet<Regulation> Regulations { get; set; }
    }
}
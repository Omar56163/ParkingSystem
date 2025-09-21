using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ParkingSystem.Infrastructure.Persistence
{
    public class ParkingDbContextFactory : IDesignTimeDbContextFactory<ParkingDbContext>
    {
        public ParkingDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ParkingDbContext>();

            // Fallback connection string for design-time operations
            var connectionString = "Server=.;Database=ParkingSystemDb;Trusted_Connection=True;TrustServerCertificate=True;";

            optionsBuilder.UseSqlServer(connectionString);
            return new ParkingDbContext(optionsBuilder.Options);
        }
    }
}



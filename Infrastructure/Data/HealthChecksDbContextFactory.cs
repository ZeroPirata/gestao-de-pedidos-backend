using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using HealthChecks.UI.Data;

namespace Pedidos.Infrastructure.Data
{
    public class HealthChecksDbContextFactory : IDesignTimeDbContextFactory<HealthChecksDb>
    {
        public HealthChecksDb CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<HealthChecksDb>();
            optionsBuilder.UseNpgsql("Host=postgres;Database=pedidos;Username=postgres;Password=example");

            return new HealthChecksDb(optionsBuilder.Options);
        }
    }
}

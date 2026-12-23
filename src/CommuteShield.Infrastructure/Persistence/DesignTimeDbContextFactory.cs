using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CommuteShield.Infrastructure.Persistence;

public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<CommuteShieldDbContext>
{
    public CommuteShieldDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Host=localhost;Port=5432;Database=commuteshield;Username=postgres;Password=commuteshield_dev_pass";

        var optionsBuilder = new DbContextOptionsBuilder<CommuteShieldDbContext>();
        optionsBuilder.UseNpgsql(connectionString, npgsql => npgsql.UseNetTopologySuite());

        return new CommuteShieldDbContext(optionsBuilder.Options);
    }
}

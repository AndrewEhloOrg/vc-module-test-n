using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using AndrewEhloOrg.TestN.Data.Repositories;

namespace AndrewEhloOrg.TestN.Data.PostgreSql;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<TestNDbContext>
{
    public TestNDbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<TestNDbContext>();
        var connectionString = args.Length != 0 ? args[0] : "Server=localhost;Username=virto;Password=virto;Database=VirtoCommerce3;";

        builder.UseNpgsql(
            connectionString,
            options => options.MigrationsAssembly(typeof(PostgreSqlDataAssemblyMarker).Assembly.GetName().Name));

        return new TestNDbContext(builder.Options);
    }
}

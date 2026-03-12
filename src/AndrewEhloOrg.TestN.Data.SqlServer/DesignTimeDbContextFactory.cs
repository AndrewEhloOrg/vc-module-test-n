using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using AndrewEhloOrg.TestN.Data.Repositories;

namespace AndrewEhloOrg.TestN.Data.SqlServer;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<TestNDbContext>
{
    public TestNDbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<TestNDbContext>();
        var connectionString = args.Length != 0 ? args[0] : "Server=(local);User=virto;Password=virto;Database=VirtoCommerce3;";

        builder.UseSqlServer(
            connectionString,
            options => options.MigrationsAssembly(typeof(SqlServerDataAssemblyMarker).Assembly.GetName().Name));

        return new TestNDbContext(builder.Options);
    }
}

using System.Reflection;
using Microsoft.EntityFrameworkCore;
//using VirtoCommerce.Platform.Data.Extensions;
using VirtoCommerce.Platform.Data.Infrastructure;

namespace AndrewEhloOrg.TestN.Data.Repositories;

public class TestNDbContext : DbContextBase
{
    public TestNDbContext(DbContextOptions<TestNDbContext> options)
        : base(options)
    {
    }

    protected TestNDbContext(DbContextOptions options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        //modelBuilder.Entity<TestNEntity>().ToAuditableEntityTable("TestN");

        switch (Database.ProviderName)
        {
            case "Pomelo.EntityFrameworkCore.MySql":
                modelBuilder.ApplyConfigurationsFromAssembly(Assembly.Load("AndrewEhloOrg.TestN.Data.MySql"));
                break;
            case "Npgsql.EntityFrameworkCore.PostgreSQL":
                modelBuilder.ApplyConfigurationsFromAssembly(Assembly.Load("AndrewEhloOrg.TestN.Data.PostgreSql"));
                break;
            case "Microsoft.EntityFrameworkCore.SqlServer":
                modelBuilder.ApplyConfigurationsFromAssembly(Assembly.Load("AndrewEhloOrg.TestN.Data.SqlServer"));
                break;
        }
    }
}

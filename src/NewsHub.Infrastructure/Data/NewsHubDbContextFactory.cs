using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace NewsHub.Infrastructure.Data;

public class NewsHubDbContextFactory : IDesignTimeDbContextFactory<NewsHubDbContext>
{
    public NewsHubDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<NewsHubDbContext>();
        var connectionString = "Host=localhost;Port=5432;Database=newshub;Username=newshub_user;Password=NewshubPass2024!";
        
        optionsBuilder.UseNpgsql(connectionString, b => b.MigrationsAssembly("NewsHub.Infrastructure"));

        return new NewsHubDbContext(optionsBuilder.Options);
    }
}


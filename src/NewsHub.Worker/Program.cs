using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NewsHub.Core.Entities;
using NewsHub.Infrastructure.Data;
using NewsHub.Worker.Jobs;
using NewsHub.Worker.Services;

var builder = Host.CreateApplicationBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Host=localhost;Port=5432;Database=newshub;Username=newshub_user;Password=NewshubPass2024!";

builder.Services.AddDbContext<NewsHubDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddHttpClient<RssReaderService>();
builder.Services.AddScoped<RssFetchJob>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var job = scope.ServiceProvider.GetRequiredService<RssFetchJob>();
    Console.WriteLine("================ BẮT ĐẦU CÀO TIN ===============");
    await job.ExecuteAsync();
    Console.WriteLine("================ HOÀN TẤT CÀO TIN ==============");
}

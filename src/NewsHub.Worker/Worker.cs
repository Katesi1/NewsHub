using NewsHub.Worker.Jobs;

namespace NewsHub.Worker;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IServiceProvider _serviceProvider;

    public Worker(ILogger<Worker> logger, IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("NewsHub Worker Background Service đang khởi động...");

        // Chạy fetch 1 lần ngay khi khởi động để nạp dữ liệu lập tức
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var job = scope.ServiceProvider.GetRequiredService<RssFetchJob>();
            await job.ExecuteAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lỗi khi chạy RSS fetch lần đầu.");
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(10000, stoppingToken);
        }
    }
}

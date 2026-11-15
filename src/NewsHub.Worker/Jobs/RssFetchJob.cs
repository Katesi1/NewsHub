using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NewsHub.Core.Entities;
using NewsHub.Infrastructure.Data;
using NewsHub.Worker.Services;
using System.Diagnostics;

namespace NewsHub.Worker.Jobs;

public class RssFetchJob
{
    private readonly NewsHubDbContext _dbContext;
    private readonly RssReaderService _rssReaderService;
    private readonly ILogger<RssFetchJob> _logger;

    public RssFetchJob(NewsHubDbContext dbContext, RssReaderService rssReaderService, ILogger<RssFetchJob> logger)
    {
        _dbContext = dbContext;
        _rssReaderService = rssReaderService;
        _logger = logger;
    }

    public async Task ExecuteAsync()
    {
        _logger.LogInformation("🚀 Bắt đầu quét RSS feeds...");

        var activeSources = await _dbContext.Sources
            .Where(s => s.IsActive && s.Type == "RSS")
            .ToListAsync();

        foreach (var source in activeSources)
        {
            var sw = Stopwatch.StartNew();
            var log = new FetchLog
            {
                SourceId = source.Id,
                StartedAt = DateTime.UtcNow
            };

            try
            {
                _logger.LogInformation("Đang lấy tin từ: {Source}", source.Name);
                var items = await _rssReaderService.FetchFeedAsync(source.RssUrl);
                log.ItemsFetched = items.Count;

                int newCount = 0;
                foreach (var item in items)
                {
                    try
                    {
                        var urlHash = DuplicateCheckerService.ComputeUrlHash(item.Url);

                        var exists = await _dbContext.Articles.AnyAsync(a => a.UrlHash == urlHash);
                        if (exists) continue;

                        var article = new Article
                        {
                            Title = item.Title,
                            Url = item.Url,
                            UrlHash = urlHash,
                            Description = item.Description,
                            Content = item.Content,
                            ImageUrl = item.ImageUrl,
                            Author = item.Author,
                            PublishedAt = item.PublishedAt ?? DateTime.UtcNow,
                            SourceId = source.Id,
                            CategoryId = source.CategoryId,
                            Status = "New"
                        };

                        await _dbContext.Articles.AddAsync(article);
                        newCount++;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning("Bỏ qua bài viết bị lỗi URL/format: {Url}. Lỗi: {Msg}", item.Url, ex.Message);
                    }
                }

                await _dbContext.SaveChangesAsync();

                source.LastFetchedAt = DateTime.UtcNow;
                log.ItemsNew = newCount;
                log.Status = "Success";
                _logger.LogInformation("✅ {Source}: Tổng {Total} bài, Mới {New} bài", source.Name, items.Count, newCount);
            }
            catch (Exception ex)
            {
                log.Status = "Failed";
                log.ErrorMessage = ex.Message;
                _logger.LogError(ex, "❌ Thất bại khi cào nguồn: {Source}", source.Name);
            }
            finally
            {
                sw.Stop();
                log.Duration = sw.Elapsed;
                log.FinishedAt = DateTime.UtcNow;
                _dbContext.FetchLogs.Add(log);
                await _dbContext.SaveChangesAsync();
            }
        }

        _logger.LogInformation("🏁 Hoàn tất phiên quét tin tức RSS.");
    }
}


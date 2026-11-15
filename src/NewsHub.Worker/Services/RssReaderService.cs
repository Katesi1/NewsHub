using CodeHollow.FeedReader;
using Microsoft.Extensions.Logging;
using NewsHub.Core.DTOs;
using System.Text.RegularExpressions;

namespace NewsHub.Worker.Services;

public class RssReaderService
{
    private readonly ILogger<RssReaderService> _logger;
    private readonly HttpClient _httpClient;

    public RssReaderService(ILogger<RssReaderService> logger, HttpClient httpClient)
    {
        _logger = logger;
        _httpClient = httpClient;
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
    }

    public async Task<List<RssItemDto>> FetchFeedAsync(string rssUrl)
    {
        var items = new List<RssItemDto>();

        try
        {
            var feedXml = await _httpClient.GetStringAsync(rssUrl);
            var feed = FeedReader.ReadFromString(feedXml);

            foreach (var item in feed.Items)
            {
                if (string.IsNullOrWhiteSpace(item.Link) || string.IsNullOrWhiteSpace(item.Title))
                    continue;

                var (desc, imgUrl) = ParseDescriptionAndImage(item.Description, item.Content);

                items.Add(new RssItemDto
                {
                    Title = item.Title.Trim(),
                    Url = item.Link.Trim(),
                    Description = desc,
                    Content = item.Content,
                    ImageUrl = imgUrl,
                    Author = item.Author,
                    PublishedAt = item.PublishingDate
                });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lỗi khi đọc RSS từ URL: {Url}", rssUrl);
        }

        return items;
    }

    private static (string? description, string? imageUrl) ParseDescriptionAndImage(string? rawDesc, string? rawContent)
    {
        string? imageUrl = null;
        string? description = null;

        var sourceText = rawDesc ?? rawContent ?? string.Empty;

        // Trích xuất thẻ <img> src
        var imgMatch = Regex.Match(sourceText, @"<img[^>]+src=[""']([^""']+)[""']", RegexOptions.IgnoreCase);
        if (imgMatch.Success)
        {
            imageUrl = imgMatch.Groups[1].Value;
        }

        // Bỏ các thẻ HTML trong description
        var cleanDesc = Regex.Replace(sourceText, @"<[^>]+>", " ");
        cleanDesc = Regex.Replace(cleanDesc, @"\s+", " ").Trim();

        if (!string.IsNullOrWhiteSpace(cleanDesc))
        {
            description = cleanDesc.Length > 500 ? cleanDesc[..500] + "..." : cleanDesc;
        }

        return (description, imageUrl);
    }
}


namespace NewsHub.Core.Entities;

public class Source
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string RssUrl { get; set; } = string.Empty;
    public string Type { get; set; } = "RSS"; // RSS, YouTube, API
    public string? LogoUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? LastFetchedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int? CategoryId { get; set; }
    public Category? Category { get; set; }

    public ICollection<Article> Articles { get; set; } = new List<Article>();
    public ICollection<FetchLog> FetchLogs { get; set; } = new List<FetchLog>();
}


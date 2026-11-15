namespace NewsHub.Core.Entities;

public class Article
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string UrlHash { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Content { get; set; }
    public string? ImageUrl { get; set; }
    public string? Author { get; set; }
    public DateTime? PublishedAt { get; set; }
    public DateTime FetchedAt { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "New"; // New, Processed, Failed
    public int ViewCount { get; set; } = 0;

    public int SourceId { get; set; }
    public Source? Source { get; set; }

    public int? CategoryId { get; set; }
    public Category? Category { get; set; }

    public AiSummary? AiSummary { get; set; }
    public ICollection<ArticleTag> ArticleTags { get; set; } = new List<ArticleTag>();
}


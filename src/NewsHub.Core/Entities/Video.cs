namespace NewsHub.Core.Entities;

public class Video
{
    public int Id { get; set; }
    public string YoutubeId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ThumbnailUrl { get; set; }
    public string? ChannelTitle { get; set; }
    public string? ChannelId { get; set; }
    public string? EmbedUrl { get; set; }
    public long ViewCount { get; set; }
    public long LikeCount { get; set; }
    public TimeSpan? Duration { get; set; }
    public DateTime? PublishedAt { get; set; }
    public DateTime FetchedAt { get; set; } = DateTime.UtcNow;

    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
}


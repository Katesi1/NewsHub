namespace NewsHub.Core.Entities;

public class AiSummary
{
    public int Id { get; set; }
    public int ArticleId { get; set; }
    public Article? Article { get; set; }

    public string Summary { get; set; } = string.Empty;
    public string KeyPointsJson { get; set; } = "[]"; // JSON array of bullet points
    public string Sentiment { get; set; } = "Neutral"; // Positive, Negative, Neutral
    public double UsefulScore { get; set; } = 5.0; // 0 - 10
    public string? SuggestedCategory { get; set; }
    public string ModelUsed { get; set; } = "gpt-4o-mini";
    public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
}


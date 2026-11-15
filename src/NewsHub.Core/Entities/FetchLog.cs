namespace NewsHub.Core.Entities;

public class FetchLog
{
    public int Id { get; set; }
    public int SourceId { get; set; }
    public Source? Source { get; set; }

    public int ItemsFetched { get; set; }
    public int ItemsNew { get; set; }
    public string Status { get; set; } = "Success"; // Success, Failed, Partial
    public string? ErrorMessage { get; set; }
    public TimeSpan Duration { get; set; }
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? FinishedAt { get; set; }
}


using Microsoft.EntityFrameworkCore;
using NewsHub.Core.Entities;

namespace NewsHub.Infrastructure.Data;

public class NewsHubDbContext : DbContext
{
    public NewsHubDbContext(DbContextOptions<NewsHubDbContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Source> Sources => Set<Source>();
    public DbSet<Article> Articles => Set<Article>();
    public DbSet<Video> Videos => Set<Video>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<ArticleTag> ArticleTags => Set<ArticleTag>();
    public DbSet<AiSummary> AiSummaries => Set<AiSummary>();
    public DbSet<FetchLog> FetchLogs => Set<FetchLog>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Category
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Slug).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.Slug).IsUnique();
        });

        // Source
        modelBuilder.Entity<Source>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Url).IsRequired().HasMaxLength(500);
            entity.Property(e => e.RssUrl).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Type).IsRequired().HasMaxLength(50);
            entity.HasOne(e => e.Category)
                  .WithMany(c => c.Sources)
                  .HasForeignKey(e => e.CategoryId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // Article
        modelBuilder.Entity<Article>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Url).IsRequired().HasMaxLength(1000);
            entity.Property(e => e.UrlHash).IsRequired().HasMaxLength(64);
            entity.HasIndex(e => e.UrlHash).IsUnique();
            entity.HasIndex(e => e.PublishedAt);
            entity.HasIndex(e => e.Status);

            entity.HasOne(e => e.Source)
                  .WithMany(s => s.Articles)
                  .HasForeignKey(e => e.SourceId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Category)
                  .WithMany(c => c.Articles)
                  .HasForeignKey(e => e.CategoryId)
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.AiSummary)
                  .WithOne(a => a.Article)
                  .HasForeignKey<AiSummary>(a => a.ArticleId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Video
        modelBuilder.Entity<Video>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.YoutubeId).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => e.YoutubeId).IsUnique();
            entity.Property(e => e.Title).IsRequired().HasMaxLength(500);
            entity.HasOne(e => e.Category)
                  .WithMany()
                  .HasForeignKey(e => e.CategoryId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // Tag & ArticleTag
        modelBuilder.Entity<Tag>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Slug).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.Slug).IsUnique();
        });

        modelBuilder.Entity<ArticleTag>(entity =>
        {
            entity.HasKey(at => new { at.ArticleId, at.TagId });
            entity.HasOne(at => at.Article)
                  .WithMany(a => a.ArticleTags)
                  .HasForeignKey(at => at.ArticleId);
            entity.HasOne(at => at.Tag)
                  .WithMany(t => t.ArticleTags)
                  .HasForeignKey(at => at.TagId);
        });

        // FetchLog
        modelBuilder.Entity<FetchLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Source)
                  .WithMany(s => s.FetchLogs)
                  .HasForeignKey(e => e.SourceId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Seed 5 Categories
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Technology", Slug = "technology", Description = "Công nghệ, AI, phần mềm, thiết bị", Color = "#3b82f6", Icon = "Cpu", DisplayOrder = 1 },
            new Category { Id = 2, Name = "Vietnam News", Slug = "vietnam-news", Description = "Tin tức các báo trong nước", Color = "#ef4444", Icon = "Newspaper", DisplayOrder = 2 },
            new Category { Id = 3, Name = "World News", Slug = "world-news", Description = "Tin tức thế giới và quan hệ quốc tế", Color = "#10b981", Icon = "Globe", DisplayOrder = 3 },
            new Category { Id = 4, Name = "Business", Slug = "business", Description = "Kinh tế, tài chính, thị trường", Color = "#f59e0b", Icon = "TrendingUp", DisplayOrder = 4 },
            new Category { Id = 5, Name = "Video & Learning", Slug = "video-learning", Description = "Video hữu ích, hướng dẫn, công nghệ", Color = "#8b5cf6", Icon = "PlayCircle", DisplayOrder = 5 }
        );

        // Seed initial RSS Sources
        modelBuilder.Entity<Source>().HasData(
            // Vietnam News
            new Source { Id = 1, Name = "VnExpress - Tin mới nhất", Url = "https://vnexpress.net", RssUrl = "https://vnexpress.net/rss/tin-moi-nhat.rss", Type = "RSS", CategoryId = 2, IsActive = true },
            new Source { Id = 2, Name = "Tuổi Trẻ - Tin mới nhất", Url = "https://tuoitre.vn", RssUrl = "https://tuoitre.vn/rss/tin-moi-nhat.rss", Type = "RSS", CategoryId = 2, IsActive = true },
            new Source { Id = 3, Name = "Thanh Niên - Trang chủ", Url = "https://thanhnien.vn", RssUrl = "https://thanhnien.vn/rss/home.rss", Type = "RSS", CategoryId = 2, IsActive = true },
            new Source { Id = 4, Name = "VietnamNet - Thời sự", Url = "https://vietnamnet.vn", RssUrl = "https://vietnamnet.vn/rss/thoi-su.rss", Type = "RSS", CategoryId = 2, IsActive = true },
            new Source { Id = 5, Name = "Báo Chính Phủ", Url = "https://baochinhphu.vn", RssUrl = "https://baochinhphu.vn/rss", Type = "RSS", CategoryId = 2, IsActive = true },

            // Technology
            new Source { Id = 6, Name = "VnExpress - Số hóa", Url = "https://vnexpress.net/so-hoa", RssUrl = "https://vnexpress.net/rss/so-hoa.rss", Type = "RSS", CategoryId = 1, IsActive = true },
            new Source { Id = 7, Name = "TechCrunch", Url = "https://techcrunch.com", RssUrl = "https://techcrunch.com/feed/", Type = "RSS", CategoryId = 1, IsActive = true },
            new Source { Id = 8, Name = "The Verge", Url = "https://www.theverge.com", RssUrl = "https://www.theverge.com/rss/index.xml", Type = "RSS", CategoryId = 1, IsActive = true },
            new Source { Id = 9, Name = "Ars Technica", Url = "https://arstechnica.com", RssUrl = "https://feeds.arstechnica.com/arstechnica/index", Type = "RSS", CategoryId = 1, IsActive = true },
            new Source { Id = 10, Name = "Hacker News", Url = "https://news.ycombinator.com", RssUrl = "https://hnrss.org/frontpage", Type = "RSS", CategoryId = 1, IsActive = true },

            // Business
            new Source { Id = 11, Name = "VnExpress - Kinh doanh", Url = "https://vnexpress.net/kinh-doanh", RssUrl = "https://vnexpress.net/rss/kinh-doanh.rss", Type = "RSS", CategoryId = 4, IsActive = true },
            new Source { Id = 12, Name = "Tuổi Trẻ - Kinh doanh", Url = "https://tuoitre.vn/kinh-doanh.htm", RssUrl = "https://tuoitre.vn/rss/kinh-doanh.rss", Type = "RSS", CategoryId = 4, IsActive = true },

            // World News
            new Source { Id = 13, Name = "VnExpress - Thế giới", Url = "https://vnexpress.net/the-gioi", RssUrl = "https://vnexpress.net/rss/the-gioi.rss", Type = "RSS", CategoryId = 3, IsActive = true },
            new Source { Id = 14, Name = "Tuổi Trẻ - Thế giới", Url = "https://tuoitre.vn/the-gioi.htm", RssUrl = "https://tuoitre.vn/rss/the-gioi.rss", Type = "RSS", CategoryId = 3, IsActive = true },
            new Source { Id = 15, Name = "BBC News - World", Url = "https://www.bbc.com/news/world", RssUrl = "http://feeds.bbci.co.uk/news/world/rss.xml", Type = "RSS", CategoryId = 3, IsActive = true }
        );
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NewsHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Slug = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Color = table.Column<string>(type: "text", nullable: true),
                    Icon = table.Column<string>(type: "text", nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tags",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Slug = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tags", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sources",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    RssUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    LogoUrl = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    LastFetchedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CategoryId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sources", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sources_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Videos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    YoutubeId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Title = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    ThumbnailUrl = table.Column<string>(type: "text", nullable: true),
                    ChannelTitle = table.Column<string>(type: "text", nullable: true),
                    ChannelId = table.Column<string>(type: "text", nullable: true),
                    EmbedUrl = table.Column<string>(type: "text", nullable: true),
                    ViewCount = table.Column<long>(type: "bigint", nullable: false),
                    LikeCount = table.Column<long>(type: "bigint", nullable: false),
                    Duration = table.Column<TimeSpan>(type: "interval", nullable: true),
                    PublishedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FetchedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CategoryId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Videos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Videos_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Articles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Url = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    UrlHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Content = table.Column<string>(type: "text", nullable: true),
                    ImageUrl = table.Column<string>(type: "text", nullable: true),
                    Author = table.Column<string>(type: "text", nullable: true),
                    PublishedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FetchedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    ViewCount = table.Column<int>(type: "integer", nullable: false),
                    SourceId = table.Column<int>(type: "integer", nullable: false),
                    CategoryId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Articles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Articles_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Articles_Sources_SourceId",
                        column: x => x.SourceId,
                        principalTable: "Sources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FetchLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SourceId = table.Column<int>(type: "integer", nullable: false),
                    ItemsFetched = table.Column<int>(type: "integer", nullable: false),
                    ItemsNew = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    ErrorMessage = table.Column<string>(type: "text", nullable: true),
                    Duration = table.Column<TimeSpan>(type: "interval", nullable: false),
                    StartedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FinishedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FetchLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FetchLogs_Sources_SourceId",
                        column: x => x.SourceId,
                        principalTable: "Sources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AiSummaries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ArticleId = table.Column<int>(type: "integer", nullable: false),
                    Summary = table.Column<string>(type: "text", nullable: false),
                    KeyPointsJson = table.Column<string>(type: "text", nullable: false),
                    Sentiment = table.Column<string>(type: "text", nullable: false),
                    UsefulScore = table.Column<double>(type: "double precision", nullable: false),
                    SuggestedCategory = table.Column<string>(type: "text", nullable: true),
                    ModelUsed = table.Column<string>(type: "text", nullable: false),
                    ProcessedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AiSummaries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AiSummaries_Articles_ArticleId",
                        column: x => x.ArticleId,
                        principalTable: "Articles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ArticleTags",
                columns: table => new
                {
                    ArticleId = table.Column<int>(type: "integer", nullable: false),
                    TagId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArticleTags", x => new { x.ArticleId, x.TagId });
                    table.ForeignKey(
                        name: "FK_ArticleTags_Articles_ArticleId",
                        column: x => x.ArticleId,
                        principalTable: "Articles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ArticleTags_Tags_TagId",
                        column: x => x.TagId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Color", "CreatedAt", "Description", "DisplayOrder", "Icon", "Name", "Slug" },
                values: new object[,]
                {
                    { 1, "#3b82f6", new DateTime(2026, 11, 13, 16, 20, 52, 764, DateTimeKind.Utc).AddTicks(4285), "Công nghệ, AI, phần mềm, thiết bị", 1, "Cpu", "Technology", "technology" },
                    { 2, "#ef4444", new DateTime(2026, 11, 13, 16, 20, 52, 764, DateTimeKind.Utc).AddTicks(6009), "Tin tức các báo trong nước", 2, "Newspaper", "Vietnam News", "vietnam-news" },
                    { 3, "#10b981", new DateTime(2026, 11, 13, 16, 20, 52, 764, DateTimeKind.Utc).AddTicks(6013), "Tin tức thế giới và quan hệ quốc tế", 3, "Globe", "World News", "world-news" },
                    { 4, "#f59e0b", new DateTime(2026, 11, 13, 16, 20, 52, 764, DateTimeKind.Utc).AddTicks(6014), "Kinh tế, tài chính, thị trường", 4, "TrendingUp", "Business", "business" },
                    { 5, "#8b5cf6", new DateTime(2026, 11, 13, 16, 20, 52, 764, DateTimeKind.Utc).AddTicks(6016), "Video hữu ích, hướng dẫn, công nghệ", 5, "PlayCircle", "Video & Learning", "video-learning" }
                });

            migrationBuilder.InsertData(
                table: "Sources",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "IsActive", "LastFetchedAt", "LogoUrl", "Name", "RssUrl", "Type", "Url" },
                values: new object[,]
                {
                    { 1, 2, new DateTime(2026, 11, 13, 16, 20, 52, 765, DateTimeKind.Utc).AddTicks(2170), true, null, null, "VnExpress - Tin mới nhất", "https://vnexpress.net/rss/tin-moi-nhat.rss", "RSS", "https://vnexpress.net" },
                    { 2, 2, new DateTime(2026, 11, 13, 16, 20, 52, 765, DateTimeKind.Utc).AddTicks(3426), true, null, null, "Tuổi Trẻ - Tin mới nhất", "https://tuoitre.vn/rss/tin-moi-nhat.rss", "RSS", "https://tuoitre.vn" },
                    { 3, 2, new DateTime(2026, 11, 13, 16, 20, 52, 765, DateTimeKind.Utc).AddTicks(3429), true, null, null, "Thanh Niên - Trang chủ", "https://thanhnien.vn/rss/home.rss", "RSS", "https://thanhnien.vn" },
                    { 4, 2, new DateTime(2026, 11, 13, 16, 20, 52, 765, DateTimeKind.Utc).AddTicks(3431), true, null, null, "VietnamNet - Thời sự", "https://vietnamnet.vn/rss/thoi-su.rss", "RSS", "https://vietnamnet.vn" },
                    { 5, 2, new DateTime(2026, 11, 13, 16, 20, 52, 765, DateTimeKind.Utc).AddTicks(3432), true, null, null, "Báo Chính Phủ", "https://baochinhphu.vn/rss", "RSS", "https://baochinhphu.vn" },
                    { 6, 1, new DateTime(2026, 11, 13, 16, 20, 52, 765, DateTimeKind.Utc).AddTicks(3434), true, null, null, "VnExpress - Số hóa", "https://vnexpress.net/rss/so-hoa.rss", "RSS", "https://vnexpress.net/so-hoa" },
                    { 7, 1, new DateTime(2026, 11, 13, 16, 20, 52, 765, DateTimeKind.Utc).AddTicks(3435), true, null, null, "TechCrunch", "https://techcrunch.com/feed/", "RSS", "https://techcrunch.com" },
                    { 8, 1, new DateTime(2026, 11, 13, 16, 20, 52, 765, DateTimeKind.Utc).AddTicks(3437), true, null, null, "The Verge", "https://www.theverge.com/rss/index.xml", "RSS", "https://www.theverge.com" },
                    { 9, 1, new DateTime(2026, 11, 13, 16, 20, 52, 765, DateTimeKind.Utc).AddTicks(3438), true, null, null, "Ars Technica", "https://feeds.arstechnica.com/arstechnica/index", "RSS", "https://arstechnica.com" },
                    { 10, 1, new DateTime(2026, 11, 13, 16, 20, 52, 765, DateTimeKind.Utc).AddTicks(3439), true, null, null, "Hacker News", "https://hnrss.org/frontpage", "RSS", "https://news.ycombinator.com" },
                    { 11, 4, new DateTime(2026, 11, 13, 16, 20, 52, 765, DateTimeKind.Utc).AddTicks(3441), true, null, null, "VnExpress - Kinh doanh", "https://vnexpress.net/rss/kinh-doanh.rss", "RSS", "https://vnexpress.net/kinh-doanh" },
                    { 12, 4, new DateTime(2026, 11, 13, 16, 20, 52, 765, DateTimeKind.Utc).AddTicks(3442), true, null, null, "Tuổi Trẻ - Kinh doanh", "https://tuoitre.vn/rss/kinh-doanh.rss", "RSS", "https://tuoitre.vn/kinh-doanh.htm" },
                    { 13, 3, new DateTime(2026, 11, 13, 16, 20, 52, 765, DateTimeKind.Utc).AddTicks(3444), true, null, null, "VnExpress - Thế giới", "https://vnexpress.net/rss/the-gioi.rss", "RSS", "https://vnexpress.net/the-gioi" },
                    { 14, 3, new DateTime(2026, 11, 13, 16, 20, 52, 765, DateTimeKind.Utc).AddTicks(3445), true, null, null, "Tuổi Trẻ - Thế giới", "https://tuoitre.vn/rss/the-gioi.rss", "RSS", "https://tuoitre.vn/the-gioi.htm" },
                    { 15, 3, new DateTime(2026, 11, 13, 16, 20, 52, 765, DateTimeKind.Utc).AddTicks(3447), true, null, null, "BBC News - World", "http://feeds.bbci.co.uk/news/world/rss.xml", "RSS", "https://www.bbc.com/news/world" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AiSummaries_ArticleId",
                table: "AiSummaries",
                column: "ArticleId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Articles_CategoryId",
                table: "Articles",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Articles_PublishedAt",
                table: "Articles",
                column: "PublishedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Articles_SourceId",
                table: "Articles",
                column: "SourceId");

            migrationBuilder.CreateIndex(
                name: "IX_Articles_Status",
                table: "Articles",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Articles_UrlHash",
                table: "Articles",
                column: "UrlHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ArticleTags_TagId",
                table: "ArticleTags",
                column: "TagId");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Slug",
                table: "Categories",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FetchLogs_SourceId",
                table: "FetchLogs",
                column: "SourceId");

            migrationBuilder.CreateIndex(
                name: "IX_Sources_CategoryId",
                table: "Sources",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Tags_Slug",
                table: "Tags",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Videos_CategoryId",
                table: "Videos",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Videos_YoutubeId",
                table: "Videos",
                column: "YoutubeId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AiSummaries");

            migrationBuilder.DropTable(
                name: "ArticleTags");

            migrationBuilder.DropTable(
                name: "FetchLogs");

            migrationBuilder.DropTable(
                name: "Videos");

            migrationBuilder.DropTable(
                name: "Articles");

            migrationBuilder.DropTable(
                name: "Tags");

            migrationBuilder.DropTable(
                name: "Sources");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}

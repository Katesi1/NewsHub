# 🗞️ NewsHub – Kế Hoạch Dự Án Chi Tiết
> **News Aggregator thông minh** | Thu thập · Lọc · Tóm tắt · Hiển thị

---

## 🎯 Tổng quan sản phẩm

**NewsHub** là hệ thống tự động thu thập tin tức từ nhiều nguồn, dùng AI để tóm tắt và phân loại, sau đó hiển thị trên dashboard thân thiện.

### 5 Nhóm nội dung chính

| # | Nhóm | Mô tả |
|---|------|-------|
| 1 | 🤖 Technology | Công nghệ, AI, phần mềm, IT |
| 2 | 🇻🇳 Vietnam News | Tin tức các báo trong nước |
| 3 | 🌍 World News | Tin quốc tế |
| 4 | 💼 Business | Kinh tế, tài chính, thị trường |
| 5 | 🎬 Video & Learning | Video hay, kiến thức, hướng dẫn |

---

## 🏗️ Kiến trúc hệ thống

```mermaid
flowchart TD
    A["RSS Feeds\n(VnExpress, TuoiTre,\nTechCrunch, Verge...)"] --> D
    B["YouTube Data API\n(Channels, Playlists)"] --> D
    C["HackerNews API\nGitHub Trending"] --> D

    D["🔄 Background Worker\n(Hangfire Scheduler)"]

    D --> E["Duplicate Checker\n(URL + Hash)"]
    E --> F["AI Classifier\n(OpenAI API)"]
    F --> G["AI Summarizer\n(OpenAI API)"]
    G --> H[("🗄️ PostgreSQL\nDatabase")]

    H --> I["ASP.NET Core\nWeb API"]
    I --> J["Next.js Frontend\nDashboard"]

    J --> K["👤 Người dùng"]
```

---

## 🗄️ Schema Database

```mermaid
erDiagram
    Sources {
        int Id PK
        string Name
        string Url
        string RssUrl
        string Type
        int CategoryId FK
        bool IsActive
        datetime LastFetchedAt
    }
    Categories {
        int Id PK
        string Name
        string Slug
        string Color
        string Icon
    }
    Articles {
        int Id PK
        string Title
        string Url
        string ImageUrl
        string Description
        int SourceId FK
        int CategoryId FK
        datetime PublishedAt
        datetime FetchedAt
        string Status
    }
    Videos {
        int Id PK
        string YoutubeId
        string Title
        string ThumbnailUrl
        string ChannelName
        int ViewCount
        datetime PublishedAt
    }
    AiSummaries {
        int Id PK
        int ArticleId FK
        string Summary
        string KeyPoints
        string Sentiment
        float UsefulScore
        datetime CreatedAt
    }
    Tags {
        int Id PK
        string Name
        string Slug
    }
    ArticleTags {
        int ArticleId FK
        int TagId FK
    }
    FetchLogs {
        int Id PK
        int SourceId FK
        int ItemsFetched
        int ItemsNew
        string Status
        string ErrorMessage
        datetime StartedAt
        datetime FinishedAt
    }

    Sources ||--o{ Articles : "has"
    Categories ||--o{ Articles : "contains"
    Categories ||--o{ Sources : "groups"
    Articles ||--o| AiSummaries : "has"
    Articles ||--o{ ArticleTags : "tagged"
    Tags ||--o{ ArticleTags : "used in"
    Sources ||--o{ FetchLogs : "logged"
```

---

## 🔄 Luồng hoạt động chi tiết

```mermaid
flowchart TD
    START([⏰ Hangfire Trigger\nMỗi 30 phút]) --> FETCH

    FETCH["1️⃣ FetchJob chạy\nLấy danh sách Sources active"] --> RSS

    RSS["2️⃣ Parse RSS/API\nLấy items mới"] --> DEDUP

    DEDUP{"3️⃣ Duplicate?\nKiểm tra URL hash"} -->|Trùng| SKIP[Bỏ qua]
    DEDUP -->|Mới| CLASSIFY

    CLASSIFY["4️⃣ AI Classify\nXác định Category"] --> SUMMARIZE

    SUMMARIZE["5️⃣ AI Summarize\nTóm tắt + Key Points\n+ Sentiment + Score"] --> SAVE

    SAVE["6️⃣ Lưu DB\nArticles + AiSummaries\n+ Tags"] --> LOG

    LOG["7️⃣ FetchLog\nGhi kết quả"] --> NOTIFY

    NOTIFY["8️⃣ SignalR Push\nNotify Frontend"] --> END([✅ Hoàn thành])
```

---

## 📦 Cấu trúc thư mục dự án

```
NewsHub/
├── src/
│   ├── NewsHub.API/              # ASP.NET Core Web API
│   │   ├── Controllers/
│   │   │   ├── ArticlesController.cs
│   │   │   ├── VideosController.cs
│   │   │   ├── SourcesController.cs
│   │   │   └── CategoriesController.cs
│   │   ├── Hubs/
│   │   │   └── NewsHub.cs        # SignalR Hub
│   │   └── Program.cs
│   │
│   ├── NewsHub.Core/             # Domain & Interfaces
│   │   ├── Entities/
│   │   ├── Interfaces/
│   │   └── DTOs/
│   │
│   ├── NewsHub.Infrastructure/   # EF Core, Repositories
│   │   ├── Data/
│   │   ├── Repositories/
│   │   └── Migrations/
│   │
│   ├── NewsHub.Worker/           # Background Jobs (Hangfire)
│   │   ├── Jobs/
│   │   │   ├── RssFetchJob.cs
│   │   │   ├── YouTubeFetchJob.cs
│   │   │   └── AiProcessJob.cs
│   │   └── Services/
│   │       ├── RssReaderService.cs
│   │       ├── DuplicateCheckerService.cs
│   │       └── AiService.cs
│   │
│   └── NewsHub.Web/              # Next.js Frontend
│       ├── app/
│       │   ├── page.tsx           # Home Dashboard
│       │   ├── [category]/
│       │   ├── videos/
│       │   └── admin/
│       ├── components/
│       │   ├── NewsCard.tsx
│       │   ├── VideoCard.tsx
│       │   ├── Sidebar.tsx
│       │   ├── AiSummaryPanel.tsx
│       │   └── FilterBar.tsx
│       └── lib/
│           └── api.ts
│
├── docker-compose.yml
└── README.md
```

---

## 🗓️ KẾ HOẠCH SPRINT CHI TIẾT

---

### 📋 Sprint 0 – Khởi động & Setup (3 ngày)

> [!IMPORTANT]
> Sprint này là nền tảng. Phải hoàn thành trước khi bắt đầu Sprint 1.

**Mục tiêu:** Dựng môi trường, cấu hình repo, database, Docker

| Task | Mô tả | Effort |
|------|-------|--------|
| S0-01 | Tạo Git repo, cấu trúc solution `.sln` | 2h |
| S0-02 | Setup Docker Compose: PostgreSQL + pgAdmin | 2h |
| S0-03 | Tạo project `NewsHub.API` (ASP.NET Core 8) | 1h |
| S0-04 | Tạo project `NewsHub.Core` (class library) | 1h |
| S0-05 | Tạo project `NewsHub.Infrastructure` (EF Core) | 1h |
| S0-06 | Tạo project `NewsHub.Worker` (Worker Service) | 1h |
| S0-07 | Tạo project `NewsHub.Web` (Next.js 14) | 1h |
| S0-08 | Cấu hình `.env` files, secrets management | 1h |
| S0-09 | Viết `README.md` + hướng dẫn chạy local | 1h |

**Deliverable:** `docker-compose up` chạy được, tất cả project compile

---

### 🏗️ Sprint 1 – Database & Core Domain (5 ngày)

**Mục tiêu:** Thiết kế và tạo toàn bộ schema database, seed data ban đầu

| Task | Mô tả | Effort |
|------|-------|--------|
| S1-01 | Tạo Entity: `Category`, `Source`, `Article` | 3h |
| S1-02 | Tạo Entity: `Video`, `Tag`, `ArticleTag` | 2h |
| S1-03 | Tạo Entity: `AiSummary`, `FetchLog` | 2h |
| S1-04 | Cấu hình `DbContext` + Fluent API relationships | 3h |
| S1-05 | Tạo Migration & apply lên DB | 2h |
| S1-06 | Seed data: 5 Categories mặc định | 1h |
| S1-07 | Seed data: 15+ Sources RSS ban đầu | 3h |
| S1-08 | Tạo Repository interfaces & base repository | 3h |
| S1-09 | Unit of Work pattern | 2h |
| S1-10 | Viết Integration Tests cho DB | 2h |

**Deliverable:** DB schema hoàn chỉnh, seed data chạy được

---

### 📡 Sprint 2 – RSS Fetcher & YouTube API (7 ngày)

**Mục tiêu:** Hệ thống tự động lấy dữ liệu từ RSS và YouTube

#### 2A – RSS Reader (3 ngày)

| Task | Mô tả | Effort |
|------|-------|--------|
| S2-01 | Cài `System.ServiceModel.Syndication` / `CodeHollow.FeedReader` | 1h |
| S2-02 | `RssReaderService`: parse RSS → `ArticleDto` | 4h |
| S2-03 | Xử lý đặc thù từng nguồn (VnExpress, TuoiTre...) | 3h |
| S2-04 | `DuplicateCheckerService`: hash URL + title | 3h |
| S2-05 | `RssFetchJob` Hangfire: chạy mỗi 30 phút | 2h |
| S2-06 | Viết vào `FetchLog` sau mỗi lần fetch | 1h |

#### 2B – YouTube API (4 ngày)

| Task | Mô tả | Effort |
|------|-------|--------|
| S2-07 | Đăng ký Google Cloud, lấy YouTube API key | 1h |
| S2-08 | `YouTubeService`: search videos theo keyword | 4h |
| S2-09 | `YouTubeService`: lấy videos từ channel cụ thể | 3h |
| S2-10 | `YouTubeFetchJob` Hangfire: chạy mỗi 2 giờ | 2h |
| S2-11 | Lưu Video entity vào DB | 2h |
| S2-12 | Xử lý quota limit YouTube API | 2h |

> [!WARNING]
> YouTube Data API có quota 10,000 units/ngày. Cần cache kết quả và tối ưu query để không vượt quota.

**Deliverable:** Hệ thống tự động fetch tin từ 15+ nguồn RSS + YouTube

---

### 🤖 Sprint 3 – AI Processing (6 ngày)

**Mục tiêu:** Tích hợp OpenAI để phân loại, tóm tắt, scoring bài viết

| Task | Mô tả | Effort |
|------|-------|--------|
| S3-01 | Cài `OpenAI` SDK cho .NET | 1h |
| S3-02 | Thiết kế system prompt cho **phân loại** category | 3h |
| S3-03 | Thiết kế system prompt cho **tóm tắt** + key points | 4h |
| S3-04 | Thiết kế prompt phân tích **sentiment** (tích cực/tiêu cực/trung lập) | 2h |
| S3-05 | Thiết kế prompt tính **Useful Score** (0-10) | 2h |
| S3-06 | Thiết kế prompt trích xuất **Tags/Keywords** | 2h |
| S3-07 | `AiService`: xử lý batch (gộp nhiều bài / API call) | 4h |
| S3-08 | `AiProcessJob` Hangfire: chạy sau khi fetch xong | 2h |
| S3-09 | Lưu `AiSummary` vào DB | 2h |
| S3-10 | Xử lý rate limit + retry logic (Polly) | 3h |
| S3-11 | Tính toán chi phí ước tính, cài token budget | 2h |

> [!TIP]
> Dùng `gpt-4o-mini` cho phân loại và tóm tắt ngắn để tiết kiệm chi phí. Chỉ dùng `gpt-4o` cho các tính năng phân tích sâu.

**Deliverable:** Mỗi bài mới được phân loại + tóm tắt tự động trong vòng 5 phút sau khi fetch

---

### 🌐 Sprint 4 – Backend API (5 ngày)

**Mục tiêu:** Xây dựng REST API đầy đủ cho Frontend tiêu thụ

| Task | Mô tả | Effort |
|------|-------|--------|
| S4-01 | `GET /api/articles` – lấy danh sách, có filter + pagination | 4h |
| S4-02 | `GET /api/articles/{id}` – chi tiết bài + AI summary | 2h |
| S4-03 | `GET /api/articles/trending` – bài trending | 2h |
| S4-04 | `GET /api/videos` – danh sách video | 2h |
| S4-05 | `GET /api/categories` – danh sách category | 1h |
| S4-06 | `GET /api/sources` – quản lý nguồn tin | 2h |
| S4-07 | `POST/PUT/DELETE /api/sources` – CRUD nguồn | 3h |
| S4-08 | `GET /api/stats` – thống kê tổng quan | 2h |
| S4-09 | `GET /api/fetch-logs` – lịch sử fetch | 1h |
| S4-10 | Cấu hình Swagger/OpenAPI | 1h |
| S4-11 | Cấu hình CORS cho Next.js dev | 1h |
| S4-12 | SignalR Hub: push real-time khi có tin mới | 3h |
| S4-13 | Caching với Redis hoặc Memory Cache | 3h |

**Deliverable:** API đầy đủ, documented, có real-time push

---

### 🎨 Sprint 5 – Frontend Dashboard (8 ngày)

**Mục tiêu:** Xây dựng giao diện đẹp, responsive, real-time

#### 5A – Setup & Layout (2 ngày)

| Task | Mô tả | Effort |
|------|-------|--------|
| S5-01 | Cài Tailwind CSS, shadcn/ui, Lucide icons | 2h |
| S5-02 | Layout chính: Sidebar + Header + Main | 4h |
| S5-03 | Dark/Light mode toggle | 2h |
| S5-04 | Responsive mobile layout | 3h |

#### 5B – Trang chính & Cards (3 ngày)

| Task | Mô tả | Effort |
|------|-------|--------|
| S5-05 | `NewsCard` component: ảnh, tiêu đề, source, thời gian | 3h |
| S5-06 | `VideoCard` component: thumbnail, embed-ready | 2h |
| S5-07 | `AiSummaryBadge`: hiện sentiment + useful score | 2h |
| S5-08 | Trang Home: Hero news + danh sách theo category | 4h |
| S5-09 | Trang Category: lọc theo nhóm | 3h |
| S5-10 | Trang Video: grid YouTube cards | 2h |

#### 5C – Tính năng nâng cao (3 ngày)

| Task | Mô tả | Effort |
|------|-------|--------|
| S5-11 | Search bar: tìm theo tiêu đề, tag | 3h |
| S5-12 | Filter: theo thời gian, nguồn, sentiment | 3h |
| S5-13 | AI Summary Panel: hiện tóm tắt khi hover/click | 3h |
| S5-14 | Real-time toast: thông báo tin mới qua SignalR | 3h |
| S5-15 | Infinite scroll / pagination | 2h |
| S5-16 | Trang Admin: quản lý Sources, trigger fetch thủ công | 4h |

**Deliverable:** Giao diện hoàn chỉnh, đẹp như mockup tham khảo

---

### 🚀 Sprint 6 – Polish, Testing & Deployment (5 ngày)

**Mục tiêu:** Hoàn thiện, kiểm thử và triển khai

#### 6A – Testing (2 ngày)

| Task | Mô tả | Effort |
|------|-------|--------|
| S6-01 | Unit tests: `RssReaderService`, `DuplicateChecker` | 3h |
| S6-02 | Unit tests: `AiService` (mock OpenAI) | 2h |
| S6-03 | Integration tests: API endpoints | 3h |
| S6-04 | E2E test: luồng fetch → AI → hiển thị | 2h |

#### 6B – Performance & Security (2 ngày)

| Task | Mô tả | Effort |
|------|-------|--------|
| S6-05 | Thêm DB indexes cho các trường hay query | 2h |
| S6-06 | API rate limiting | 1h |
| S6-07 | Compress images, lazy loading Frontend | 2h |
| S6-08 | Bảo vệ Admin routes (Basic auth hoặc JWT) | 3h |
| S6-09 | Environment variables kiểm tra lại | 1h |

#### 6C – Deployment (1 ngày)

| Task | Mô tả | Effort |
|------|-------|--------|
| S6-10 | Hoàn thiện `docker-compose.yml` production | 2h |
| S6-11 | Viết `Dockerfile` cho API và Worker | 2h |
| S6-12 | Viết `Dockerfile` cho Next.js | 1h |
| S6-13 | Health checks + logging (Serilog) | 2h |
| S6-14 | Deploy lên VPS / Railway / Render | 2h |

**Deliverable:** Hệ thống chạy production, tự động fetch mỗi 30 phút

---

## 📊 Tổng quan Timeline

```mermaid
flowchart LR
    S0["Sprint 0\n3 ngày\n🏗️ Setup"] --> S1
    S1["Sprint 1\n5 ngày\n🗄️ Database"] --> S2
    S2["Sprint 2\n7 ngày\n📡 Fetcher"] --> S3
    S3["Sprint 3\n6 ngày\n🤖 AI"] --> S4
    S4["Sprint 4\n5 ngày\n🌐 API"] --> S5
    S5["Sprint 5\n8 ngày\n🎨 Frontend"] --> S6
    S6["Sprint 6\n5 ngày\n🚀 Deploy"]
```

| Sprint | Tên | Thời gian | Tổng effort |
|--------|-----|-----------|-------------|
| 0 | Setup & Khởi động | 3 ngày | ~12h |
| 1 | Database & Domain | 5 ngày | ~23h |
| 2 | RSS + YouTube Fetcher | 7 ngày | ~28h |
| 3 | AI Processing | 6 ngày | ~27h |
| 4 | Backend API | 5 ngày | ~27h |
| 5 | Frontend Dashboard | 8 ngày | ~40h |
| 6 | Polish & Deploy | 5 ngày | ~25h |
| **Tổng** | | **~39 ngày** | **~182h** |

---

## 📌 Danh sách nguồn RSS tích hợp ban đầu

### 🇻🇳 Báo trong nước

| Báo | RSS URL |
|-----|---------|
| VnExpress – Tổng hợp | `https://vnexpress.net/rss/tin-moi-nhat.rss` |
| VnExpress – Công nghệ | `https://vnexpress.net/rss/khoa-hoc-cong-nghe.rss` |
| VnExpress – Kinh doanh | `https://vnexpress.net/rss/kinh-doanh.rss` |
| Tuổi Trẻ | `https://tuoitre.vn/rss/tin-moi-nhat.rss` |
| Thanh Niên | `https://thanhnien.vn/rss/home.rss` |
| VietnamNet | `https://vietnamnet.vn/rss/thoi-su.rss` |
| Báo Chính phủ | `https://baochinhphu.vn/rss` |

### 🌍 Tin quốc tế / Công nghệ

| Nguồn | RSS URL |
|-------|---------|
| TechCrunch | `https://techcrunch.com/feed/` |
| The Verge | `https://www.theverge.com/rss/index.xml` |
| Ars Technica | `https://feeds.arstechnica.com/arstechnica/index` |
| Hacker News | `https://hnrss.org/frontpage` |
| MIT Tech Review | `https://www.technologyreview.com/feed/` |
| Wired | `https://www.wired.com/feed/rss` |
| BBC Technology | `http://feeds.bbci.co.uk/news/technology/rss.xml` |

### 🎬 YouTube Channels

| Kênh | Nội dung |
|------|---------|
| Fireship | Lập trình ngắn, AI tools |
| Traversy Media | Web development |
| AI Explained | AI news & research |
| VnExpress TV | Tin tức Việt Nam |
| Có Gì Hot | Tech Việt Nam |

---

## 🔧 Tech Stack chi tiết

| Thành phần | Công nghệ | Phiên bản |
|------------|-----------|-----------|
| Frontend | Next.js + TypeScript | 14+ |
| UI Library | shadcn/ui + Tailwind CSS | Latest |
| Backend | ASP.NET Core Web API | .NET 8 |
| ORM | Entity Framework Core | 8.x |
| Database | PostgreSQL | 16 |
| Job Scheduler | Hangfire + Hangfire.PostgreSql | 1.8+ |
| RSS Parser | CodeHollow.FeedReader | Latest |
| YouTube | Google.Apis.YouTube.v3 | Latest |
| AI | OpenAI .NET SDK | Latest |
| Real-time | SignalR | Built-in .NET 8 |
| Resilience | Polly | 8.x |
| Logging | Serilog + Seq | Latest |
| Containerization | Docker + Docker Compose | Latest |

---

## 💡 Ghi chú quan trọng

> [!CAUTION]
> **Bản quyền nội dung**: Chỉ lưu title, description ngắn, URL gốc và ảnh thumbnail. Không sao chép toàn bộ nội dung bài báo. Với video, chỉ lưu YouTube embed link.

> [!NOTE]
> **Thứ tự ưu tiên**: Nếu thời gian hạn chế, có thể bỏ qua Sprint 6 phần Testing chi tiết và deploy đơn giản bằng `docker-compose up` trên VPS.

> [!TIP]
> **Bắt đầu với MVP**: Chạy được Sprint 0–4 là đã có hệ thống backend hoạt động đầy đủ. Sprint 5 có thể làm song song bởi người khác.

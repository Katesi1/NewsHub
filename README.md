# 🗞️ NewsHub – Smart News Aggregator

> Hệ thống tự động thu thập, lọc, tóm tắt và hiển thị tin tức đa nguồn với AI.

## 🏗️ Cấu trúc dự án

```
NewsHub/
├── src/
│   ├── NewsHub.API/           # ASP.NET Core Web API + SignalR
│   ├── NewsHub.Core/          # Domain entities & interfaces
│   ├── NewsHub.Infrastructure/# EF Core, repositories, DbContext
│   ├── NewsHub.Worker/        # Hangfire background jobs
│   └── NewsHub.Web/           # Next.js 14 frontend
├── docker-compose.yml
├── .env.example
└── README.md
```

## ⚙️ Yêu cầu hệ thống

- .NET SDK 9.0+
- Node.js 22+
- Docker Desktop
- PostgreSQL 16 (via Docker)

## 🚀 Khởi chạy

### 1. Clone & cấu hình

```bash
git clone <repo-url>
cd NewsHub
cp .env.example .env
# Chỉnh sửa .env với API keys thực
```

### 2. Khởi động Database

```bash
docker-compose up -d postgres pgadmin
```

- PostgreSQL: `localhost:5432`
- pgAdmin: `http://localhost:5050` (admin@newshub.dev / admin123)

### 3. Apply Database Migration

```bash
dotnet ef database update --project src/NewsHub.Infrastructure --startup-project src/NewsHub.API
```

### 4. Chạy Backend API

```bash
dotnet run --project src/NewsHub.API
# API: http://localhost:5000
# Swagger: http://localhost:5000/swagger
# Hangfire: http://localhost:5000/hangfire
```

### 5. Chạy Frontend

```bash
cd src/NewsHub.Web
npm install
npm run dev
# Frontend: http://localhost:3000
```

## 📋 Các nhóm tin tức

| Nhóm | Nội dung |
|------|----------|
| 🤖 Technology | AI, phần mềm, IT, thiết bị |
| 🇻🇳 Vietnam News | Báo trong nước |
| 🌍 World News | Tin quốc tế |
| 💼 Business | Kinh tế, tài chính |
| 🎬 Video & Learning | YouTube, hướng dẫn |

## 🔧 Tech Stack

- **Frontend**: Next.js 14 + TypeScript + Tailwind CSS + shadcn/ui
- **Backend**: ASP.NET Core 9 Web API
- **Database**: PostgreSQL 16 + EF Core 9
- **Jobs**: Hangfire 1.8
- **AI**: OpenAI API (gpt-4o-mini)
- **RSS**: CodeHollow.FeedReader
- **Real-time**: SignalR


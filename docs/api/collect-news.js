export default async function handler(req, res) {
  const allowedOrigin = "https://katesi1.github.io";
  const origin = req.headers.origin || "";
  if (origin !== allowedOrigin) {
    res.setHeader("Access-Control-Allow-Origin", allowedOrigin);
    return res.status(403).json({ ok: false, message: "Origin không được phép." });
  }
  res.setHeader("Access-Control-Allow-Origin", allowedOrigin);
  res.setHeader("Vary", "Origin");
  res.setHeader("Access-Control-Allow-Methods", "POST, OPTIONS");
  res.setHeader("Access-Control-Allow-Headers", "Content-Type");
  if (req.method === "OPTIONS") return res.status(204).end();
  if (req.method !== "POST") return res.status(405).json({ ok: false, message: "Chỉ hỗ trợ POST." });

  const token = process.env.GITHUB_TOKEN;
  if (!token) return res.status(503).json({ ok: false, message: "API chưa được cấu hình GITHUB_TOKEN trên Vercel." });

  try {
    const response = await fetch("https://api.github.com/repos/Katesi1/NewsHub/actions/workflows/update-news.yml/dispatches", {
      method: "POST",
      headers: {
        "Accept": "application/vnd.github+json",
        "Authorization": `Bearer ${token}`,
        "X-GitHub-Api-Version": "2022-11-28",
        "Content-Type": "application/json",
        "User-Agent": "NewsHub-Collector"
      },
      body: JSON.stringify({ ref: "main" })
    });
    if (response.status !== 204) {
      const detail = await response.text();
      return res.status(502).json({ ok: false, message: "GitHub chưa nhận yêu cầu thu thập.", detail: detail.slice(0, 500) });
    }
    return res.status(202).json({ ok: true, message: "Đã gửi yêu cầu thu thập tin. Workflow đang chạy trên GitHub Actions." });
  } catch (error) {
    return res.status(500).json({ ok: false, message: "Không thể kết nối GitHub.", detail: String(error).slice(0, 300) });
  }
}

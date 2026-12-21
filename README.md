# Mỗi Ngày Một Điều Hay — NewsHub

Website tổng hợp tin tức và kiến thức hữu ích cho cộng đồng Việt Nam. Ưu tiên pháp luật, văn bản mới và chính sách có ảnh hưởng trực tiếp đến người dân.

## Website

- Source code: https://github.com/Katesi1/NewsHub
- GitHub Pages dự kiến: https://katesi1.github.io/NewsHub/

## Bản tin hoạt động thế nào?

1. GitHub Actions chạy 3 lần/ngày theo giờ Việt Nam (05:30, 11:30, 17:30).
2. Script đọc RSS từ các nguồn báo chí và nguồn công báo.
3. Tin được loại trùng theo URL, phân loại theo nhóm chủ đề và gắn tag theo từ khóa.
4. Dữ liệu chỉ lưu tiêu đề, mô tả ngắn từ RSS, đường dẫn gốc, nguồn và ngày đăng.
5. Website đọc `docs/data/news.json`; người dùng tìm kiếm, lọc chủ đề và sao chép bản nháp Facebook.

Có thể chạy cập nhật thủ công trong tab **Actions → Update daily news → Run workflow**.


## Công cụ biên tập Facebook

- **Biên tập & sao chép:** mở một tin, chỉnh tiêu đề/nội dung/nguồn/tag rồi sao chép bài đăng.
- **Viết bài:** tạo bài viết thủ công khi muốn đăng thông báo hoặc nội dung cộng đồng.
- **Lưu bản nháp:** lưu trong localStorage của trình duyệt hiện tại; không đồng bộ qua máy khác và có thể mất khi xóa dữ liệu trình duyệt.
- **Trợ lý AI:** nút “Tạo prompt cho ChatGPT” sao chép yêu cầu biên tập có quy tắc kiểm chứng và mở ChatGPT trong tab mới. Dán prompt vào cuộc trò chuyện để AI hỗ trợ. Phiên bản này không gọi API và không yêu cầu lưu API key.
- **Responsive:** bố cục một cột trên điện thoại; trình biên tập dạng panel toàn màn hình để dễ thao tác cảm ứng.

AI chỉ hỗ trợ diễn đạt, cấu trúc và phát hiện chỗ thiếu dữ liệu. AI không phải nguồn xác minh. Người biên tập phải kiểm tra văn bản gốc, nguồn và quyền sử dụng nội dung trước khi đăng.

## Nhóm nội dung

- Pháp luật – Chính sách (ưu tiên): văn bản mới, luật, nghị định, thông tư, chính sách.
- Đời sống – Xã hội.
- Kinh tế.
- Công nghệ – AI.
- Thế giới.

Tag được gắn tự động theo từ khóa, ví dụ: `#LuatMoi`, `#NghiDinh`, `#ThongTu`, `#ChinhSachMoi`, `#Thue`, `#BaoHiem`, `#LaoDong`, `#DatDai`, `#GiaoThong`, `#GiaoDuc`, `#YTe`, `#CongNghe`, `#CanhBao`.

## Nguồn RSS đang cấu hình

- Công báo điện tử Chính phủ — văn bản mới và số công báo mới.
- Báo Thanh Niên — pháp luật, thời sự, công nghệ.
- VnExpress — pháp luật, tin mới.
- Báo Điện tử Chính phủ.
- Bnews — truyền thông chính sách, kinh tế Việt Nam.

Nguồn RSS có thể thay đổi cấu trúc, ngừng cung cấp hoặc giới hạn cách sử dụng. Hệ thống ghi nhận nguồn và liên kết bài gốc; cần tuân thủ điều khoản của từng nhà cung cấp.

## Thiết lập GitHub Pages lần đầu

1. Mở repository **Settings → Pages**.
2. Chọn **Build and deployment → Source: GitHub Actions**.
3. Mở tab **Actions**, chạy workflow **Deploy NewsHub to GitHub Pages** nếu chưa tự chạy.
4. Khi deployment thành công, truy cập URL Pages ở trên.

Nếu Pages không hiển thị, kiểm tra trạng thái workflow trong tab Actions và quyền Pages của repository.

## Chạy cập nhật RSS trên máy cá nhân

Yêu cầu Python 3.12+, không cần cài thư viện ngoài:

```bash
python scripts/fetch_news.py
```

Dữ liệu sẽ được ghi vào `docs/data/news.json`.

## Nguyên tắc biên tập và kiểm chứng

- RSS là đầu mối phát hiện tin, không phải căn cứ pháp lý cuối cùng.
- Với tin pháp luật, phải mở văn bản gốc để kiểm tra số hiệu, cơ quan ban hành, ngày ban hành, ngày hiệu lực, tình trạng còn hiệu lực và đối tượng áp dụng.
- Phân biệt rõ văn bản dự thảo, văn bản đã ban hành và văn bản đã có hiệu lực.
- Bản nháp Facebook chỉ là phần tóm lược từ dữ liệu RSS; không được coi là nội dung tư vấn pháp lý.
- Không sao chép toàn văn bài báo. Luôn dẫn nguồn và liên kết bài gốc; kiểm tra quyền sử dụng ảnh/video trước khi đăng.
- Không tự động đăng lên Facebook trong phiên bản này. Người biên tập đọc, kiểm chứng và duyệt nội dung trước khi chia sẻ.

## Cấu trúc hiện tại

```
docs/                  # Website tĩnh cho GitHub Pages
  index.html
  styles.css
  app.js
  data/news.json
scripts/
  fetch_news.py         # RSS fetcher, phân loại, gắn tag
.github/workflows/
  update-news.yml       # Cập nhật dữ liệu 3 lần/ngày
  deploy-pages.yml      # Deploy website
src/                   # Nền tảng ASP.NET Core hiện có, tiếp tục phát triển sau
```

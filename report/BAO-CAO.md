# Tóm tắt

GraphLab là ứng dụng desktop trực quan hoá từng bước chạy của ba thuật toán trên đồ
thị: Dijkstra, A\* và Ford–Fulkerson. Khác với một công cụ vẽ đồ thị thông thường, mỗi
thay đổi trạng thái trong lúc thuật toán chạy ở đây được ghi thành một đối tượng hoàn
tác được, nên người dùng tua lui, tua tới và phát lại toàn bộ quá trình như một đoạn
phim; mỗi bước cũng tự mô tả hành động của nó.

Đồ án dùng bốn mẫu thiết kế (Command, Observer, Strategy, Factory) và một kiến trúc bốn
tầng trong đó tầng miền không tham chiếu giao diện. Ba thuật toán chia sẻ một mô hình đồ
thị duy nhất, `GraphEdge → WeightedEdge → FlowEdge`; Ford–Fulkerson dựng mạng thặng dư
riêng cho mỗi lần chạy thay vì sửa đồ thị đã nạp.

Kết quả gồm 134 ca kiểm thử (0 thất bại, chia 79/55 giữa hai thành viên), 12 quy tắc
nghiệp vụ có ca kiểm thử riêng, sơ đồ lớp 72 kiểu đồng bộ với mã theo ba chiều (kiểu,
thành viên, hai đầu quan hệ), và một tệp thực thi duy nhất chạy được trên máy không cài
.NET.

{{PAGEBREAK}}

# Phần I — Phân tích và xây dựng lớp

{{PART1}}

{{PAGEBREAK}}

# Phần II — Thiết kế hệ thống

{{PART2}}

{{PAGEBREAK}}

# Phần III — Mẫu thiết kế

{{PART3}}

{{PAGEBREAK}}

# Phần IV — Nguyên lý lập trình hướng đối tượng

{{PART4}}

{{PAGEBREAK}}

# Phần V — Cài đặt, đóng gói và kiểm thử

{{PART5}}

{{PART5AI}}

{{PAGEBREAK}}

# Phụ lục A — Đối chiếu 20 dòng yêu cầu

Bảng dưới đây ánh xạ từng dòng của bảng chấm tới minh chứng trong báo cáo và mã nguồn.
Cột **Mức** phân biệt hai tình trạng: *đầy đủ* (chứng minh ngay trong báo cáo) và *một
phần* (có cài đặt nhưng không trọn như văn bản đề bài); chỗ nào "một phần" thì ghi rõ lý
do.

| # | Yêu cầu | Minh chứng | Mức |
|---|---|---|---|
| 1 | Bài toán, tác nhân, ≥8 use case khớp hàm điều khiển | I.1–I.3; 8 bảng đặc tả; Hình H1; cổng 1 kiểm điểm vào code | Đầy đủ |
| 2 | ≥15 lớp thực thể + ý nghĩa thuộc tính | I.4: 15 lớp + 5 kiểu hỗ trợ, bảng thuộc tính từng lớp; tiêu chí "thực thể" và phân biệt 15 / 5 / 72 ở đầu I.4 | Đầy đủ |
| 3 | ≥8 quy tắc nghiệp vụ cài trong phương thức | I.5: BR1–BR12, mỗi quy tắc có nơi cài + ca kiểm thử; cổng 2 | Đầy đủ |
| 4 | Tách giao diện khỏi nghiệp vụ | I.6; cổng 5 (0 vi phạm); 134 ca chạy không khởi tạo Avalonia | Đầy đủ |
| 5 | Sơ đồ lớp ≥16 lớp đồng bộ code | II.2: Hình H3a–H3k (72 kiểu, tách theo gói để chữ đủ lớn khi in) + tiêu chí giữ lớp + bảng "bỏ nhóm thì mất gì"; cổng 4 kiểm kiểu + thành viên + quan hệ | Đầy đủ |
| 6 | Cài đúng các quan hệ | II.3: bảng 6 loại quan hệ, mỗi loại có ví dụ thật | Đầy đủ |
| 7 | ≥4 sơ đồ tuần tự/hoạt động khớp thứ tự gọi | II.4: H4, H5, H6, H7 — thứ tự khớp tên phương thức thật | Đầy đủ |
| 8 | Kiến trúc ≥3 tầng khớp package | II.1: bảng 4 tầng + chiều phụ thuộc; cổng 5 | Đầy đủ |
| 9 | ≥3 mẫu thiết kế + lý do | III.1: 4 mẫu + bảng "phương án đã loại" + 4 thứ cố ý không dùng | Đầy đủ |
| 10 | Vai trò từng lớp trong mẫu | III.2: 4 bảng participant ↔ lớp ↔ tệp | Đầy đủ |
| 11 | Cơ chế phối hợp (đa hình, ủy quyền, khởi tạo) | III.3: ba cơ chế + luồng phối hợp đầy đủ | Đầy đủ |
| 12 | Đánh giá hiệu quả + mở rộng trên code | III.4: 4 phép đo; mở rộng `GridLayout` +119 −2, `force` + lớp mới, 0 test cũ phải sửa | Đầy đủ |
| 13 | Đóng gói + trừu tượng hoá | IV.1: bảng che trạng thái; bảng "nơi kiểm quy tắc" | Đầy đủ |
| 14 | Kế thừa + đa hình, con thay được cha | IV.2: 4 cây kế thừa + 3 ca kiểm thử LSP (trong phạm vi hợp đồng lớp cha; tiền điều kiện BR5 của `ResidualNetwork.From` nêu riêng) | Đầy đủ |
| 15 | Mỗi lớp một nhiệm vụ, interface gọn, coding convention | IV.3: bảng nhiệm vụ; 6 giao diện ≤4 thành viên; bảng quy ước | Đầy đủ |
| 16 | Phụ thuộc qua interface, mở rộng không sửa cũ | IV.4: bảng phụ thuộc; đổi định dạng = 1 dòng; 4 factory | Đầy đủ |
| 17 | Đóng gói 1 tệp thực thi, chạy trên máy khác | V.1: `dist/GraphLab.App.exe` 47.5 MB, self-contained, chạy từ thư mục copy; cổng 6 | Đầy đủ |
| 18 | Dữ liệu mẫu + ≥20 test case | V.3: 134 ca (79/55) lấy từ `.trx`; 12 bộ dữ liệu mỗi bộ một vai trò | Đầy đủ |
| 19 | Ngoại lệ, cấu hình, Git ≥20 commit chia đều | V.4 ngoại lệ đầy đủ; cấu hình: **không cần** (lý do ở V.4); Git: 76 commit, `minhlol` 66 / Hùng 10 — cổng 7 đạt (Phụ lục D.3) | Đầy đủ |
| 20 | Báo cáo, README, kịch bản demo, Git, thuyết trình | Báo cáo + `docs/DEMO.md` + `docs/QA-BANK.md` (40 câu); Git: xem dòng 19 | Đầy đủ |

**Về hai dòng 19–20.** Hai dòng này từng bị đánh "một phần" khi lịch sử Git mới có 9
commit của Hùng; sau commit thứ 10 (`3d4611e`) chúng chuyển sang "đầy đủ". Cách con số
này đạt được, kể cả lần lịch sử bị chia hai tên hiển thị và việc gộp lại, được ghi ở
Phụ lục D.3.

{{PAGEBREAK}}

# Phụ lục B — Kết quả kiểm thử và cách kiểm lại

{{APPENDIXC}}

{{PAGEBREAK}}

# Phụ lục C — Kịch bản demo 10 phút

{{APPENDIXD}}

{{PAGEBREAK}}

# Phụ lục D — Phân công và hiểu chéo

{{APPENDIXE}}

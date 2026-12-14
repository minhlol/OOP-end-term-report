# Kế hoạch nâng cấp phần bố trí (chưa thực hiện)

Tài liệu này ghi lại phương án kỹ thuật cho phần **graph drawing** của GraphLab, và chi phí
của từng mảng nếu nhóm quyết định làm. **Không mảng nào dưới đây đã được cài đặt.** Bản nộp
hiện tại (nhánh `master`) có ba kiểu bố trí `radial`, `layered`, `force` sau
`ILayoutStrategy` / `LayoutFactory`, không dùng thư viện ngoài.

Ghi chú này nằm trên nhánh `docs/graph-drawing-plan` để không đụng vào bản nộp đang đóng
băng. Nó cố ý không nằm trong `report/` nên các cổng 1 và 8 (quét `report/**/*.md`) không
đọc tới.

## 1. Nhận xét về phương án đề xuất

Phương án được đề xuất là thay ba bố trí bằng một **bộ chọn bố trí theo cấu trúc đồ thị**
(tree → radial, DAG → layered, có chu trình → force), bổ sung **MDS + force-directed** cho đồ
thị tổng quát, và dùng **Microsoft Automatic Graph Layout (MSAGL)** làm thư viện bố trí.

Ba ý đầu là đúng và có thể chứng minh bằng số đo. Ý cuối (MSAGL) va vào bốn ràng buộc mà
báo cáo đang khẳng định:

| Ràng buộc hiện tại | Nơi khẳng định | MSAGL làm gì với nó |
|---|---|---|
| Bố trí **tất định**: cùng đồ thị ⇒ cùng toạ độ từng bit | V.1, `LayoutIsDeterministicBetweenRuns` | Bộ khởi tạo của bố trí lực dùng vị trí ngẫu nhiên, phải ghim seed mới tái lập được |
| **Không phụ thuộc thư viện ngoài** | Phần I, III, V | Thêm `PackageReference`, và bản tự chứa phải kèm DLL của MSAGL |
| `LayoutFactory` là danh sách duy nhất cho combo | III.4, `LayoutFactory.SupportedIds` | Vẫn giữ được, nhưng thêm một lớp vỏ nữa |
| Cổng 4: mọi kiểu trong `src/` phải có trong `diagrams/class-diagram.puml` | `check_evidence.py` | Thêm kiểu vỏ ⇒ sửa và vẽ lại sơ đồ lớp |

`Microsoft.Msagl` 1.1.6 có giấy phép MIT và không khai báo phụ thuộc trong nuspec, nên về
mặt kỹ thuật là dùng được. Vấn đề là chi phí giấy tờ và rủi ro khôi phục gói trên máy chấm.

## 2. Chi phí từng mảng (ước lượng, chưa đo)

| Mảng | Chi phí | Chạm vào đâu | Rủi ro |
|---|---|---|---|
| Bộ chọn `auto` theo cấu trúc đồ thị | 1,5–2 h | Một lớp thuần trong `Layout/`, một nhánh `LayoutFactory`, test, sơ đồ lớp, một đoạn báo cáo | Thấp. Không đổi kiến trúc, kiểm thử được không cần giao diện |
| Bộ chấm điểm giao cắt / độ dài cạnh | 1 h | Nâng `Crossings` trong `LayoutQualityTests` thành bộ chấm dùng chung, chạy trên 11 bộ dữ liệu, đưa bảng số đo vào V.1 | Thấp. Chỉ đổi báo cáo |
| Vỏ MSAGL làm bố trí thứ tư | 4–6 h | Lớp vỏ, ghim seed, nhánh factory, 4–5 test, sơ đồ, báo cáo | Cao: phá hai khẳng định ở bảng trên, thêm rủi ro `dotnet restore` ngoại tuyến |
| Tinh chỉnh tăng dần (giữ mental map) | 4–5 h | Thêm khái niệm bộ nhớ đệm bố trí theo đồ thị; sửa UC7 | Cao: UC7 hứa "đổi bố trí không đổi kết quả" |

Thêm một bố trí cũng cần sửa `Strategies` trong `tests/GraphLab.Tests/Layout/LayoutTests.cs`,
hiện đang viết cứng `{ "radial", "layered", "force" }`. Đây là thiếu sót có từ trước: bố trí
thứ tư sẽ **không** được bộ kiểm thử bất biến phủ, trừ khi danh sách đó được sửa.

## 3. Khuyến nghị

Nếu mở lại phần mã nguồn, làm **bộ chọn `auto` + bộ chấm điểm** (khoảng 3 h). Đó đúng là ý
của phương án, làm được trong khuôn khổ hiện có, và cho ra bảng số đo thay cho câu khẳng định
kiểu "bố trí này tốt hơn bố trí kia".

Không nên đưa MSAGL vào bản nộp đã qua cả 8 cổng. Báo cáo đang khẳng định điều ngược lại ở
ba chỗ, và hai trong số đó là tính chất dùng được để biện hộ khi vấn đáp.

## 4. Mốc

Bản nộp hiện tại đã đóng băng ở `30f0936` (112 ca kiểm thử, 8 cổng đạt, báo cáo 69 trang).
Tài liệu này chỉ là kế hoạch, không kèm mã nguồn.

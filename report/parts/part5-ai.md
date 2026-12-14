# V.7. Sử dụng AI có trách nhiệm

Mục này thuộc Phần V của báo cáo. Nội dung dưới đây nói đúng mức độ AI đã tham gia,
kèm cách nhóm kiểm chứng — theo yêu cầu của đề bài: *"nếu sử dụng AI => minh chứng sử
dụng AI có trách nhiệm"*.

## 1. Mức độ tham gia

**Phần lớn mã nguồn và bản thảo báo cáo được một trợ lý AI (GitHub Copilot) soạn
nháp dưới sự chỉ đạo của nhóm.** Nhóm không trình bày đây là công việc tự viết hoàn
toàn, và cũng không nêu một "tỉ lệ phần trăm" — không có cách đo khách quan cho con
số đó, nên nêu ra sẽ là một con số bịa.

Phân định trách nhiệm rõ ràng:

| Việc | Ai làm |
|---|---|
| Quyết định thiết kế (chọn 4 mẫu, 15 lớp thực thể, 12 quy tắc nghiệp vụ, phạm vi 8 use case, bỏ CLI/heap tự viết/Facade) | **Nhóm** — ghi lại thành cây quyết định có đánh số |
| Soạn mã nguồn, sơ đồ, bản thảo báo cáo | AI soạn nháp |
| Kiểm chứng: chạy, kiểm thử, đối chiếu, phát hiện lỗi | **Nhóm** |
| Chịu trách nhiệm trước hội đồng về từng dòng mã | **Nhóm** |

## 2. Cách kiểm chứng — không dựa vào lời khai

Mọi khẳng định kỹ thuật trong báo cáo phải truy được về một trong bốn nguồn máy kiểm:

1. **Bộ kiểm thử 111 ca** (`dotnet test`), số liệu lấy từ tệp `.trx`, không đếm tay.
2. **Tám cổng minh chứng** (`scripts/check_evidence.py`): điểm vào use case là thành
   viên thật của lớp; BR01–BR12 mỗi quy tắc có ca kiểm thử; số ca và phân chia lấy
   từ `.trx`; sơ đồ lớp khớp mã theo **kiểu, thành viên và hai đầu quan hệ**; Core
   không tham chiếu Avalonia; không có đường dẫn tuyệt đối; số commit; ảnh được
   tham chiếu phải tồn tại.
3. **Sơ đồ và hình sinh bằng script**, không chụp tay: `class-diagram.puml` do
   PlantUML render, ảnh giao diện do chính chương trình render qua `--render`.
4. **Đối chiếu thủ công** những gì máy không kiểm được — ví dụ: cổng 4 chỉ kiểm tên
   kiểu và hai đầu quan hệ, **không** kiểm ngữ nghĩa quan hệ; nhóm đã rà 90 quan hệ
   và sửa 5 chỗ sai (một phụ thuộc thừa, một mũi tên ngược chiều, một phụ thuộc đặt
   sai từ giao diện xuống lớp cụ thể, một hợp thành thực chất là liên kết, và một
   phụ thuộc còn thiếu). Đây là **ghi chép rà tay của nhóm**: không có tệp log hay
   commit riêng nào ghi lại năm chỗ đã sửa, nên báo cáo nêu đúng như vậy thay vì dẫn
   một minh chứng máy không tồn tại.

## 3. Những chỗ AI làm sai và nhóm phát hiện

Đây là phần quan trọng nhất của mục này: nó cho thấy việc kiểm chứng có tác dụng
thật, không phải hình thức.

1. **Dữ liệu A\* đầu tiên không chứng minh được gì.** Bản nháp đặt nguồn và đích ở
   hai góc đối diện của lưới 5×4. Nhóm kiểm bằng mô phỏng: mọi đỉnh đều nằm trên một
   đường đơn điệu, nên `f` bằng nhau ở khắp nơi và A\* chốt đúng 20 đỉnh như Dijkstra
   (chênh lệch 0). Phát hiện này khiến kết luận "A\* cắt được đỉnh" suýt thành sai.
   Nhóm đổi sang cặp `00 → 04`: Dijkstra chốt 11, A\* chốt 5, cùng chi phí 400.
2. **Nhãn luồng bị thiếu ở cạnh không được đẩy.** Ca kiểm thử đối chiếu từng cạnh cho
   thấy cạnh chưa từng nằm trên đường tăng luồng không có nhãn, nên canvas vẽ trọng số
   `0` — vô nghĩa trên mạng luồng. Sửa: ghi nhãn `0/sức chứa` cho mọi cạnh ngay khi
   bắt đầu chạy.
3. **Bố trí phân tầng bị lật ngược.** Mức 0 (nguồn) được vẽ ở đáy. Ca kiểm thử
   `LayeredPutsSourceAboveItsNeighbours` bắt được.
4. **Sơ đồ lớp sai cú pháp PlantUML** (`record` không phải từ khoá). Cổng 4 báo ĐẠT vì
   nó chỉ so khớp văn bản; lỗi chỉ lộ ra khi thật sự render ra ảnh.
5. **Lỗi mã hoá ký tự.** Một lệnh ghi tệp của công cụ chuyển `"Hùng"` thành `"HÃ¹ng"`,
   làm 6 ca kiểm thử mất `Trait("Owner")`, tức là mất dấu vết phân công. Phát hiện nhờ
   cổng 3 báo lệch giữa tổng số ca và số ca có chủ.

Năm lỗi trên đều là lỗi **của bản nháp do AI soạn**, được phát hiện bằng chính bộ
công cụ nhóm dựng. Nhóm ghi lại vì đó là bằng chứng trung thực nhất về cách AI được
dùng: như công cụ soạn thảo, không phải nguồn chân lý.

## 4. Giới hạn

- Báo cáo **không** dùng AI để sinh dữ liệu thực nghiệm: mọi con số thời gian, số đỉnh
  chốt, số ca kiểm thử đều lấy từ lần chạy được ghi lại.
- Nhóm **không** dùng AI để tạo ra kết quả rồi suy ngược ra thiết kế.
- Những gì AI không kiểm được thì nhóm kiểm tay: ngữ nghĩa quan hệ UML, tính hợp lý
  của bộ dữ liệu, và việc mỗi thành viên phải giải thích được mô-đun của người kia.

## 5. Cam kết

Cả hai thành viên đọc lại và chịu trách nhiệm về toàn bộ mã nguồn trong kho, kể cả
những tệp do AI soạn nháp. Trong buổi vấn đáp, nhóm chấp nhận bị yêu cầu giải thích
bất kỳ đoạn mã nào, và sẽ không dùng câu "phần đó do AI viết" như một lời biện hộ.

## 6. Lần kiểm chứng độc lập của Hùng

Chạy lại toàn bộ trên máy thứ hai (Windows 11, .NET SDK 10.0.405) ngày 14–15/12/2026 bằng
`scripts\get-numbers.ps1 -Save`. Kết quả: `dotnet build` 0 lỗi; `dotnet test` **111 ca,
0 thất bại**; `check_evidence.py` báo **8 PASS · 0 FAIL** sau commit thứ 10 của tôi
(`3d4611e`) — trước đó, khi tôi mới có 9 commit, cổng 7 là cổng duy nhất chưa đạt, và
nhóm ghi đúng như vậy. Số liệu lần chạy trên máy tôi nằm ở `docs/evidence/numbers.txt`.

Đối chiếu tay ba khẳng định dễ sai nhất trong báo cáo:

| Khẳng định | Kiểm bằng | Kết quả |
|---|---|---|
| A\* chốt ít đỉnh hơn Dijkstra trên `grid-consistent` `00 → 04` | chạy cả hai, đọc `ShortestPathRun.SettledCount` | **5** so với **11** |
| BR7 từ chối trước khi ghi bước nào | mở `grid-inconsistent` + A\* + Euclid, xem `recorder.Count` | 0 bước |
| BR9 nạp lỗi không thay đồ thị đang mở | nạp `small-weighted`, rồi nạp `malformed.csv` | đồ thị cũ còn nguyên |

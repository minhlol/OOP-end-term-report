## E.1. Phân công theo mô-đun

| Mảng | Đinh Thế Minh (202418942) | Đoàn Việt Hùng (202418910) |
|---|---|---|
| Mã nguồn | `Model`, `Steps`, `Persistence`, `Services` | `Algorithms`, `Layout`, `App` (View/ViewModel/Control) |
| Kiểm thử | 58 ca: Model, Persistence, Steps, hình học vẽ, chất lượng bố trí | 47 ca: Algorithms, Layout, Service, hình học vẽ |
| Báo cáo | Phần I, Phần II | Phần III, IV, V, mục AI |
| Công cụ | `scripts/check_evidence.py`, `diagrams/` (use case, kiến trúc, hoạt động) | sơ đồ tuần tự, `docs/DEMO.md`, nhánh `demo/grid-layout`, đóng gói |
| Dữ liệu | bộ CSV mẫu, `data/graphs/` | `docs/QA-BANK.md` |

## E.2. Hiểu chéo — điều mỗi người phải trả lời được về phần của người kia

Rubric dòng 20 yêu cầu *"cả 2 thành viên hiểu rõ thiết kế và code của nhau"*. Bảng dưới
đây là danh sách kiểm; `docs/QA-BANK.md` có 40 câu hỏi tương ứng, trong đó mỗi người
nhận **20 câu về phần của người kia**.

| Người trả lời | Phải giải thích được | Câu hỏi trong QA-BANK |
|---|---|---|
| Hùng | Vì sao `Graph` so sánh **tham chiếu** hai đầu mút; vì sao `StepRecorder` chỉ một mình đổi con trỏ; BR9 nằm ở đâu và vì sao không cần `try/catch`; vì sao BR5 kiểm hai nơi nhưng chỉ một vị từ | Q21–Q40 |
| Minh | Vì sao so `g` chứ không so `f` khi bỏ mục hàng đợi; vì sao `AStarAlgorithm` không kế thừa `DijkstraAlgorithm`; vì sao BR7 từ chối thay vì thay thế; vì sao `ShowFlowOnEdges` xét cả cung ngược | Q01–Q20 |

## E.3. Trạng thái Git — ghi trung thực

Cổng 7 yêu cầu **≥20 commit, ≥10 mỗi người**. Trạng thái tại commit `6b4230a`: `master` có
**54 commit** (không tính merge) — **`minhlol` 45, `Đoàn Việt Hùng` 9**. Tổng vượt 20;
Hùng còn thiếu **một** commit để đủ sàn 10, nên **cổng 7 chưa đạt** và nhóm ghi đúng như
vậy (Phụ lục C, bảng chấm ở Phụ lục A dòng 19–20: "một phần").

Một chi tiết về lịch sử mà nhóm ghi lại cho minh bạch: trong một lần dọn lịch sử để bỏ dòng
ghi công của công cụ soạn nháp, 25 commit của Minh mang tên hiển thị `Đinh Thế Minh` còn 20
commit mang `minhlol` — cùng **một** email (`51770829+minhlol@users.noreply.github.com`).
Vì cổng 7 đếm theo **tên hiển thị** (`git log --format=%an`), tên bị chia đôi làm cổng báo
đạt giả trong khi Hùng mới có 9. Nhóm đã gộp lại một tên duy nhất bằng
`git filter-branch --env-filter` (chỉ đổi trường tên, giữ nguyên email, tác giả, thông điệp
và ngày), nên lần chạy cuối báo `7 PASS · 1 FAIL` — đúng bản chất: thiếu commit của Hùng,
không phải thiếu commit của nhóm.

Cách nhóm xử lý:

- Hùng bổ sung commit thật thứ 10 (số liệu đo trên máy mình) — xem `docs/HANDOFF-HUNG.md`
  §6.1: chạy `scripts\get-numbers.ps1 -Save` rồi commit `docs/evidence/numbers.txt`.
- Nhóm **không** dùng `--author` để gán tên Hùng cho commit do Minh tạo, và **không** lùi
  ngày commit. Lịch sử sai tác giả là lỗi nghiêm trọng hơn một con số commit thấp, và dễ
  bị phát hiện qua thời điểm commit và người push.
- Mỗi người commit từ máy của mình theo `docs/GIT-WORKFLOW.md`; email commit đã cấu hình
  đúng (`…+minhlol@users.noreply.github.com`, `…+AkkiraVH@users.noreply.github.com`) để
  GitHub gán cho tài khoản tương ứng.

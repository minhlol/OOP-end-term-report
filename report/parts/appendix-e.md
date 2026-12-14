## D.1. Phân công theo mô-đun

| Mảng | Đinh Thế Minh (202418942) | Đoàn Việt Hùng (202418910) |
|---|---|---|
| Mã nguồn | `Model`, `Steps`, `Persistence`, `Services` | `Algorithms`, `Layout`, `App` (View/ViewModel/Control) |
| Kiểm thử | 65 ca: Model, Persistence, Steps, hình học vẽ, chất lượng bố trí | 47 ca: Algorithms, Layout, Service, hình học vẽ |
| Báo cáo | Phần I, Phần II | Phần III, IV, V, mục AI |
| Công cụ | `scripts/check_evidence.py`, `diagrams/` (use case, kiến trúc, hoạt động) | sơ đồ tuần tự, `docs/DEMO.md`, nhánh `demo/grid-layout`, đóng gói |
| Dữ liệu | bộ CSV mẫu, `data/graphs/` | `docs/QA-BANK.md` |

Bốn giao diện (gom thành ba nhóm hợp đồng) là **hợp đồng** giữa hai người; không ai đổi
mà không báo người kia:

| Giao diện | Minh cài | Hùng cài |
|---|---|---|
| `IGraphAlgorithm` | — (Minh không cài lớp nào; chỉ dùng qua `AlgorithmFactory`) | 3 thuật toán |
| `IGraphRepository` | 2 repository | (Hùng không cài) |
| `IGraphStep` / `IStepObserver` | 5 lớp bước, `StepRecorder` | 2 ViewModel |

Nhờ đó hai người làm song song được: Minh hoàn thành `StepRecorder` trước khi có canvas,
Hùng dựng canvas trước khi có thuật toán xong — vì cả hai chỉ cần biết giao diện.

## D.2. Hiểu chéo — điều mỗi người phải trả lời được về phần của người kia

Rubric dòng 20 yêu cầu *"cả 2 thành viên hiểu rõ thiết kế và code của nhau"*. Bảng dưới
đây là danh sách kiểm; `docs/QA-BANK.md` có 40 câu hỏi tương ứng, trong đó mỗi người
nhận **20 câu về phần của người kia**.

| Người trả lời | Phải giải thích được | Câu hỏi trong QA-BANK |
|---|---|---|
| Hùng | Vì sao `Graph` so sánh **tham chiếu** hai đầu mút; vì sao `StepRecorder` chỉ một mình đổi con trỏ; BR9 nằm ở đâu và vì sao không cần `try/catch`; vì sao BR5 kiểm hai nơi nhưng chỉ một vị từ | Q21–Q40 |
| Minh | Vì sao so `g` chứ không so `f` khi bỏ mục hàng đợi; vì sao `AStarAlgorithm` không kế thừa `DijkstraAlgorithm`; vì sao BR7 từ chối thay vì thay thế; vì sao `ShowFlowOnEdges` xét cả cung ngược | Q01–Q20 |

## D.3. Trạng thái Git — ghi trung thực

Cổng 7 yêu cầu **≥20 commit, ≥10 mỗi người**. Trạng thái tại HEAD `30f0936` (`master`):
**72 commit** (không tính merge) — **`minhlol` 62, `Đoàn Việt Hùng` 10**. Mốc đầu tiên
cổng 7 đạt là sau commit thứ 10 của Hùng (`3d4611e`): **56 commit** — `minhlol` 46,
`Đoàn Việt Hùng` 10. Cổng 7 **đạt**.

Quá trình đi tới con số đó, kể cả phần chưa đẹp:

- Hùng commit đúng thứ tự nhận việc: 8 commit ngày 1–2 (ba sơ đồ tuần tự, Phần III, IV, V),
  rồi commit thứ 9 là phần V.7 và các phụ lục. Ngày 15/12, commit thứ 10 là
  `docs/evidence/numbers.txt` — số đo lấy trên **máy của Hùng** bằng
  `scripts\get-numbers.ps1 -Save`.
- Trước đó, vì một lần dọn lịch sử để bỏ dòng ghi công của công cụ soạn nháp, 45 commit
  của Minh bị chia dưới **hai tên hiển thị** (`minhlol` và `Đinh Thế Minh`) — cùng một
  email `51770829+minhlol@users.noreply.github.com`. Cổng 7 đếm theo **tên hiển thị**
  (`git log --format=%an`), nên có lúc cổng báo đạt *giả* trong khi Hùng còn thiếu commit.
  Nhóm gộp hai tên về một bằng `git filter-branch --env-filter` (chỉ đổi trường tên, giữ
  nguyên email, thông điệp và ngày) để cổng chỉ còn điều kiện thật: **ai cũng ≥ 10 commit**.
- Nhóm **không** dùng `--author` để gán tên Hùng cho commit do Minh tạo, và **không** lùi
  ngày commit. Lịch sử sai tác giả là lỗi nghiêm trọng hơn một con số commit thấp.
- Mỗi người commit từ máy của mình theo `docs/GIT-WORKFLOW.md`; email commit đã cấu hình
  đúng để GitHub gán cho tài khoản tương ứng.
- Commit trên nhánh **chưa merge** `demo/grid-layout` (bằng chứng mở rộng ở mục III.4)
  **không** được cổng 7 đếm, và nhóm không tính nó vào con số.

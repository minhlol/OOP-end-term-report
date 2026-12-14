## E.1. Phân công theo mô-đun

| Mảng | Đinh Thế Minh (202418942) | Đoàn Việt Hùng (202418910) |
|---|---|---|
| Mã nguồn | `Model`, `Steps`, `Persistence`, `Services` | `Algorithms`, `Layout`, `App` (View/ViewModel/Control) |
| Kiểm thử | 39 ca: Model, Persistence, Steps | 36 ca: Algorithms, Layout, Service |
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

Cổng 7 yêu cầu **≥20 commit, ≥10 mỗi người**. Trạng thái tại bản xuất này: `master` có
**31 commit** — **23 của Minh** (`minhlol`) và **8 của Hùng** (`AkkiraVH`) — nên **một
nửa điều kiện đã đạt, nửa còn lại chưa**: tổng vượt 20, nhưng Hùng còn thiếu 2 commit.

Hệ quả và cách nhóm xử lý:

- Cổng 7 hiện **chưa đạt**, nhóm ghi đúng như vậy ở Phụ lục A (dòng 19, 20: "một phần").
- Ba commit còn lại của Hùng (V.7, `DEMO.md`, `QA-BANK.md`) đưa anh ấy lên 11 → cổng 7 đạt.
- Nhóm **không** dùng `--author` để gán tên Hùng cho commit do Minh tạo, và **không** lùi
  ngày commit. Lịch sử sai tác giả là lỗi nghiêm trọng hơn một con số commit thấp, và dễ
  bị phát hiện qua thời điểm commit và người push.
- Mỗi người commit từ máy của mình theo `docs/GIT-WORKFLOW.md`; email commit đã cấu hình
  đúng để GitHub gán cho tài khoản tương ứng.

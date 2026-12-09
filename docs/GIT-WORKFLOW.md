# Quy trình Git — nhóm 69

## 1. Danh tính tác giả (làm một lần trên **mỗi máy**)

Hai máy, hai danh tính. Đây là điều kiện để lịch sử Git phản ánh đúng ai làm gì.

```powershell
# Máy của Minh
git config --global user.name  "Đinh Thế Minh"
git config --global user.email "202418942@st.example.edu.vn"

# Máy của Hùng
git config --global user.name  "Đoàn Việt Hùng"
git config --global user.email "202418910@st.example.edu.vn"
```

Kiểm tra: `git config user.name` và `git config user.email` phải khác nhau trên hai máy.

> Lưu ý: đừng dùng cờ `--author` để gán tên người khác cho một commit mình tạo. Lịch sử
> sai tác giả là điều dễ phát hiện (thời điểm commit, người push, nội dung công việc) và
> nghiêm trọng hơn một con số commit thấp.

## 2. Chia việc để mỗi người có commit thật

| Mảng | Minh | Hùng |
|---|---|---|
| Mã nguồn | `Model`, `Steps`, `Persistence`, `Services` | `Algorithms`, `Layout`, `App` (View/ViewModel/Control) |
| Báo cáo | Phần I, II | Phần III, IV, V + mục AI |
| Kiểm thử | Model, Persistence, Steps | Algorithms, Layout, Service |
| Khác | `scripts/`, `diagrams/` | `docs/DEMO.md`, nhánh `demo/grid-layout`, đóng gói |

## 3. Nhịp commit

- **Mỗi phiên làm việc ≥ 1 commit.** Không gộp một tuần vào một commit.
- Một commit = một thay đổi có nghĩa: thêm một lớp + test của nó, hoặc một mục báo cáo.
- Thông điệp: `type(scope): mô tả` — `feat|fix|docs|test|refactor|chore`.
  Ví dụ: `test(algorithms): thêm ca A* cắt đỉnh trên lưới 04`
- Trước khi commit: `dotnet build` xanh, `dotnet test` xanh.

```powershell
git switch -c feature/<việc-đang-làm>
# ... sửa ...
dotnet build GraphLab.sln && dotnet test tests\GraphLab.Tests
git add -A
git commit -m "test(algorithms): ..."
git switch master
git merge --no-ff feature/<việc-đang-làm>
git push
```

## 4. Các mục còn lại cần commit (để đạt sàn 20 commit, mục tiêu 14/người)

Gợi ý chia nhỏ — mỗi dòng là một commit riêng, người phụ trách cột tương ứng:

| # | Việc | Người |
|---|---|---|
| 1 | `docs/DEMO.md` — kịch bản demo | Hùng |
| 2 | `report/parts/part1.md` — Phần I (use case, thực thể, quy tắc) | Minh |
| 3 | `report/parts/part2.md` — Phần II (tầng, sơ đồ lớp, quan hệ, tuần tự) | Minh |
| 4 | `report/parts/part3.md` — Phần III (4 mẫu, vai trò, đánh giá, mở rộng) | Hùng |
| 5 | `report/parts/part4.md` — Phần IV (nguyên lý OOP) | Hùng |
| 6 | `report/parts/part5.md` — Phần V (đóng gói, kiểm thử, ngoại lệ, Git) | Hùng |
| 7 | `report/parts/part5-ai.md` — mục AI có trách nhiệm | Hùng |
| 8 | `docs/GIT-WORKFLOW.md` (tệp này) | Minh |
| 9 | Nhánh `demo/grid-layout`: `GridLayout` + đăng ký | Hùng |
| 10 | `.gitignore` bổ sung, dọn `data/expected` | Minh |

## 5. Trước khi nộp

```powershell
python scripts\check_evidence.py --strict
git --no-pager shortlog -sn --no-merges
git --no-pager log --oneline | Measure-Object -Line
```

Cổng 7 cần: **≥ 20 commit, ≥ 10 mỗi người** (mục tiêu 14/người).

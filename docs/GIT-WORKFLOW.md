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

## 4. Chia nhỏ và giãn commit — nguyên tắc

Cổng 7 yêu cầu **≥ 20 commit, ≥ 10 mỗi người**, nhưng con số thôi chưa đủ: một chuỗi
commit đọc được mới là bằng chứng. Ba nguyên tắc:

1. **Một commit = một thay đổi có nghĩa, không phải một mốc thời gian.** Đơn vị đúng là
   "một tệp hoặc một nhóm tệp cùng mục đích, tự đứng được": thêm một sơ đồ + ảnh của nó,
   một phần báo cáo, một lớp + test của nó.
2. **Mỗi commit phải xanh.** Trước khi commit: `dotnet build` và `dotnet test` phải đạt.
   Một commit không build được là lỗi kỹ thuật, không phải chi tiết trình bày.
3. **Không giả ngày, không giả tác giả.** Không dùng `--author`, không đặt
   `GIT_AUTHOR_DATE` / `GIT_COMMITTER_DATE` để lùi ngày, không `rebase` để bóp méo lịch
   sử đã đẩy. Lịch sử sai tác giả / sai ngày bị phát hiện qua ngày đẩy, ngày của tệp và
   nội dung công việc — và nghiêm trọng hơn một con số commit thấp. Nếu thiếu commit thì
   ghi đúng là thiếu (Phụ lục A, Phụ lục E).

**Giãn theo ngày, không theo phút.** Một ngày làm việc thật sinh 2–4 commit (làm xong
một tệp → commit → làm tệp tiếp). Hai mươi commit trong mười phút là dấu hiệu xấu, còn
ba ngày × 3 commit là nhịp bình thường.

## 5. Chia việc thành từng commit (bản hiện tại)

Mỗi dòng dưới đây là một commit riêng, và cột phải là người **thực sự làm** phần đó —
người đó chạy lệnh trên máy của mình.

| # | Đường dẫn | Người | Thông điệp gợi ý |
|---|---|---|---|
| 1 | `.gitignore`, `README.md` | Minh | `chore: bỏ qua thư mục build báo cáo, thêm README` |
| 2 | `diagrams/usecase.puml`, `report/figures/usecase.png` | Minh | `docs(diagrams): sơ đồ use case` |
| 3 | `diagrams/layers.puml`, `report/figures/layers.png` | Minh | `docs(diagrams): sơ đồ kiến trúc bốn tầng` |
| 4 | `diagrams/activity/load-graph.puml`, `report/figures/load-graph.png` | Minh | `docs(diagrams): sơ đồ hoạt động nạp tệp` |
| 5 | `report/parts/part1.md` | Minh | `docs(report): Phần I` |
| 6 | `report/parts/part2.md` | Minh | `docs(report): Phần II` |
| 7 | `report/BAO-CAO.md` (khung, Phụ lục A–B) | Minh | `docs(report): khung báo cáo, phụ lục A-B` |
| 8 | `report/parts/appendix-c.md` | Minh | `docs(report): Phụ lục C — kết quả kiểm thử` |
| 9 | `report/build_report.py`, `table_widths.py`, `docx-cover.md`, `pdf-cover.tex`, `pdf-header.tex`, `word_pdf.ps1`, `report/reference.docx` | Minh | `feat(report): script ghép và xuất .docx/.pdf` |
| 10 | `docs/evidence/` | Minh | `docs(evidence): chốt .trx và đầu ra 8 cổng` |
| 11 | `diagrams/sequence/run-dijkstra.puml` + ảnh | Hùng | `docs(diagrams): H4 chạy Dijkstra` |
| 12 | `diagrams/sequence/undo-seek.puml` + ảnh | Hùng | `docs(diagrams): H5 tua lui và kéo thanh tua` |
| 13 | `diagrams/sequence/ford-fulkerson.puml` + ảnh | Hùng | `docs(diagrams): H6 Ford–Fulkerson` |
| 14 | `report/parts/part3.md` | Hùng | `docs(report): Phần III` |
| 15 | `report/parts/part4.md` | Hùng | `docs(report): Phần IV` |
| 16 | `report/parts/part5.md`, `part5-ai.md` | Hùng | `docs(report): Phần V và mục AI` |
| 17 | `report/parts/appendix-d.md`, `appendix-e.md` | Hùng | `docs(report): Phụ lục D-E` |
| 18 | `docs/DEMO.md`, `docs/QA-BANK.md` (cập nhật) | Hùng | `docs(demo): chốt kịch bản theo số đo` |
| 19 | nhánh `demo/grid-layout` | Hùng | `feat(layout): thêm GridLayout` |

Mười chín dòng + 5 commit đã có của Minh = **24 commit**, trong đó Minh 15, Hùng 9.
Thiếu một commit của Hùng, nên dòng 18 hoặc 19 phải **tách làm hai** (ví dụ commit
`docs/DEMO.md` riêng và `docs/QA-BANK.md` riêng) — hoặc Hùng thêm commit cho nhánh
`demo/grid-layout` khi cập nhật patch.

> Commit trên nhánh **chưa merge** (`demo/grid-layout`) **không** được cổng 7 đếm
> (`git log --no-merges` trên `master`). Nó vẫn có giá trị làm bằng chứng mở rộng ở
> mục III.4, nhưng đừng tính vào con số.

**Handoff giữa hai máy.** Không ai được commit tệp của người kia. Trình tự:

```powershell
# Máy Minh — đóng gói phần chưa commit của Hùng để chuyển
git add -N report/parts/part3.md report/parts/part4.md report/parts/part5.md `
         report/parts/part5-ai.md report/parts/appendix-d.md report/parts/appendix-e.md `
         diagrams/sequence report/figures/run-dijkstra.png
git diff --binary > ..\hung-part.patch
git reset            # bỏ đánh dấu, trả lại trạng thái chưa theo dõi

# Máy Hùng — nhận rồi commit từng phần
git pull
git apply ..\hung-part.patch
dotnet build GraphLab.sln; dotnet test tests\GraphLab.Tests
git add diagrams/sequence/run-dijkstra.puml report/figures/run-dijkstra.png
git commit -m "docs(diagrams): H4 chạy Dijkstra"
```

`git add` theo **đường dẫn cụ thể**, không `git add -A`: trên máy còn phần chưa commit
của người kia, `-A` sẽ gom cả phần đó vào commit của mình.

## 6. Trước khi nộp

```powershell
python scripts\check_evidence.py --strict
git --no-pager shortlog -sn --no-merges
git --no-pager log --oneline | Measure-Object -Line
```

Cổng 7 cần: **≥ 20 commit, ≥ 10 mỗi người** (mục tiêu 14/người).

Xem nhịp commit theo ngày (để tự kiểm "có giãn hợp lý không"):

```powershell
git --no-pager log --no-merges --date=short --format="%ad|%an" |
  Group-Object | Sort-Object Name |
  ForEach-Object {
    $ngay, $nguoi = $_.Name -split '\|'
    [pscustomobject]@{ Ngay = $ngay; Nguoi = $nguoi; SoCommit = $_.Count }
  } | Format-Table -AutoSize
```

# Quy trình Git — nhóm 69

## 1. Danh tính tác giả (làm một lần trên **mỗi máy**)

Hai máy, hai danh tính. Đây là điều kiện để lịch sử Git phản ánh đúng ai làm gì.

```powershell
# Máy của Minh
git config --global user.name  "minhlol"
git config --global user.email "51770829+minhlol@users.noreply.github.com"

# Máy của Hùng
git config --global user.name  "Đoàn Việt Hùng"
git config --global user.email "204541120+AkkiraVH@users.noreply.github.com"
```

Kiểm tra: `git config user.name` và `git config user.email` phải khác nhau trên hai máy.

### Điều kiện để commit được gán cho tài khoản GitHub

GitHub gán commit theo **email**, không theo `user.name`. Địa chỉ noreply ở trên đã chứa
sẵn `<id>+<username>`, nên nó **luôn** thuộc về tài khoản tương ứng — dùng nó là cách
chắc chắn nhất. Nếu dùng email thật (email trường, Gmail), địa chỉ đó phải được thêm vào
**chính tài khoản GitHub của người đó** (Settings → Emails → *Add email address* → xác
nhận thư). Không làm vậy thì commit vẫn nằm trong repo nhưng GitHub hiển thị nó dưới một
tác giả không có tài khoản, và danh sách contributor thiếu người đó.

| Cách | `user.email` | Ghi chú |
|---|---|---|
| Noreply của GitHub | `204541120+AkkiraVH@users.noreply.github.com` | Không công khai email thật; `<id>` là số trong URL hồ sơ |
| Email trường đã liên kết | `241891hung.dv0@sis.hust.edu.vn` | Chỉ dùng khi đã thêm vào tài khoản GitHub |

Kiểm sau khi commit và push: mở commit trên GitHub, bấm vào tên tác giả — phải ra đúng hồ
sơ của người đó. Hoặc kiểm ngay trên máy:

```powershell
git --no-pager log --format="%an <%ae>" -n 5
git --no-pager log --format="%ae" | Sort-Object -Unique     # phải chỉ có 2 địa chỉ
```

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

## 5. Trạng thái và phần còn lại (cập nhật 2026-12-14)

> Hướng dẫn từng bước cho máy Hùng (chuẩn bị, áp patch, 11 commit theo 4 ngày, xử lý sự
> cố) nằm ở **[`docs/HANDOFF-HUNG.md`](HANDOFF-HUNG.md)**. Mục dưới đây chỉ là bản tóm
> tắt trạng thái.

**Đã xong — Minh, đã đẩy lên `master`:** `.gitignore` + `README.md`; ba sơ đồ
(`usecase`, `layers`, `activity/load-graph`) kèm ảnh; `part1.md`; `part2.md`;
`BAO-CAO.md` (khung + Phụ lục A–B); `appendix-c.md`; script xuất `.docx`/`.pdf`;
`docs/evidence/`; hướng dẫn Git này.

**Đã xong — Hùng (10 commit).** `minhlol` 46, `Đoàn Việt Hùng` 10 → **cổng 7 đạt**. Commit
thứ 10 là `docs/evidence/numbers.txt`, số liệu Hùng tự đo trên máy mình. Danh sách gốc giữ
nguyên để đối chiếu:

| Ngày | # | Đường dẫn | Thông điệp |
|---|---|---|---|
| 1 | 1 | `diagrams/sequence/run-dijkstra.puml` + `report/figures/run-dijkstra.png` | `docs(diagrams): H4 — chạy Dijkstra từ nút bấm tới lần vẽ lại` |
| 1 | 2 | `undo-seek.puml` + `undo-seek.png` | `docs(diagrams): H5 — tua lui và kéo thanh tua` |
| 1 | 3 | `ford-fulkerson.puml` + `ford-fulkerson.png` | `docs(diagrams): H6 — Ford–Fulkerson trên mạng thặng dư` |
| 2 | 4 | `report/parts/part3.md` | `docs(report): Phần III — bốn mẫu thiết kế, vai trò lớp, đánh giá mở rộng` |
| 2 | 5 | `report/parts/part4.md` | `docs(report): Phần IV — trừu tượng hoá, kế thừa, phụ thuộc qua giao diện` |
| 2 | 6 | `report/parts/part5.md` | `docs(report): Phần V — đóng gói, kiểm thử, ngoại lệ, Git, kết luận` |
| 3 | 7 | `report/parts/part5-ai.md` (sửa: thêm số đo lần chạy của Hùng) | `docs(report): V.7 cập nhật theo lần chạy kiểm thử của Hùng` |
| 3 | 8 | `report/parts/appendix-d.md` | `docs(report): Phụ lục D — kịch bản demo 10 phút` |
| 3 | 9 | `report/parts/appendix-e.md` | `docs(report): Phụ lục E — phân công và hiểu chéo` |
| 4 | 10 | `docs/DEMO.md` (sửa theo lần tập thật) | `docs(demo): chốt kịch bản theo số đo lần chạy cuối` |
| 4 | 11 | `docs/QA-BANK.md` (rà lại theo mã hiện tại) | `docs(qa): rà lại câu trả lời khớp mã hiện tại` |

Chi tiết từng bước (lệnh, đầu ra mong đợi, xử lý sự cố): `docs/HANDOFF-HUNG.md`.

Sau đó (tuỳ chọn, không tính cổng 7): bản xuất cuối
`python report\build_report.py --pdf` → commit `report/BAO-CAO-GraphLab.docx` +
`.pdf` với thông điệp `docs(report): bản xuất .docx/.pdf cuối`.

Kết quả kỳ vọng: **tổng ≥ 56 commit**, `minhlol` ≥ 10, Hùng ≥ 10 (mỗi người đã chỉ còn
một tên hiển thị) → cổng 7 đạt, `check_evidence.py` báo **8 PASS · 0 FAIL**, và `--strict`
cũng đạt (111 ca, 64/47).

> Đã đạt tại commit `3d4611e`: `minhlol` 46, `Đoàn Việt Hùng` 10, `Tổng: 8 PASS · 0 FAIL`.

> Commit trên nhánh **chưa merge** (`demo/grid-layout`) **không** được cổng 7 đếm
> (`git log --no-merges` trên `master`). Nó vẫn có giá trị làm bằng chứng mở rộng ở
> mục III.4, nhưng đừng tính vào con số.

### SDK: hai máy có thể lệch bản vá

`global.json` ghim `10.0.404` với `rollForward: latestPatch`: máy có 10.0.405 dùng 405,
máy chỉ có 10.0.404 dùng 404, và **không** nhảy sang dải `10.0.1xx` hay `8.0.x`. Vì vậy
Hùng không buộc phải cài đúng 10.0.405. Kiểm sau khi `git pull`:

```powershell
dotnet --version          # 10.0.404 hoặc 10.0.405 — cả hai đều đúng
dotnet build GraphLab.sln -c Release
dotnet test tests\GraphLab.Tests      # phải 96/96
```

Nếu máy báo *"SDK version 10.0.4xx was not found"* thì máy đó không có SDK nào trong dải
10.0.4xx — cài 10.0.405 rồi chạy lại.

**Handoff giữa hai máy.** Không ai được commit tệp của người kia. Phần của Hùng nằm sẵn
trong tệp `hung-part.patch` (≈433 KB, 8 tệp văn bản + 3 ảnh PNG), đặt **cạnh** thư mục
repo trên máy Hùng (không đặt trong repo, kẻo bị commit nhầm).

```powershell
# Máy Minh — sinh lại patch khi nội dung phần Hùng thay đổi
$paths = @(
  "diagrams/sequence",
  "report/parts/part3.md", "report/parts/part4.md", "report/parts/part5.md",
  "report/parts/appendix-d.md", "report/parts/appendix-e.md",
  "report/figures/run-dijkstra.png", "report/figures/undo-seek.png",
  "report/figures/ford-fulkerson.png"
)
git add -N @paths
git diff --binary --output=D:\Downloads\hung-part.patch -- @paths
git reset                                   # trả lại trạng thái chưa theo dõi

# Máy Hùng — nhận rồi commit từng phần
git pull
git apply --check ..\hung-part.patch        # không in gì là đạt
git apply ..\hung-part.patch
dotnet build GraphLab.sln -c Release; dotnet test tests\GraphLab.Tests
git add diagrams/sequence/run-dijkstra.puml report/figures/run-dijkstra.png
git commit -m "docs(diagrams): H4 — chạy Dijkstra từ nút bấm tới lần vẽ lại"
```

Ba lỗi hay gặp:

- `git diff > file.patch` trong PowerShell ghi **UTF-16**; `git apply` báo
  *"No valid patches in input"*. Dùng `--output=<tệp>` để Git tự ghi UTF-8.
- Quên `-- <đường dẫn>`: patch sẽ kéo theo cả thay đổi **chưa commit của Minh** (ví dụ
  `global.json`), và trên máy Hùng những hunk đó báo *"patch does not apply"* vì đã có
  trong commit. Luôn giới hạn pathspec.
- `git add -A` gom cả tệp chưa commit của người kia vào commit của mình. Luôn `git add`
  theo **đường dẫn cụ thể**.

## 6. Trước khi nộp

```powershell
python scripts\check_evidence.py --strict
git --no-pager shortlog -sn --no-merges HEAD
git --no-pager log --oneline | Measure-Object -Line
```

Cổng 7 cần: **≥ 20 commit, ≥ 10 mỗi người** (mục tiêu 14/người).

> `git shortlog` không có tham số revision sẽ đọc stdin và in ra rỗng trong PowerShell —
> luôn thêm `HEAD`.

Xem nhịp commit theo ngày (để tự kiểm "có giãn hợp lý không"):

```powershell
git --no-pager log --no-merges --date=short --format="%ad|%an" |
  Group-Object | Sort-Object Name |
  ForEach-Object {
    $ngay, $nguoi = $_.Name -split '\|'
    [pscustomobject]@{ Ngay = $ngay; Nguoi = $nguoi; SoCommit = $_.Count }
  } | Format-Table -AutoSize
```

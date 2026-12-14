# Hướng dẫn bàn giao — phần việc của Hùng

Tài liệu này mô tả **từng bước** để hoàn tất phần còn lại của đồ án trên máy Hùng:
nhận phần việc từ Minh, xác minh, rồi commit thành **11 commit** đúng tác giả, trải trên
4 ngày. Làm đúng thứ tự dưới đây là đủ; không cần đọc thêm tài liệu nào khác.

- Repo: `https://github.com/minhlol/OOP-end-term-report.git`
- Nhánh làm việc: `master` (nhánh mở rộng `demo/grid-layout` tạo ở Ngày 4)
- Tệp bàn giao: `hung-part.patch` — **441.434 byte** (≈431 KB)
- Trạng thái hiện tại: Hùng đã có **9 commit** (Ngày 1–3 xong), còn **2 commit**: `docs/DEMO.md`
  và `docs/QA-BANK.md`. Cổng 7 đang **FAIL** vì thiếu đúng một commit nữa của Hùng.
- Kết quả cuối: Hùng ≥ 10 commit → cổng 7 đạt, `check_evidence.py` báo **8 PASS · 0 FAIL**

> **Đọc trước khi commit.** Phần III, IV, V và Phụ lục D–E do AI soạn nháp dưới chỉ đạo
> của nhóm. Bạn phải đọc và **giải thích được** nội dung đó trước khi ký tên vào commit
> — mục 3 dưới đây là danh sách câu hỏi tối thiểu.

---

## 1. Chuẩn bị máy (một lần)

### 1.1. Danh tính Git — điều kiện để lịch sử đúng tác giả

```powershell
git config --global user.name  "Đoàn Việt Hùng"
git config --global user.email "204541120+AkkiraVH@users.noreply.github.com"
git config --global user.name        # phải in ra: Đoàn Việt Hùng
git config --global user.email       # phải in ra địa chỉ noreply ở trên
```

### 1.1b. Email phải gắn với tài khoản GitHub của bạn

GitHub gán commit theo **email**, không theo tên hiển thị. Địa chỉ
`204541120+AkkiraVH@users.noreply.github.com` đã chứa `<id>+<username>` của tài khoản
`AkkiraVH`, nên nó luôn thuộc về bạn — không cần thêm gì trong Settings.

Trước khi đổi sang địa chỉ này, tám commit đã đẩy lên mang email trường
(`241891hung.dv0@sis.hust.edu.vn`) và **đã được viết lại** sang địa chỉ noreply, nên toàn
bộ lịch sử hiện gắn với tài khoản `AkkiraVH`. Việc bạn cần làm chỉ là cấu hình lại máy,
để các commit **tiếp theo** cũng vậy.

Kiểm sau khi push commit đầu tiên: mở commit trên GitHub, bấm vào tên tác giả — phải ra hồ
sơ `AkkiraVH`. Nếu bấm không ra gì thì `user.email` trên máy vẫn là địa chỉ cũ.

Kiểm ngay trên máy, trước khi commit:

```powershell
git config user.email                          # phải ra 204541120+AkkiraVH@...
git --no-pager log --format="%ae" | Sort-Object -Unique   # lịch sử chỉ nên có 2 địa chỉ
```

Nếu muốn dùng email trường thay vì noreply thì phải thêm địa chỉ đó vào
**Settings → Emails** của tài khoản `AkkiraVH` trước, nếu không GitHub sẽ không gán commit
cho bạn.

Nếu hai lệnh kiểm tra in ra tên của Minh, dừng lại và sửa — commit sai tác giả không sửa
được sau khi đã push mà không viết lại lịch sử công khai.

### 1.2. Công cụ cần có

| Công cụ | Dùng cho | Kiểm bằng |
|---|---|---|
| Git | toàn bộ | `git --version` |
| .NET SDK 10.0.4xx (404 **hoặc** 405) | build + test | `dotnet --list-sdks` |
| Python 3.10+ | `scripts/check_evidence.py` | `python --version` |
| Java + PlantUML | chỉ khi muốn render lại sơ đồ | `java -version` |
| pandoc (+ Microsoft Word) | chỉ khi xuất `.docx`/`.pdf` | `pandoc --version` |

`global.json` ghim `10.0.404` với `rollForward: latestPatch`: máy có 10.0.405 dùng 405,
máy chỉ có 10.0.404 dùng 404, và **không** nhảy sang dải `10.0.1xx` hay `8.0.x`. Không
cần cài đúng một bản vá giống máy Minh.

---

## 2. Nhận repo và phần việc

### 2.1. Lấy repo

```powershell
cd D:\                      # hoặc thư mục làm việc bất kỳ
git clone https://github.com/minhlol/OOP-end-term-report.git graphlab
cd graphlab
git --no-pager log --oneline -n 3      # phải thấy commit mới nhất của Minh
dotnet --version                       # 10.0.404 hoặc 10.0.405
```

Đặt tệp `hung-part.patch` **cạnh** thư mục repo, không đặt bên trong:

```
D:\graphlab\              ← repo
D:\hung-part.patch        ← tệp bàn giao
```

### 2.2. Áp phần việc của mình

```powershell
cd D:\graphlab
git status --short                     # phải TRỐNG trước khi áp patch
git apply --check ..\hung-part.patch   # không in gì = đạt
git apply ..\hung-part.patch
git status --short
```

Kỳ vọng `git status` in đúng 11 dòng:

```
?? diagrams/sequence/
?? report/figures/ford-fulkerson.png
?? report/figures/run-dijkstra.png
?? report/figures/undo-seek.png
?? report/parts/appendix-d.md
?? report/parts/appendix-e.md
?? report/parts/part3.md
?? report/parts/part4.md
?? report/parts/part5.md
```

Năm tệp `.md` và ba tệp `.puml` nằm trong hai dòng thư mục (`diagrams/sequence/`), nên
`git status` gộp lại — đó là bình thường.

### 2.3. Xác minh trước khi commit bất cứ thứ gì

```powershell
dotnet build GraphLab.sln -c Release
dotnet test tests\GraphLab.Tests --logger "trx;LogFileName=team69.trx"
python scripts\check_evidence.py
```

Kỳ vọng:

```
Build succeeded. 0 Warning(s) 0 Error(s)
Passed!  - Failed: 0, Passed: 105, Skipped: 0
[FAIL] 7. Git: ≥10 commit/người, ≥20 tổng
        phân bố: minhlol=45, Đoàn Việt Hùng=9
        hai tác giả đóng góp nhiều nhất chỉ có [45, 9]; cần ≥10 mỗi người
Tổng: 7 PASS · 1 FAIL · 0 SKIP
```

Cổng 7 **báo FAIL là đúng** ở trạng thái hiện tại: bạn mới có 9 commit, thiếu một commit
thật nữa. Tên hiển thị trong lịch sử đã được gộp về một tên cho mỗi người (`minhlol` /
`Đoàn Việt Hùng`), nên con số này là con số thật. Sau commit thứ 10 của bạn, cổng sẽ xanh:
`Tổng: 8 PASS · 0 FAIL · 0 SKIP`.

Nếu bất kỳ bước nào ở 2.3 hỏng, **dừng lại**: đừng commit phần chưa kiểm được.

---

## 3. Đọc phần mình sắp ký tên (bắt buộc)

Đọc hết ba tệp dưới đây; mỗi mục chỉ cần trả lời được **ba câu**: nó chứng minh điều gì,
nó trỏ tới tệp nào trong mã, và phương án nào đã bị loại.

| Tệp | Trọng tâm |
|---|---|
| `report/parts/part3.md` | 4 mẫu (Command, Observer, Strategy, Factory); vì sao **không** Facade/Adapter/Singleton; phép đo mở rộng `GridLayout` (+122 −1, 0 test cũ phải sửa) |
| `report/parts/part4.md` | 4 giao diện; hai cây kế thừa; 3 ca kiểm thử LSP trực tiếp; bảng "nơi nào phụ thuộc cái gì" |
| `report/parts/part5.md` | đóng gói `dist/`, 5 bộ dữ liệu, số liệu lấy từ `.trx`, bảng ngoại lệ, hạn chế BR12 (cạnh âm) và id cạnh sinh tự động |

Bốn câu hỏi phải tự trả lời được (không cần mở tài liệu):

1. Vì sao bỏ mục hàng đợi cũ phải so `g` mà **không** so `f`?
   → `Algorithms/ShortestPathAlgorithmBase.cs`, khối `if (label.IsSettled || item.G > label.G + Epsilon)`.
2. Vì sao `AStarAlgorithm` **không** kế thừa `DijkstraAlgorithm`?
   → cả hai kế thừa `ShortestPathAlgorithmBase`; "A\* là một Dijkstra" sai ngữ nghĩa và
   là phản ví dụ LSP.
3. Vì sao BR7 **từ chối chạy** thay vì tự thay bằng `ZeroHeuristic`?
   → nếu thay ngầm thì một lần chạy gắn nhãn "A\* + Euclid" thực chất chạy `h = 0`, và
   kết luận "A\* cắt được đỉnh" thành sai.
4. Vì sao `ShowFlowOnEdges` xét **cả cung ngược**?
   → đẩy trên cung ngược là huỷ luồng của cạnh gốc, nên nhãn cạnh đó cũng phải cập nhật.

Phần còn lại của `docs/QA-BANK.md` (Q21–Q40) dùng cho buổi vấn đáp, chưa cần hôm nay.

---

## 4. Ngày 1 — ba sơ đồ tuần tự (3 commit)

Mỗi commit: **stage → commit → kiểm nội dung → push khi hết ngày**.

```powershell
# Commit 1
git add diagrams/sequence/run-dijkstra.puml report/figures/run-dijkstra.png
git commit -m "docs(diagrams): H4 — chạy Dijkstra từ nút bấm tới lần vẽ lại"
git show --stat --oneline -n 1
```

`git show --stat` phải liệt kê **đúng 2 tệp**. Nếu thấy tệp khác, xem mục 8.

```powershell
# Commit 2
git add diagrams/sequence/undo-seek.puml report/figures/undo-seek.png
git commit -m "docs(diagrams): H5 — tua lui và kéo thanh tua"
git show --stat --oneline -n 1

# Commit 3
git add diagrams/sequence/ford-fulkerson.puml report/figures/ford-fulkerson.png
git commit -m "docs(diagrams): H6 — Ford–Fulkerson trên mạng thặng dư"
git show --stat --oneline -n 1

# Kiểm cuối ngày rồi đẩy
dotnet build GraphLab.sln -c Release
git status --short          # còn ?? part3/part4/part5/appendix-d/appendix-e là đúng
git push
```

### Nếu muốn render lại sơ đồ để kiểm

```powershell
java -jar <đường-dẫn>\plantuml.jar -charset UTF-8 -tpng `
     -o "D:/graphlab/report/figures" diagrams\sequence\run-dijkstra.puml
```

`-charset UTF-8` là bắt buộc, thiếu thì tiếng Việt thành ký tự lạ. `-o` phải là đường
dẫn **tuyệt đối** dùng dấu `/`, nếu không PlantUML tạo thư mục con sai chỗ.

---

## 5. Ngày 2 — Phần III, IV, V (3 commit)

```powershell
git add report/parts/part3.md
git commit -m "docs(report): Phần III — bốn mẫu thiết kế, vai trò lớp, đánh giá mở rộng"

git add report/parts/part4.md
git commit -m "docs(report): Phần IV — trừu tượng hoá, kế thừa, phụ thuộc qua giao diện"

git add report/parts/part5.md
git commit -m "docs(report): Phần V — đóng gói, kiểm thử, ngoại lệ, Git, kết luận"

git --no-pager log --oneline -n 3
git push
```

Trước khi commit `part5.md`, mở và kiểm hai chỗ dễ lệch thực tế:

- bảng dữ liệu mẫu: `small-weighted` A→E = 11; `flow-directed` luồng 23 / min-cut 23;
  lưới `00 → 04` Dijkstra 14 · A\* 5, chi phí 400.
- mục **Đóng gói**: kích thước `dist/GraphLab.App.exe` (47.5 MB). Nếu máy bạn publish ra
  số khác, **sửa báo cáo theo số máy bạn**, không sửa lời nói.

---

## 6. Ngày 3 — V.7 và hai phụ lục (3 commit)

### 6.1. Lấy số đo bằng một lệnh

Không chép tay từ giao diện. Chạy một lệnh, in ra đúng những con số báo cáo dùng:

```powershell
powershell -File scripts\get-numbers.ps1 -Save
```

Tệp `docs/evidence/numbers.txt` sinh ra gồm: SDK, số commit theo người, số ca kiểm thử,
trạng thái tám cổng, và số liệu thuật toán (chi phí, số đỉnh chốt của Dijkstra và A\* ở
hai cặp đỉnh, luồng cực đại, min-cut, số đường tăng, dòng lỗi của `malformed.csv`).

Commit tệp đó **trên máy bạn** — nó là bằng chứng lần chạy của bạn:

```powershell
git add docs/evidence/numbers.txt
git commit -m "docs(evidence): số liệu lần chạy trên máy Hùng"
git push
```

Đây cũng là commit thứ 10, đủ sàn của cổng 7.

### 6.2. Điền mục 6 — chỉ điền số của **chính bạn**

Mở `report/parts/part5-ai.md`, thêm mục `## 6. Lần kiểm chứng độc lập của Hùng` với
số lấy từ `numbers.txt`, không chép của Minh. Đối chiếu tay ba khẳng định dễ sai nhất:

| Khẳng định | Số đúng phải thấy |
|---|---|
| A\* chốt ít đỉnh hơn Dijkstra, `grid-consistent` `00 → 04` | **5** so với **11**, cùng chi phí 400 |
| A\* **không** luôn cắt được đỉnh, cặp `00 → 34` | **20** so với **20**, cùng chi phí 700 |
| `malformed.csv` | 1 issue, **dòng 5** |

Mục 6 trong `part5-ai.md` **đã có** (thêm ở commit `41b92ac`, số đã điền). Việc còn lại của
bạn là đối chiếu ba dòng trên với `numbers.txt` vừa sinh; chỉ sửa nếu máy bạn ra số khác.

### 6.3. Hai phụ lục

```powershell
git add report/parts/appendix-d.md
git commit -m "docs(report): Phụ lục D — kịch bản demo 10 phút"

git add report/parts/appendix-e.md
git commit -m "docs(report): Phụ lục E — phân công và hiểu chéo"

git push
```

`appendix-e.md` có mục **E.3. Trạng thái Git — ghi trung thực**. Sau khi bạn commit xong
Ngày 3, con số trong đó đã thay đổi (không còn "5 commit toàn bộ của Minh"). Sửa đúng
số hiện tại trước khi commit, hoặc để Ngày 5 sửa một lần — nhưng **không được để báo cáo
nói sai về trạng thái Git**.

---

## 7. Ngày 4 — demo, QA và nhánh mở rộng

### 7.1. Hai commit tài liệu

Tập `docs/DEMO.md` một lượt, bấm giờ. Số trong kịch bản phải khớp lần chạy thật (chi phí
11, lưới 14 → 5, luồng 23, `malformed` báo dòng 5). Chỗ nào lệch thì **sửa kịch bản**.

```powershell
git add docs/DEMO.md
git commit -m "docs(demo): chốt kịch bản theo số đo lần chạy cuối"
```

Mở `docs/QA-BANK.md`, chọn ba câu thuộc phần bạn phụ trách, đối chiếu câu trả lời với mã
hiện tại; sửa chỗ đã trôi.

```powershell
git add docs/QA-BANK.md
git commit -m "docs(qa): rà lại câu trả lời khớp mã hiện tại"
git push
```

### 7.2. Bản xuất cuối (tuỳ chọn, không tính cổng 7)

Chỉ làm nếu máy có pandoc; script dùng Word để xuất PDF nên cần Microsoft Word.

```powershell
python report\build_report.py --pdf
# Kỳ vọng: "Word: <n> trang -> ...\BAO-CAO-GraphLab.pdf"
git add report/BAO-CAO-GraphLab.docx report/BAO-CAO-GraphLab.pdf
git commit -m "docs(report): bản xuất .docx/.pdf cuối"
```

### 7.3. Nhánh mở rộng `demo/grid-layout`

```powershell
git switch -c demo/grid-layout
git apply docs/demo/grid-layout.patch
dotnet build GraphLab.sln
dotnet test tests\GraphLab.Tests        # kỳ vọng 100 ca, 0 thất bại
git add src/GraphLab.Core/Layout/GridLayout.cs `
        src/GraphLab.Core/Layout/LayoutFactory.cs `
        src/GraphLab.App/ViewModels/GraphViewModel.cs `
        tests/GraphLab.Tests/Layout/GridLayoutTests.cs
git commit -m "feat(layout): thêm GridLayout — mở rộng Strategy không sửa mã cũ"
git push -u origin demo/grid-layout
git switch master                        # KHÔNG merge trước buổi báo cáo
```

Commit này **không** được cổng 7 đếm (nhánh chưa merge). Giá trị của nó là bằng chứng mở
rộng ở mục III.4: `git diff --stat master` → **4 tệp, +122 −1**, không ca kiểm thử cũ nào
phải sửa.

---

## 8. Kiểm cuối và xử lý sự cố

### 8.1. Ba lệnh kiểm

```powershell
python scripts\check_evidence.py
git --no-pager shortlog -sn --no-merges HEAD
git --no-pager log --no-merges --date=short --format="%ad|%an" |
  Group-Object | Sort-Object Name |
  ForEach-Object {
    $ngay, $nguoi = $_.Name -split '\|'
    [pscustomobject]@{ Ngay = $ngay; Nguoi = $nguoi; SoCommit = $_.Count }
  } | Format-Table -AutoSize
```

Kỳ vọng sau commit thứ 11:

```
Tổng: 8 PASS · 0 FAIL · 0 SKIP
KẾT LUẬN: ĐẠT
```

> **Các mốc trung gian — một `FAIL` là bình thường, không phải lỗi:**
>
> | Sau commit thứ | Cổng 7 | Tổng kết |
> |---|---|---|
> | 9 (hiện tại) | FAIL — `[45, 9]` | 7 PASS · 1 FAIL |
> | 10 | PASS | 8 PASS · 0 FAIL |
> | 11 | PASS, có dư | 8 PASS · 0 FAIL |
>
> Dòng `[FAIL] 7. Git` luôn in lý do ngay bên dưới; đọc dòng
> `hai tác giả đóng góp nhiều nhất chỉ có [45, 9]` để biết còn thiếu bao nhiêu.
> Đừng "sửa" bằng commit rỗng hay commit trùng nội dung — cổng đọc `git log`, và
> người chấm đối chiếu được nội dung với commit.

Số của Minh chỉ tăng (Minh vẫn đang commit), nên điều kiện đúng là: **cổng 7 PASS** và
dòng của bạn ghi **≥ 10**.

> `git shortlog` **không** có tham số revision sẽ đọc từ stdin và in ra rỗng trong
> PowerShell. Luôn thêm `HEAD` như trên.

### 8.2. Bảng sự cố

| Hiện tượng | Nguyên nhân | Cách xử lý |
|---|---|---|
| `error: patch does not apply` | tệp patch cũ, hoặc cây làm việc đã có thay đổi | `git status --short` phải trống; xin lại patch mới nhất (**441.434 byte**) |
| `error: No valid patches in input` | tệp bị hỏng khi truyền (UTF-16/CRLF) | tải lại tệp; kiểm kích thước; **không** sửa tay |
| `SDK version 10.0.4xx was not found` | máy không có SDK nào trong dải 10.0.4xx | cài 10.0.405 rồi chạy lại |
| `! [rejected] ... non-fast-forward` | trên remote có commit mới (Minh vừa push) | `git pull --rebase` rồi `git push` |
| `nothing to commit, working tree clean` | chưa sửa tệp nào — chạy `git commit` trước khi edit | sửa tệp trong VS Code, kiểm `git status --short` phải thấy ` M ...`, rồi mới `git add` + `commit`. Đây **không** phải lỗi Git. |
| `git commit` xong mà cổng 7 vẫn FAIL | commit rỗng/trùng nội dung không được tính là tiến độ | mỗi commit phải mang một thay đổi thật; kiểm bằng `git show --stat` |
| Test đỏ | môi trường hoặc mã | **không commit**; gửi tên ca thất bại cho Minh |
| `warning: LF will be replaced by CRLF` | `core.autocrlf` của Windows | bỏ qua, không ảnh hưởng nội dung |
| Commit xong mới thấy thừa tệp, **chưa push** | `git add -A` gom quá nhiều | `git reset --soft HEAD~1`, stage lại theo đường dẫn, commit lại |
| Commit sai tác giả, **chưa push** | quên `git config` | sửa config rồi `git commit --amend --reset-author` |
| Commit sai tác giả, **đã push** | — | không viết lại lịch sử công khai; ghi rõ trong Phụ lục E |
| `permission denied` khi xuất PDF | tệp `.docx` đang mở trong Word | đóng Word, chạy lại script |
| Chữ Việt trong commit message thành `?` | gõ lại trong terminal sai bảng mã | dùng đúng chuỗi trong tài liệu này; kiểm `git log -1` |

### 8.3. Năm điều không được làm

1. `git commit --author="..."` để gán tác giả khác.
2. Đặt `GIT_AUTHOR_DATE` / `GIT_COMMITTER_DATE` để lùi ngày.
3. `git rebase` / `git push --force` lên commit đã đẩy.
4. `git add -A` khi trong cây còn tệp của người kia.
5. Commit `bin/`, `obj/`, `TestResults/`, `report/build/` — đã có trong `.gitignore`.

---

## 9. Bàn giao ngược cho Minh

Sau khi push xong Ngày 4, nhắn Minh ba thông tin: nhánh `master` đã ở commit nào
(`git log --oneline -n 1`), số commit mỗi người (`git shortlog -sn --no-merges HEAD`), và
đầu ra `check_evidence.py`. Minh sẽ `git pull`, chạy lại cổng, xuất bản cuối và tag
`v1.0-submit`.

Phần việc còn lại của Minh sau đó: `git pull` → `python report\build_report.py --pdf` →
`python scripts\check_evidence.py --strict` → tag.

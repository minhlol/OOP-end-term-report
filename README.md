# GraphLab — trực quan hoá thuật toán tìm đường và luồng trên đồ thị

Ứng dụng desktop (C# 12 · .NET 10 · Avalonia 12.2.1 · MVVM) trực quan hoá **từng bước chạy**
của Dijkstra, A\* và Ford–Fulkerson. Mỗi thay đổi trạng thái trong lúc thuật toán chạy là
một đối tượng hoàn tác được, nên người dùng tua lui, tua tới và phát lại toàn bộ quá trình
như một đoạn phim.

Bài tập lớn môn **Lập trình hướng đối tượng (MI4090)** — nhóm 69:
Đinh Thế Minh (202418942), Đoàn Việt Hùng (202418910).

## Tính năng

- **Ba thuật toán:** Dijkstra, A\* (heuristic `0` hoặc Euclid), Ford–Fulkerson (DFS).
- **Timeline hoàn tác thật:** mỗi bước giữ giá trị trước/sau của đúng phần tử nó đổi
  (Command), nên tua lui là khôi phục trạng thái, không phải chạy lại thuật toán.
- **Bố trí thay đổi khi chạy:** `radial`, `layered`, `force`, `coordinates` (dùng toạ độ thuật toán có sẵn), và `auto` (mọi đỉnh có toạ độ → `coordinates`; cây → `radial`; DAG → `layered`; có chu trình → `force`) — đổi bố trí không đổi kết quả thuật toán.
- **Nạp/lưu CSV và JSON**, lỗi báo kèm số dòng cho cả tệp.
- **Không phụ thuộc giao diện ở tầng miền:** 134 ca kiểm thử chạy mà không khởi tạo Avalonia.

## Yêu cầu

- .NET SDK **10.0.404 trở lên trong dải 10.0.4xx** (`global.json` ghim `10.0.404` với
  `rollForward: latestPatch`, nên 10.0.405 cũng chạy được).
- Chạy bản đã đóng gói (`dist/GraphLab.App.exe`) thì **không cần** cài .NET.

## Lệnh thường dùng

```powershell
dotnet build GraphLab.sln
dotnet test tests\GraphLab.Tests --logger "trx;LogFileName=team69.trx"   # 134 ca
dotnet run --project src\GraphLab.App
```

Đóng gói một tệp chạy được, không cần .NET trên máy đích:

```powershell
dotnet publish src\GraphLab.App -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:EnableCompressionInSingleFile=true -o dist
```

Sinh toàn bộ hình cho báo cáo bằng một lệnh (không chụp màn hình tay):

```powershell
powershell -ExecutionPolicy Bypass -File scripts\render-figures.ps1 -PlantUmlJar D:\path\to\plantuml.jar
```

Ảnh giao diện do chính chương trình render ở tỉ lệ 2 (`--scale 2`, ra 1800×1200) để in A4
không bị mờ; sơ đồ PlantUML dùng chung bảng màu trong `diagrams/graphlab-style.iuml`.

Muốn sửa sơ đồ bằng chuột thay vì bằng mã thì mở bản chép trong `diagrams/drawio/` bằng
diagrams.net (hoặc `draw.io.exe`). Bản chép sinh lại từ `.puml`:

```powershell
python scripts\puml-to-drawio.py
```

Tệp `.puml` vẫn là nguồn gốc; sửa trong `.drawio` thì báo cáo không tự đổi theo.

## Cấu trúc

| Thư mục | Nội dung |
|---|---|
| `src/GraphLab.Core/` | Tầng miền, ứng dụng và lưu trữ — **không** tham chiếu Avalonia |
| `src/GraphLab.App/` | Giao diện Avalonia: Views, ViewModels, Controls |
| `tests/GraphLab.Tests/` | 134 ca kiểm thử, chia 79 (Minh) / 55 (Hùng) |
| `data/graphs/` | 12 bộ dữ liệu mẫu (đường đi, luồng, lưới nhất quán/không, tệp lỗi, cạnh âm, cạnh song song, thiếu toạ độ, không liên thông, lưới 6×6) |
| `diagrams/` | Nguồn PlantUML của mọi hình trong báo cáo; `graphlab-style.iuml` là bảng màu dùng chung |
| `diagrams/drawio/` | Bản chép `.drawio` của 7 sơ đồ, mở và sửa tay bằng diagrams.net |
| `report/` | Báo cáo Markdown, `figures/`, và script ghép/xuất `.docx` |
| `scripts/check_evidence.py` | Tám cổng kiểm minh chứng (điểm vào code, BR, `.trx`, sơ đồ lớp, ranh giới tầng, đường dẫn, Git, hình) |
| `scripts/render-figures.ps1` | Sinh lại sơ đồ và 7 ảnh giao diện trong `report/figures/` từ nguồn |
| `scripts/split-class-diagram.py` | Tách `diagrams/class-diagram.puml` thành 11 hình theo gói cho báo cáo |
| `scripts/puml-to-drawio.py` | Chép 7 sơ đồ `.puml` sang `diagrams/drawio/*.drawio` để sửa tay |
| `docs/` | `DEMO.md` (kịch bản 10 phút), `QA-BANK.md` (40 câu vấn đáp), `GIT-WORKFLOW.md` |

## Định dạng dữ liệu (CSV)

```
# dòng bắt đầu bằng # là chú thích
graph,<tên>,<DIRECTED|UNDIRECTED>
vertex,<id>,<nhãn>,<x>,<y>
edge,<from>,<to>,<trọng số>[,<sức chứa>]
```

Đỉnh có toạ độ là toạ độ **thuật toán** (dùng cho heuristic Euclid), tách khỏi toạ độ vẽ.
Id đỉnh không được chứa `->` hay `,`, để id cạnh sinh tự động `<from>-><to>` luôn đọc ngược
được duy nhất.

## Kiểm minh chứng trước khi nộp

```powershell
dotnet test tests\GraphLab.Tests --logger "trx;LogFileName=team69.trx"
python scripts\check_evidence.py --strict
```

## Dựng báo cáo

Nguồn duy nhất là `report/BAO-CAO.md` (khung) + `report/parts/part*.md`. Không sửa trực
tiếp tệp `.docx`/`.pdf`.

```powershell
python report\build_report.py --pdf
```

Script ghép các phần thành `report/build/BAO-CAO-full.md`, xuất
`report/BAO-CAO-GraphLab.docx` (trang bìa + mục lục là field TOC của Word) rồi xuất PDF
từ chính tệp `.docx` đó bằng Word, nên bản in và bản Word trùng nhau. Máy không có Word
thì script tự quay lại `xelatex` (khi đó bảng có định danh dài có thể tràn cột).

Hình trong báo cáo sinh từ `diagrams/*.puml` bằng PlantUML; ảnh giao diện sinh bằng
`GraphLab.App.exe --render`, không chụp màn hình tay.

# Phần V — Cài đặt, đóng gói và kiểm thử

> Ứng với mục **"Đóng gói (2 điểm)"** — các dòng 17, 18, 19, 20.

## V.1. Cấu trúc dự án và đóng gói

### Cây thư mục

```
OOP-end-term report/
├── GraphLab.sln                # 3 project
├── global.json                 # ghim SDK 10.0.404, latestPatch
├── src/
│   ├── GraphLab.Core/          # miền + ứng dụng + lưu trữ
│   │   ├── Model/              # 15 lớp thực thể + 5 kiểu hỗ trợ
│   │   ├── Algorithms/         # 3 thuật toán, 2 heuristic, 3 factory
│   │   ├── Steps/              # Command + Observer
│   │   ├── Layout/             # bố trí: radial, layered, force, coordinates, auto + LayoutMetrics
│   │   ├── Rendering/          # hình học cạnh, nhãn, toạ độ
│   │   ├── Persistence/        # IGraphRepository + CSV + JSON
│   │   ├── Services/           # GraphService (BR9)
│   │   ├── Error/              # 3 lớp ngoại lệ
│   │   └── Util/               # Fmt
│   └── GraphLab.App/           # Avalonia: Views, ViewModels, Controls
│       ├── ViewModels/         # GraphViewModel, ResultViewModel
│       └── Controls/           # GraphCanvas, Renderer, Playback
├── tests/GraphLab.Tests/       # 18 tệp kiểm thử, 134 ca
├── diagrams/                   # PlantUML (.puml) + graphlab-style.iuml
├── report/                     # Markdown + figures/ (PNG sinh tự động)
├── data/graphs/                # 12 bộ dữ liệu mẫu
├── scripts/check_evidence.py   # 8 cổng minh chứng
├── scripts/render-figures.ps1  # sinh sơ đồ + 7 ảnh giao diện
├── scripts/split-class-diagram.py  # tách sơ đồ lớp theo gói
├── docs/                       # DEMO, QA-BANK, GIT-WORKFLOW, evidence/
└── dist/                       # sản phẩm đóng gói (không commit)
```

**Kích thước:** 73 tệp `.cs` trong `src/` (4 753 dòng không trống), 18 tệp kiểm thử, 134 ca kiểm thử.

### Ghim SDK

`global.json`:

```json
{
  "sdk": {
    "version": "10.0.404",
    "rollForward": "latestPatch",
    "allowPrerelease": false
  }
}
```

Máy phát triển có ba SDK (8.0.416, 10.0.101, 10.0.404). Không ghim thì hai máy có thể
build bằng SDK khác nhau, sinh `obj/` khác nhau và gặp lỗi "máy tôi chạy được". Giá trị
`version` là sàn chứ không phải bản chính xác: `rollForward: latestPatch` chấp nhận mọi
bản vá trong cùng dải `10.0.4xx` nhưng không nhảy sang 10.0.101 hay 8.0.416, vì hai dải
đó khác feature band và có thể khác hành vi biên dịch.

Chọn .NET 10 vì .NET 8 đã hết hỗ trợ ngày 10/11/2026. Avalonia 12.2.1 khai dependency
cho cả `net8.0` và `net10.0`.

### Đóng gói — một tệp chạy được

```powershell
dotnet publish src\GraphLab.App -c Release -r win-x64 `
  --self-contained true -p:PublishSingleFile=true `
  -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:EnableCompressionInSingleFile=true -o dist
```

Kết quả: **`dist/GraphLab.App.exe`, 47.5 MB, một tệp duy nhất**, kèm `dist/data/graphs/`.

Ba tính chất đã kiểm:

| Tính chất | Cách kiểm |
|---|---|
| Chạy trên máy **không có .NET** | `--self-contained` — runtime nằm trong tệp exe |
| Chạy từ thư mục **đã copy** sang chỗ khác | Đã copy sang `D:/Temp/` và chạy: mở được, nạp được dữ liệu |
| **Không** có đường dẫn tuyệt đối | Cổng 6 quét `src/` tìm `C:\`, `D:\`, `/home/` — 0 kết quả |

**Đường dẫn dữ liệu tương đối.** Chương trình tìm dữ liệu mẫu bằng cách đi ngược lên từ
thư mục tệp chạy cho tới khi gặp `data/graphs/` (hàm dựng `MainWindow` gọi bước này).
Không thấy thì nó mở với đồ thị rỗng thay vì báo lỗi, nên chạy được từ bất kỳ thư mục nào.

`PublishSingleFile` gom `GraphLab.App.dll` cùng các native library của Avalonia vào một
tệp. Thiếu `IncludeNativeLibrariesForSelfExtract` thì phần native vẫn nằm rời và exe copy
một mình sẽ không chạy.

### Mười hai bộ dữ liệu có vai trò kiểm chứng

| Tệp | Vai trò | Điều nó chứng minh |
|---|---|---|
| `small-weighted.csv` | 5 đỉnh vô hướng | Dijkstra: `A→E = 11` qua `A,C,B,D,E` |
| `flow-directed.csv` | Mạng CLRS Hình 26.1 | Ford–Fulkerson: luồng cực đại **23**, min-cut **23** |
| `grid-consistent.csv` | Lưới 5×4, `w ≥ d` | A\* hợp lệ; cặp `00→04`: Dijkstra chốt 11, A\* chốt 5 |
| `grid-inconsistent.csv` | Lưới, `w < d` | BR7 **từ chối**, không tự thay bằng `h = 0` |
| `malformed.csv` | Dòng 5 sai | BR8 báo **đúng số dòng** |
| `directed-weighted.csv` | 6 đỉnh có hướng, **không** sức chứa | Dijkstra `s→t = 11`; Ford–Fulkerson → **BR5** (thiếu sức chứa từng cạnh) |
| `negative-edge.csv` | Một cạnh `w = −1.5` | BR3 **cho nạp**; Dijkstra/A\* → **BR12**, 0 bước |
| `parallel-loop.csv` | Cạnh song song + cạnh tự thân | id `A->B`, `A->B#2`, `C->C`; Dijkstra `A→C = 6`; vẽ chùm cung hai phía và vòng phía trên đỉnh |
| `no-coords.csv` | Toạ độ thuật toán để trống | A\* + Euclid → **BR7** (thiếu toạ độ); Dijkstra `A→D = 6` |
| `disconnected.csv` | Tam giác, cặp rời, đỉnh cô lập | `A→F` → "không có đường đi"; `D→E = 1` |
| `mesh-6x6.csv` | Lưới 6×6, 36 đỉnh 60 cạnh, `w = d` | A\* hợp lệ trên đồ thị lớn hơn: `00→05` Dijkstra chốt 16, A\* chốt 6; `00→55 = 1000` |
| `vietnam-roads.csv` | Mạng đường bộ 35 thành phố, `w ≥ d` | Đồ thị thực tế lớn: A\* + Euclid hợp lệ (`hanoi→hcm = 1615`, A\* chốt 24, Dijkstra chốt 28); thử bố trí và zoom/pan |

Sáu bộ thêm sau (`directed-weighted` trở đi) mỗi bộ nhắm vào một nhánh mà năm bộ đầu
chưa chạm tới: BR5 theo từng cạnh, BR12, cạnh song song và cạnh tự thân, BR7 thiếu toạ
độ, đồ thị không liên thông, và một đồ thị đủ lớn để thử zoom/pan. Chúng cũng là dữ liệu
để ca `AllSampleDatasetsLoad_ExceptTheDeliberatelyBrokenOne` quét qua.

## V.2. Giao diện và hình ảnh

![Hình H8a — Dijkstra trên small-weighted, bước 0/18](../figures/ui-dijkstra-start.png){width=80%}

*Hình H8a — cùng một lần chạy, bước đầu: chưa đỉnh nào được chốt, chưa có nhãn.*

![Hình H8b — cùng lần chạy, bước 9/18](../figures/ui-dijkstra-mid.png){width=80%}

*Hình H8b — bước giữa: `A=0, C=1, B=3, D=9` đã chốt (tô xanh), `E` chưa.*

![Hình H8c — cùng lần chạy, bước 18/18: A→E = 11](../figures/ui-dijkstra.png){width=80%}

*Hình H8c — bước kết quả: đường `A → C → B → D → E` nối nét đứt, chi phí 11.*

Ba ảnh H8a–H8c là cùng một lần chạy Dijkstra trên `small-weighted`, ở ba mốc thời gian
khác nhau của cùng một timeline.

![Hình H8d — Ford–Fulkerson trên flow-directed, luồng cực đại 23](../figures/ui-ford-fulkerson.png){width=80%}

*Hình H8d — Ford–Fulkerson trên `flow-directed`: luồng cực đại 23. Nhãn cạnh dạng
`luồng/sức chứa`.*

![Hình H8e — A\* + Euclid trên grid-consistent, cặp 00→04](../figures/ui-astar.png){width=80%}

*Hình H8e — A\* + Euclid trên `grid-consistent`, cặp `00 → 04`: chốt **5** đỉnh.*

![Hình H8f — Dijkstra trên cùng lưới và cùng cặp đỉnh](../figures/ui-dijkstra-grid.png){width=80%}

*Hình H8f — Dijkstra trên cùng lưới, cùng cặp đỉnh: chốt **11** đỉnh. Cùng chi phí 400,
khác số đỉnh chốt.*

![Hình H8g — cùng lưới, cùng cặp đỉnh, bố trí theo lực](../figures/ui-force-grid.png){width=80%}

*Hình H8g — cùng lưới, cùng cặp đỉnh, bố trí theo lực (`force`): các cạnh ngắn và đều
hơn, cấu trúc lưới dễ đọc. Kết quả thuật toán không đổi.*

**Năm chiến lược bố trí.** Bố trí ảnh hưởng tới cách đọc hình chứ không ảnh hưởng kết quả
thuật toán. Hai thước đo lấy từ lý thuyết graph drawing — số giao cắt (crossing number) và
độ dài cạnh trung bình — được gom vào `LayoutMetrics` (chấm điểm bằng số thuần trên
`LayoutResult`), và `LayoutQualityTests` / `AutoLayoutTests` dùng chung bộ chấm đó:

| Bố trí | Cách đặt | Dùng khi |
|---|---|---|
| `radial` | vòng tròn, thứ tự quanh vòng theo **lượt duyệt sâu** (DFS) từ đỉnh bậc cao nhất | đồ thị nhỏ nhiều chu trình; ổn định, đối xứng |
| `layered` | mỗi mức BFS một hàng, trong hàng xếp theo **trọng tâm** của hàng trên; quá sâu thì chia cột kiểu con rắn | đồ thị có hướng, thấy được quan hệ “trên → dưới” |
| `force` | lực đẩy giữa mọi cặp đỉnh, lực hút dọc mỗi cạnh (Fruchterman–Reingold, tất định); khởi đầu từ **toạ độ thuật toán** nếu mọi đỉnh có (lưới/bản đồ giữ dáng), nếu không thì vòng tròn; sau đó `LayoutRefinement.SpaceOut` giãn các đỉnh quá sát | đồ thị không có toạ độ; cấu trúc tự bộc lộ |
| `coordinates` | dùng thẳng **toạ độ thuật toán** đã ghi trên đỉnh (given embedding), chuẩn hoá giữ tỉ lệ rồi giãn cách; thiếu toạ độ ở bất kỳ đỉnh nào thì uỷ quyền cho `force` | đồ thị đã kèm hình vẽ của nó: lưới, bản đồ, mạng CLRS — lưới vuông đúng dáng, bản đồ đúng địa lý |
| `auto` | **không có công thức riêng**: uỷ quyền cho bố trí được chọn — mọi đỉnh có toạ độ → `coordinates`; rừng (cây) → `radial`; có hướng và không chu trình (DAG) → `layered`; còn lại (có chu trình) → `force` | người dùng không muốn chọn tay; kết quả **trùng đúng** bố trí được chọn |

Đo trên `grid-consistent` (20 đỉnh, 31 cạnh): thứ tự quanh vòng theo id cho 50 giao cắt,
thứ tự theo lượt duyệt sâu còn 17, độ dài cạnh trung bình giảm từ 0,381 xuống 0,325.
Trên `flow-directed` (10 cạnh), con số tương ứng là 7/0,672 và 1/0,581. Duyệt rộng thay
vì duyệt sâu cho 97 giao cắt, tệ hơn cả thứ tự id, nên thử nghiệm đó bị loại. Bố trí lực
khởi đầu từ toạ độ thuật toán nếu mọi đỉnh có toạ độ (nếu không thì từ vòng tròn theo thứ
tự id), chạy 120 vòng lặp, biên độ giảm dần, rồi chuẩn hoá giữ tỉ lệ và đẩy các đỉnh gần
nhau ra xa (`LayoutRefinement`); không có yếu tố ngẫu nhiên nên cùng đồ thị cho cùng kết
quả từng bit. Lý do khởi đầu từ toạ độ: lưới 6×6 khởi đầu bằng vòng tròn rơi vào một
cân bằng **hình thoi xiên** (mọi cạnh dài bằng nhau nhưng hình bị kéo lệch, 21 giao cắt);
tăng số vòng lặp (120 → 600) không thoát khỏi cực tiểu đó, còn khởi đầu từ lưới thật thì
giữ được dáng lưới vuông (0 giao cắt). Vì thế khi đã có toạ độ thì `coordinates` còn tốt
hơn `force`: dùng thẳng toạ độ, không để lực bẻ hình nữa.

Bảng đo của `LayoutMetrics` trên toàn bộ bộ dữ liệu mẫu (ô là **giao cắt / độ dài cạnh
trung bình**; `auto` ghi bố trí thực sự được chọn) — số sinh bằng cùng bộ chấm mà kiểm
thử dùng, không đếm tay:

| Bộ dữ liệu | `radial` | `layered` | `force` | `coordinates` | `auto` |
|---|---:|---:|---:|---:|---|
| `small-weighted` | 0 / 0,656 | 0 / 0,380 | 0 / 0,324 | 0 / 0,448 | `coordinates` |
| `grid-consistent` | 17 / 0,325 | 0 / 0,203 | 0 / 0,209 | 0 / 0,220 | `coordinates` |
| `grid-inconsistent` | 17 / 0,325 | 0 / 0,203 | 0 / 0,209 | 0 / 0,220 | `coordinates` |
| `mesh-6x6` | 53 / 0,245 | 0 / 0,238 | 0 / 0,173 | 0 / 0,176 | `coordinates` |
| `flow-directed` | 1 / 0,581 | 0 / 0,413 | 0 / 0,281 | 0 / 0,313 | `coordinates` |
| `directed-weighted` | 4 / 0,601 | 0 / 0,342 | 0 / 0,383 | 0 / 0,336 | `coordinates` |
| `no-coords` | 0 / 0,622 | 0 / 0,489 | 0 / 0,622 | 0 / 0,622 | `force` |
| `negative-edge` | 0 / 0,622 | 0 / 0,489 | 0 / 0,440 | 0 / 0,440 | `coordinates` |
| `parallel-loop` | 0 / 0,704 | 0 / 0,626 | 0 / 0,678 | 0 / 0,497 | `coordinates` |
| `disconnected` | 0 / 0,521 | 0 / 0,668 | 0 / 0,108 | 0 / 0,274 | `coordinates` |
| `vietnam-roads` | 1 / 0,255 | 5 / 0,160 | 21 / 0,168 | 9 / 0,106 | `coordinates` |

Bảng này thay cho câu khẳng định “bố trí này đẹp hơn bố trí kia”: trên lưới, `layered`,
`force` và `coordinates` cùng cho 0 giao cắt, còn `radial` 17–53. Hai ca `no-coords` và
`negative-edge` có cùng cấu trúc (chu trình 4 đỉnh) nhưng số đo khác nhau — vì
`negative-edge` có toạ độ nên `coordinates`/`force` dùng chúng, còn `no-coords` không có
nên `coordinates` uỷ quyền cho `force` khởi đầu từ vòng tròn; đó là điều phải đúng. Trên
`vietnam-roads`, `coordinates` (9 giao cắt, cạnh 0,106) là bản đồ **địa lý thật** nên đọc
được như bản đồ; `layered` có ít giao cắt hơn (5) nhưng bẻ mạng đường thành hai cột con
rắn, mất ý nghĩa địa lý. `auto` chọn `coordinates` ở mọi bộ có toạ độ, và chỉ rơi về
`force` cho `no-coords`.

**Quy ước nét vẽ.** Hình được tô theo lối tối giản (tham chiếu Graphviz gallery và D3
force gallery): đỉnh là hình tròn tô mềm, **một viền mảnh** — đỉnh chưa chốt viền xám
`#64748B`, đã chốt viền xanh `#15803D` kèm một vòng trong mảnh cùng màu (phân biệt bằng
hình dạng chứ không chỉ bằng màu), đỉnh trên đường kết quả viền xanh dương, đường kết quả
là nét đứt xanh nhạt; cạnh xám nhạt `#94A3B8` 1,3 px, cạnh đang chú ý đỏ `#DC2626` 2,4 px;
nhãn trọng số là chữ xám trung tính trên nền trắng mờ **không viền**, cỡ nhỏ hơn, và tự ẩn
khi hết chỗ (hiện lại khi phóng to).

**Ảnh sinh bằng lệnh, không chụp màn hình.** Điểm vào `Program` có nhánh sau:

```powershell
GraphLab.App.exe --render out.png small-weighted.csv `
  dijkstra 0 A E --scale 2                                  # H8a
GraphLab.App.exe --render out.png small-weighted.csv `
  dijkstra 0.5 A E --scale 2                                # H8b
GraphLab.App.exe --render out.png small-weighted.csv `
  dijkstra 1 A E --scale 2                                  # H8c
GraphLab.App.exe --render out.png flow-directed.csv `
  ford-fulkerson 1 s t --scale 2                            # H8d
GraphLab.App.exe --render out.png grid-consistent.csv `
  astar 1 00 04 --scale 2                                   # H8e
GraphLab.App.exe --render out.png grid-consistent.csv `
  dijkstra 1 00 04 --scale 2                                # H8f
GraphLab.App.exe --render out.png grid-consistent.csv `
  astar 1 00 04 1 force --scale 2                           # H8g
```

Nhánh này gọi đúng `GraphViewModel.Run()` rồi `GraphCanvas.Render()` vào một
`RenderTargetBitmap`, không có đường tắt riêng cho báo cáo, nên ảnh trong báo cáo luôn
khớp chương trình đang nộp và sinh lại được sau mỗi lần sửa mã. Tham số phân đoạn được
đọc theo invariant culture (dấu `.`); nếu đọc theo culture hiện tại thì trên máy đặt dấu
`,` giá trị `0.5` bị hiểu thành `5` rồi kẹp về khung cuối (lỗi này ghi ở V.5).

**Độ phân giải in.** Ảnh 900×600 đem in ở bề rộng trang A4 thì nét chữ mảnh bị giãn và
mờ. Tham số `--scale 2` vẽ cùng khung nhìn đó ở 1800×1200: khung vẽ được đo và xếp ở
kích thước cũ rồi vẽ qua phép co giãn, nên phép tính bố trí, cỡ chữ theo điểm ảnh và
vùng nhìn không đổi — chỉ số điểm ảnh tăng gấp đôi. Cùng một dòng lệnh không có `--scale`
cho ra ảnh 900×600; đem hai ảnh 1× và 2× thu nhỏ về cùng cỡ thì lệch trung bình dưới
1,3/255 mỗi kênh màu, tức hai ảnh là cùng một hình. Sơ đồ PlantUML dùng chung bảng màu
trong `diagrams/graphlab-style.iuml` và vẽ ở `-Sdpi=200`. Sơ đồ lớp được
`scripts/split-class-diagram.py` tách thành 11 hình theo gói rồi cũng vẽ ở dpi 200 — sơ
đồ gộp (163 cm ở cỡ chữ 13 pt) in ra khổ A4 chỉ còn chữ cỡ 1,3 pt. Các sơ đồ và 7 ảnh
giao diện sinh lại bằng `scripts/render-figures.ps1`.

Còn một nhánh `--render-window <out.png> [rộng] [cao] [số_bước] [play] [thuật_toán]` vẽ
cả cửa sổ: cửa sổ được tạo ngoài màn hình, cho hiện một lần để Fluent dựng xong mẫu điều
khiển, chụp `window.Content` vào `RenderTargetBitmap` rồi đóng lại. Hai tham số cuối
dùng để soát hai đường hay hỏng: `play` bấm thật nút Phát rồi để đồng hồ chạy vài nhịp;
`astar` chọn sẵn thuật toán đó để xem ô heuristic có hiện ra không.

Giao diện chính xếp theo ba dải ngang. Trên cùng là menu Tệp/Trợ giúp, rồi thanh thiết
lập có nhãn trên từng ô: nhóm bài toán (thuật toán, heuristic, nguồn, đích), nhóm cách
nhìn (bố trí) và nút Chạy. Ô Heuristic chỉ hiện khi thuật toán là A\*
(`GraphViewModel.ShowHeuristic`), vì `AlgorithmFactory` bỏ qua tham số này với Dijkstra và
Ford–Fulkerson. Giữa là khung vẽ cùng thanh vận chuyển ngay bên dưới (◀ Bước trước, Bước
sau ▶, Phát, thanh tua, chỉ số bước `i/n`, Vừa khung); bên phải là panel Kết quả (số đo
lớn ở trên, tóm tắt bước đang xem ở dưới). Dưới cùng là thanh trạng thái, xuống tối đa
hai dòng cho thông điệp lỗi dài.

Nút Phát đổi chữ thành Tạm dừng khi đang phát (`GraphViewModel.PlayLabel`), và ba nút
bước cùng thanh tua tự tắt theo trạng thái timeline (`CanPlay`, `CanStepBack`,
`CanStepForward`) nên không bấm được vào thứ không có tác dụng. Mọi lần Chạy, mở đồ thị
hay kéo thanh tua đều dừng đồng hồ phát lại trước, để nó không phát tiếp lần chạy mới
hoặc kéo ngược thao tác người dùng. Lỗi nạp/lưu hiện ở cả thanh trạng thái lẫn panel kết
quả, vì panel là chỗ người dùng đang nhìn. Cửa sổ có `MinWidth`/`MinHeight` để thanh
thiết lập không bị cắt; panel kết quả cuộn được khi tóm tắt dài.

Phím tắt: `Ctrl+O` mở, `Ctrl+S` lưu, `Ctrl+0` vừa khung, `Space` phát/tạm dừng, `←`/`→`
lùi/tiến một bước, `+`/`-` phóng, `Ctrl`+mũi tên di chuyển khung. Các phím này nhường cho
ô chọn, thanh tua và nút đang có tiêu điểm, vì ở đó chúng đã có nghĩa riêng; Chạy là nút
mặc định nên `Enter` chạy được. Mỗi ô chọn và khung vẽ có tên trợ năng
(AutomationProperties) để trình đọc màn hình gọi đúng tên.

**Bốn việc phần vẽ phải làm đúng.** Mỗi việc có ca kiểm thử trong
`RenderingGeometryTests`, vì chúng là phép tính thuần và không cần giao diện:

| Việc | Cách làm |
|---|---|
| Nhãn không đè lên đỉnh hoặc nhãn khác | `LabelLayout.Place` thử lần lượt 5 vị trí dọc cạnh, lấy vị trí đầu tiên không giao với hộp đã chiếm; cùng một hàm dùng cho cả nhãn đỉnh |
| Cạnh song song không chồng nét | `EdgeCurveBuilder` gom cạnh theo cặp đầu mút rồi cho mỗi cạnh một độ cong lệch dần hai phía |
| Vòng tự thân | cùng builder, vẽ vòng phía trên đỉnh; nhiều vòng thì nới dần và xoay nhẹ |
| Mũi tên và mũi tên ngược | mũi tên xuôi đặt sát biên đỉnh theo tiếp tuyến của đường; cung thặng dư ngược vẽ nét đứt màu tím ở phía đối diện nhãn |

**Zoom và pan** nằm trong `ViewportTransform` (tầng miền, kiểm bằng số): cuộn chuột phóng
quanh vị trí con trỏ nên điểm đang xem không trôi, kéo chuột để di chuyển, nháy đúp hoặc
bấm Vừa khung để trở lại. Chỉ vị trí đi qua phép đổi hệ toạ độ; cỡ chữ, bán kính đỉnh và
độ cong cạnh là hằng số pixel, nhờ vậy phóng to không làm nhãn phình ra.

## V.3. Kiểm thử

### Số liệu lấy từ `.trx`, không đếm tay

```powershell
dotnet test tests\GraphLab.Tests --logger "trx;LogFileName=team69.trx"
# Passed! - Failed: 0, Passed: 134, Skipped: 0, Total: 134
```

Cổng 3 của `check_evidence.py` đọc tệp `.trx` (không đếm `[Fact]` trong mã) và lấy thuộc
tính `Owner` từ mỗi ca. Lý do là một `[Theory]` có 4 dòng `InlineData` là 4 ca thực thi,
nên đếm `[Fact]` sẽ báo sai.

Kết quả hiện tại: 134 ca, 0 thất bại — Minh 79, Hùng 55.

### Phân bố theo mô-đun

| Người | Tệp | Ca |
|---|---|---:|
| **Minh** | `EdgeHierarchyTests` (13), `StepRecorderTests` (10), `RenderingGeometryTests` (7), `LayoutQualityTests` (7), `AutoLayoutTests` (9), `GraphInvariantsTests` (6), `AlgorithmParametersTests` (5), `CsvRepositoryTests` (8), `GraphViewModelTests` (8), `JsonRepositoryTests` (3), `ResidualNetworkTests` (3) | **79** |
| **Hùng** | `LayoutTests` (17), `FordFulkersonTests` (9), `DijkstraTests` (7), `AStarTests` (7), `RenderingGeometryTests` (5), `AlgorithmFactoryTests` (4), `GraphServiceTests` (4), `AutoLayoutTests` (2) | **55** |
| Hùng — nhánh `demo/grid-layout` | `GridLayoutTests` (4) | **+4 → 138** |

Con số trên là 134 ca trên `master`; bốn ca `GridLayoutTests` chỉ tồn tại trên nhánh
`demo/grid-layout`, nên tổng khi áp patch là 138. Cả hai con số đều lấy từ `.trx`.

Hai người đều vượt mục tiêu 14 ca/người.

### Mười một ca tiêu biểu (đầu vào → kỳ vọng → kết quả)

| Ca | Đầu vào | Kỳ vọng | Kết quả |
|---|---|---|---|
| `Dijkstra_FindsExpectedCostOnSmallWeighted` | `small-weighted`, `A→E` | chi phí 11, đường `A,C,B,D,E` | ĐẠT |
| `Dijkstra_DiscardsStaleQueueEntry_WhenVertexImprovesAfterInsertion` | đồ thị 4 đỉnh, `a→b=10` và `a→c→b=2` | chốt 4, lấy khỏi hàng đợi 5 (1 mục cũ bị bỏ) | ĐẠT |
| `AStar_SettlesFewerVerticesThanDijkstra` | `grid-consistent`, `00→04` | A\* chốt ít hơn Dijkstra | ĐẠT (5 so với 11) |
| `BR07_EuclideanHeuristicRejectsInconsistentGeometry` | `grid-inconsistent` | ném `ValidationException` mã BR7 | ĐẠT |
| `BR07_RejectionHappensBeforeAnyStepIsRecorded` | như trên | `recorder.Count == 0` | ĐẠT |
| `FordFulkerson_ComputesMaxFlow23OnClrsNetwork` | `flow-directed` | luồng 23 **và** min-cut 23 | ĐẠT |
| `FordFulkerson_FlowConservation_HoldsOnEveryEdgeLabel` | `flow-directed` | mọi nhãn `0 ≤ f ≤ c`; `Σf(s→·) = Σf(·→t) = 23` | ĐẠT |
| `BR08_MalformedWeightReportsLineNumber` | `malformed.csv` | `Issues[0].Line == 5` | ĐẠT |
| `BR09_FailedLoadKeepsPreviousGraphIntact` | nạp tốt rồi nạp tệp lỗi | `Current` **vẫn là** đồ thị cũ (so sánh tham chiếu) | ĐẠT |
| `BR10_FlowStep_UndoRestoresResidualCapacity` | đẩy luồng rồi `StepBack` | sức chứa dư trở về giá trị trước | ĐẠT |
| `RadialOrderingProducesFewerCrossingsThanOrderingById` | `grid-consistent` | thứ tự theo lượt duyệt sâu ít giao cắt hơn thứ tự id | ĐẠT (17 so với 50) |

### Cách kiểm những thứ khó kiểm

| Thứ khó | Cách làm |
|---|---|
| "Timeline và trạng thái không lệch nhau" | `SeekTo(0)` rồi kiểm trạng thái rỗng, `SeekTo(Count)` rồi kiểm trạng thái cuối — đi cả hai chiều |
| "Undo không trôi sau nhiều lần tua" | `Apply`/`Undo` **ghi lại giá trị**, không tính ngược — nên không có sai số tích luỹ để test |
| "Đổi bố trí không đổi kết quả" | `ChoosingALayoutDoesNotChangeTheAlgorithmResult` so đường đi và chi phí giữa hai lần chạy |
| "Core không phụ thuộc giao diện" | 134 ca chạy **không** khởi tạo Avalonia + cổng 5 quét mã nguồn |
| "Bố trí này đẹp hơn bố trí kia" | không kiểm bằng mắt: `LayoutQualityTests` đếm **số giao cắt** và **độ dài cạnh trung bình** của `LayoutResult` rồi so hai cách xếp (xem V.2) |

**Điều bộ kiểm thử không chứng minh:** rằng các ca kiểm thử có ý nghĩa. Nhóm giới hạn rủi
ro này bằng cách mỗi ca phải kiểm một giá trị cụ thể (11, 23, 400, dòng 5) chứ không
chỉ kiểm "không ném ngoại lệ".

## V.4. Xử lý ngoại lệ và cấu hình

### Ba lớp ngoại lệ

| Lớp | Khi nào ném | Bắt ở đâu |
|---|---|---|
| `GraphLabException` (cơ sở) | — | — |
| `ValidationException` | Dữ liệu vi phạm BR1–BR7, BR10 | `GraphViewModel.Run` (hiện `StatusText`), `MainWindow.OnOpen` |
| `GraphFormatException` | Tệp không tồn tại, sai cú pháp JSON, thiếu header CSV | `MainWindow.OnOpen` |

`ValidationException` mang theo `IReadOnlyList<ValidationIssue>`; mỗi issue có `Message`
và `Line` (nullable). Nhờ vậy tầng giao diện hiển thị được nhiều lỗi cùng lúc kèm số
dòng, thay vì chỉ lỗi đầu tiên.

### Chiến lược bắt ngoại lệ

| Ranh giới | Chiến lược | Lý do |
|---|---|---|
| Repository | **Ném** `ValidationException` / `GraphFormatException` | Tầng này biết chính xác chỗ sai nhưng không biết cách hiển thị |
| `GraphService.Load` | **Không bắt** — để ngoại lệ đi qua | Bắt ở đây sẽ phải quyết định "đồ thị cũ giữ hay bỏ", mà đó là BR9: không có phép gán thì không cần bắt |
| `GraphViewModel.Run` | Bắt `GraphLabException` và `ArgumentException`, đặt `StatusText` **và** `ResultViewModel.ShowError` | Đây là biên giữa nghiệp vụ và giao diện — lý do hiện ở cả thanh trạng thái (tối đa 2 dòng, có tooltip) lẫn panel kết quả, chỗ người dùng đang nhìn |
| `MainWindow` | Bắt `Exception` cho I/O, hiện thông điệp | Lỗi hệ điều hành (quyền ghi) không phải lỗi nghiệp vụ |

Không có khối `catch` rỗng nào trong mã nguồn. Kiểm bằng cách đọc: có 8 khối `catch`, tất
cả đều hoặc đặt `StatusText`, hoặc chuyển thành kiểu ngoại lệ khác có thông điệp.

### Cấu hình

Dự án không có tệp cấu hình bên ngoài. Lý do và hệ quả:

| Thứ thường nằm trong config | Ở dự án này |
|---|---|
| Đường dẫn dữ liệu | Tính tương đối từ thư mục tệp chạy (`MainWindow` đi ngược lên tìm `data/graphs/`), không hard-code |
| Khoá API, chuỗi kết nối | Không có (không có mạng, không có CSDL) |
| Tham số thuật toán | Người dùng chọn trên giao diện, không phải hằng số trong file |
| Nhịp phát lại | Hằng số 350 ms trong `PlaybackController` — đổi thì sửa một chỗ |

Việc không có tệp cấu hình là quyết định có chủ ý. Bốn giá trị trên đều không thay đổi
theo môi trường, nên thêm `appsettings.json` chỉ tạo thêm một chỗ có thể lỗi (tệp thiếu,
JSON sai) mà không giải quyết vấn đề gì. Yêu cầu của dòng 19 là không gán cứng đường dẫn,
và điều đó được kiểm bằng cổng 6. Cấu hình sinh ra để tách những gì thay đổi theo môi
trường; ở dự án này chỉ có đường dẫn dữ liệu như vậy, và nó được tính tương đối từ vị trí
tệp chạy.

## V.5. Quản lý mã nguồn

### Quy ước

- Nhánh chính là `master`; nhánh tính năng `feature/<việc>` dùng khi một việc kéo dài
  nhiều ngày và hợp nhất bằng `--no-ff`. Trong đợt này phần lớn commit chỉ là một tệp báo
  cáo độc lập nên đi thẳng `master`; nhánh mở rộng `demo/grid-layout` được giữ riêng làm
  bằng chứng.
- Thông điệp commit theo dạng `type(scope): mô tả`, với `feat`, `fix`, `docs`, `test`,
  `refactor`, `chore`.
- Trước khi commit: `dotnet build` xanh và `dotnet test` xanh.

### Chín lỗi thật đã sửa (có ca kiểm thử hồi quy)

| Lỗi | Triệu chứng | Nguyên nhân | Ca kiểm thử |
|---|---|---|---|
| Bộ dữ liệu A\* không chứng minh gì | A\* chốt đúng 20 đỉnh như Dijkstra, chênh lệch 0 | nguồn/đích ở hai góc đối diện ⇒ mọi đỉnh nằm trên đường đơn điệu | `AStar_SettlesFewerVerticesThanDijkstra` |
| Nhãn luồng thiếu ở cạnh không được đẩy | Canvas vẽ trọng số `0` trên mạng luồng | chỉ cập nhật nhãn cho cạnh nằm trên đường tăng luồng | `FordFulkerson_FlowConservation_HoldsOnEveryEdgeLabel` |
| Bố trí phân tầng lật ngược | Nguồn (mức 0) vẽ ở đáy | nhầm chiều trục y | `LayeredPutsSourceAboveItsNeighbours` |
| Nhãn cạnh chỉ cộng, không trừ khi huỷ luồng | Đẩy trên cung ngược làm cạnh gốc hiện `1/1` trong khi luồng thật đã về `0` | nhãn cộng `bottleneck` cho mọi cung trên đường, kể cả cung ngược | `FordFulkerson_CancelsFlowThroughReverseArc_AndLabelFollowsTheDecrease` |
| Mở đồ thị khác xong, Nguồn/Đích trống trơn | nạp `grid-consistent` xong thì hai combo rỗng, bấm Chạy báo `BR6: đỉnh nguồn '' …` | `SetGraph` chọn nguồn/đích mặc định **trước** khi báo đổi danh sách đỉnh: combo còn giữ danh sách cũ, xoá lựa chọn rồi ghi `null` ngược vào ViewModel | `SetGraph_AnnouncesNewVertexListBeforeNewEndpoints`, `NullFromComboBox_IsCoercedToEmptyString_InsteadOfClearingTheEndpoint` |
| Ảnh H8b giống hệt H8c | Phân đoạn `0.5` bị hiểu thành `5` rồi kẹp về khung cuối | `double.TryParse` đọc theo culture hiện tại (máy đặt dấu `,`) | kiểm bằng mắt trên cặp ảnh H8b/H8c, sửa bằng cách đọc theo **văn hoá bất biến** (`InvariantCulture`) |
| Đang phát mà bấm **Chạy**, mở đồ thị hay kéo thanh tua | Đồng hồ phát tiếp lần chạy mới; kéo thanh tua để xem một bước thì nhịp sau kéo đi tiếp | `OnRun`/`OnOpen` không gọi `_playback.Stop()`, `Run()` không tắt `IsPlaying`, thao tác tay không dừng đồng hồ | `PlayLabel_FollowsIsPlaying_AndRunStopsPlayback`, `SetGraph_StopsPlayback_AndStopPlaybackIsIdempotent` |
| Nút **Phát** vẫn ghi "Phát" khi đang phát | Người dùng không biết bấm lần nữa là tạm dừng | `Content` viết cứng trong `.axaml`, không bind theo `IsPlaying` | `PlayLabel_FollowsIsPlaying_AndRunStopsPlayback` |
| Timeline rỗng mà **Phát** / **Bước sau** vẫn bấm được | Bấm xong không có gì xảy ra; `TogglePlay` bật cờ lên rồi đồng hồ tắt ngay ở nhịp đầu | không bind `IsEnabled`, và `TogglePlay` không chặn khi Recorder chưa có bước nào | `TogglePlay_WithoutSteps_LeavesIsPlayingFalse`, `StepButtons_AreDisabledAtTimelineEnds` |

Mỗi lỗi đều có ca kiểm thử sẽ đỏ nếu lỗi quay lại. Riêng lỗi `--render` không có ca tự
động: nó nằm ở nhánh dòng lệnh của tầng trình bày, nơi bộ kiểm thử cố ý không chạm tới.

Ba lỗi giao diện nữa chỉ kiểm được bằng mắt, vì chúng nằm ở `.axaml` và ở hàm dựng cửa
sổ. Thứ nhất, hệ điều hành ở chế độ Tối làm Fluent đổi màu chữ thành trắng trên nền sáng
viết cứng; cách vá là ghim biến thể Sáng. Thứ hai, `dotnet run` không thấy dữ liệu mẫu vì
chỉ tìm cạnh tệp chạy; cách vá là tìm ngược lên gốc repo. Thứ ba, khi bấm Phát thì số bước
nhảy nhưng thanh tua đứng im (cửa sổ chỉ nghe `TotalSteps` để đồng bộ thanh tua, còn lúc
phát chỉ `CurrentIndex` đổi), và hết bước thì `TogglePlay` thấy đã ở cuối nên tua về 0 rồi
bật lại cờ đang phát; cách vá là nghe cả `CurrentIndex` và sửa điều kiện dừng. Cả ba được
soát bằng ảnh `--render-window out.png 1100 680 2 play`, ảnh cho `12/18` với thanh tua
đúng vị trí.

### Phân công theo mô-đun

| Mảng | Minh | Hùng |
|---|---|---|
| Mã nguồn | `Model`, `Steps`, `Persistence`, `Services`, `Error`, `Util`, `Rendering` | `Algorithms`, `Layout`, `App` (View, ViewModel, Control) |
| Kiểm thử | 79 ca | 55 ca |
| Báo cáo | Phần I, II | Phần III, IV, V, mục AI |
| Khác | `diagrams/`, `scripts/` | `docs/DEMO.md`, nhánh mở rộng, đóng gói |

Trên `master` tại HEAD (`21018f2`), lịch sử có 76 commit (không tính merge): `minhlol` 66
và `Đoàn Việt Hùng` 10 — cổng 7 đạt (Phụ lục D.3).

## V.6. Kết luận và hạn chế

### Đối chiếu mục tiêu ban đầu

| Mục tiêu | Kết quả | Bằng chứng |
|---|---|---|
| Cài đặt đúng ba thuật toán | Đạt | 134 ca kiểm thử; luồng 23 khớp CLRS; chi phí 11 và 400 khớp tính tay |
| Kiến trúc tách rời, Core không biết UI | Đạt | Cổng 5: 0 vi phạm; 134 ca chạy không khởi tạo Avalonia |
| Timeline tua lui/phát lại được, có giải thích | Đạt | Command + Observer; 10 ca cho `StepRecorder` |
| Đóng gói chạy được trên máy khác | Đạt | Một tệp exe 47.5 MB, chạy từ thư mục copy, không cần .NET |
| Tám use case | Đạt | Bảng đặc tả I.3; cổng 1 kiểm điểm vào code |

### Hạn chế đã biết

1. **Chưa có thuật toán nào xử lý được cạnh âm.** Cạnh âm là dữ liệu hợp lệ (BR3), nhưng
   cả hai thuật toán tìm đường đều chốt đỉnh vĩnh viễn, nên BR12 từ chối thay vì trả lời
   sai (lý do ở I.5). Thêm một thuật toán như vậy là việc của tương lai.
2. **Id cạnh do `Graph` cấp, không do tệp quyết định.** Cạnh song song đã biểu diễn được:
   `Graph.NextEdgeId` cấp `A->B`, rồi `A->B#2`, `A->B#3`… Nhưng id đó là **sinh tự động**,
   nên id đỉnh vẫn bị cấm chứa `->` và `,`, và một id cạnh sửa tay trong tệp sẽ không được
   giữ nguyên qua vòng đọc–ghi; muốn id tường minh thì phải đổi định dạng dữ liệu.
3. **A\* chỉ tối ưu khi BR7 thoả.** Hình học không nhất quán thì hệ thống từ chối chứ
   không tự thay bằng `h = 0`; nếu người dùng chọn tường minh `ZeroHeuristic` thì A\* suy
   biến thành Dijkstra và không cắt được đỉnh.
4. **Không có đồ thị động.** Thêm/xoá đỉnh khi đang chạy sẽ buộc mỗi bước phải mô tả cả
   thay đổi cấu trúc, không chỉ thay đổi trạng thái — thay đổi bản chất timeline.
5. **Lỗi `Undo()` không tự báo.** Nếu một bước hoàn tác sai, chương trình chỉ tua sai chứ
   không ném ngoại lệ. `FlowStateStep` có kiểm trạng thái trước/sau nên bắt được trường
   hợp lệch, nhưng các bước chỉ đổi hiển thị thì không. Đây là giá phải trả của thiết kế
   "timeline là bản ghi".
6. **Số commit theo người.** Cổng 7 cần ≥10 commit mỗi người. Tại HEAD `21018f2`, lịch sử
   có `minhlol` 66 và `Đoàn Việt Hùng` 10 — cổng 7 đạt. Điều kiện thật là mỗi người ≥ 10
   commit dưới một tên duy nhất, nên trước đó nhóm đã gộp hai tên hiển thị của Minh về một
   (Phụ lục D.3).

### Hướng phát triển

1. Bellman–Ford để minh hoạ giới hạn của Dijkstra với cạnh âm.
2. Tối ưu số giao cắt bằng vòng lặp hoán vị trong hàng (barycentre mới chạy **một** lượt).
3. Lưu timeline ra JSON để phát lại trên trình duyệt.
4. So sánh hai thuật toán song song trên cùng canvas.
5. Ảo hoá canvas cho đồ thị lớn (hiện tại vẽ toàn bộ mỗi khung).

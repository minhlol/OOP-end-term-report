# Phần V — Cài đặt, đóng gói và kiểm thử

> Ứng với mục **"Đóng gói (2 điểm)"** — các dòng 17, 18, 19, 20.

## V.1. Cấu trúc dự án và đóng gói

### Cây thư mục

```
OOP-end-term report/
├── GraphLab.sln                    # 3 project
├── global.json                     # ghim SDK 10.0.404 (sàn), rollForward: latestPatch
├── src/
│   ├── GraphLab.Core/              # tầng miền + ứng dụng + lưu trữ (không Avalonia)
│   │   ├── Model/                  # 15 lớp thực thể + 5 kiểu hỗ trợ
│   │   ├── Algorithms/             # 3 thuật toán, 2 heuristic, 3 factory
│   │   ├── Steps/                  # Command + Observer
│   │   ├── Layout/                 # 3 chiến lược bố trí: radial, layered, force
│   │   ├── Rendering/              # hình học cạnh, xếp nhãn, hệ toạ độ khung nhìn
│   │   ├── Persistence/            # IGraphRepository + CSV + JSON
│   │   ├── Services/               # GraphService (BR9)
│   │   ├── Error/                  # 3 lớp ngoại lệ
│   │   └── Util/                   # Fmt
│   └── GraphLab.App/               # Avalonia: Views, ViewModels, Controls
│       ├── ViewModels/             # GraphViewModel, ResultViewModel
│       └── Controls/               # GraphCanvas, GraphRenderer, PlaybackController
├── tests/GraphLab.Tests/           # 17 tệp kiểm thử, 112 ca
├── diagrams/                       # nguồn PlantUML (.puml) — sinh hình bằng script
├── report/                         # báo cáo Markdown + figures (PNG sinh tự động)
├── data/graphs/                    # 11 bộ dữ liệu mẫu
├── scripts/check_evidence.py       # 8 cổng minh chứng
├── docs/                           # DEMO, QA-BANK, GIT-WORKFLOW, HANDOFF-HUNG, evidence/, demo/
└── dist/                           # sản phẩm đóng gói (không commit)
```

**Kích thước:** 69 tệp `.cs` trong `src/` (3 900 dòng không trống), 17 tệp kiểm thử, 112 ca kiểm thử.

### Ghim SDK

`global.json`:

```json
{ "sdk": { "version": "10.0.404", "rollForward": "latestPatch", "allowPrerelease": false } }
```

Lý do: máy phát triển có **ba** SDK (8.0.416, 10.0.101, 10.0.404). Không ghim thì hai
máy có thể build bằng SDK khác nhau, sinh `obj/` khác nhau, và lỗi "máy tôi chạy được"
xuất hiện. `version` là **sàn**, không phải bản chính xác: `rollForward: latestPatch`
chấp nhận mọi bản vá trong cùng dải `10.0.4xx` (máy có 10.0.405 dùng 405, máy chỉ có
10.0.404 dùng 404) nhưng **không** nhảy sang 10.0.101 hay 8.0.416 — hai dải đó khác
feature band nên có thể khác hành vi biên dịch. Nhờ vậy hai máy không phải cài đúng một
bản vá giống nhau, mà vẫn không âm thầm lệch dải.

Chọn .NET 10 vì **.NET 8 đã hết hỗ trợ ngày 10/11/2026** — không phải lựa chọn thẩm mỹ.
Avalonia 12.2.1 khai dependency cho cả `net8.0` và `net10.0`.

### Đóng gói — một tệp chạy được

```powershell
dotnet publish src\GraphLab.App -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:EnableCompressionInSingleFile=true -o dist
```

Kết quả: **`dist/GraphLab.App.exe`, 47.5 MB, một tệp duy nhất**, kèm `dist/data/graphs/`.

Ba tính chất đã kiểm:

| Tính chất | Cách kiểm |
|---|---|
| Chạy trên máy **không có .NET** | `--self-contained` — runtime nằm trong tệp exe |
| Chạy từ thư mục **đã copy** sang chỗ khác | Đã copy sang `D:/Temp/` và chạy: mở được, nạp được dữ liệu |
| **Không** có đường dẫn tuyệt đối | Cổng 6 quét `src/` tìm `C:\`, `D:\`, `/home/` — 0 kết quả |

**Đường dẫn dữ liệu tương đối.** Chương trình tìm dữ liệu mẫu bằng cách đi ngược lên từ thư mục của tệp chạy (hàm dựng
`MainWindow` gọi bước này) tìm `data/graphs/`. Nếu không thấy, nó mở với đồ thị rỗng
thay vì lỗi. Nhờ vậy chạy được từ bất kỳ thư mục nào.

Đóng gói có **một tệp thực thi** — điều dòng 17 yêu cầu. `PublishSingleFile` gom
`GraphLab.App.dll` cùng các native library của Avalonia vào một tệp; thiếu
`IncludeNativeLibrariesForSelfExtract` thì phần native vẫn nằm rời và exe copy một mình
sẽ không chạy.

### Mười một bộ dữ liệu có vai trò kiểm chứng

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

Bộ `grid-inconsistent` không thừa: nếu thiếu nó, BR7 chỉ tồn tại trong báo cáo mà không
có bằng chứng chạy được rằng nó **thực thi**. Sáu bộ thêm sau (`directed-weighted` trở đi)
mỗi bộ nhắm đúng một nhánh mà năm bộ đầu chưa chạm tới: BR5 theo *từng cạnh*, BR12, cạnh
song song/cạnh tự thân, BR7 *thiếu toạ độ*, đồ thị không liên thông, và một đồ thị đủ lớn
để thử zoom/pan. Chúng cũng là dữ liệu để ca `AllSampleDatasetsLoad_ExceptTheDeliberatelyBrokenOne`
quét qua — thêm tệp mẫu mà quên kiểm thì ca đó vẫn nạp thử.

## V.2. Giao diện và hình ảnh

![Hình H8a — Dijkstra trên small-weighted, bước 0/18](../figures/ui-dijkstra-start.png){width=82%}

*Hình H8a — cùng một lần chạy, bước đầu: chưa đỉnh nào được chốt, chưa có nhãn.*

![Hình H8b — cùng lần chạy, bước 9/18](../figures/ui-dijkstra-mid.png){width=82%}

*Hình H8b — bước giữa: `A=0, C=1, B=3, D=9` đã chốt (tô xanh), `E` chưa.*

![Hình H8c — cùng lần chạy, bước 18/18: A→E = 11](../figures/ui-dijkstra.png){width=82%}

*Hình H8c — bước kết quả: đường `A → C → B → D → E` nối nét đứt, chi phí 11.*

Ba ảnh H8a–H8c là **cùng một lần chạy** Dijkstra trên `small-weighted`, ba mốc thời gian
khác nhau của cùng một timeline — đúng thứ dòng 18 yêu cầu.

![Hình H8d — Ford–Fulkerson trên flow-directed, luồng cực đại 23](../figures/ui-ford-fulkerson.png){width=82%}

*Hình H8d — Ford–Fulkerson trên `flow-directed`: luồng cực đại 23. Nhãn cạnh dạng
`luồng/sức chứa`.*

![Hình H8e — A\* + Euclid trên grid-consistent, cặp 00→04](../figures/ui-astar.png){width=82%}

*Hình H8e — A\* + Euclid trên `grid-consistent`, cặp `00 → 04`: chốt **5** đỉnh.*

![Hình H8f — Dijkstra trên cùng lưới và cùng cặp đỉnh](../figures/ui-dijkstra-grid.png){width=82%}

*Hình H8f — Dijkstra trên cùng lưới, cùng cặp đỉnh: chốt **11** đỉnh. Cùng chi phí 400,
khác số đỉnh chốt — đây là phép đo của mục III.4.*

![Hình H8g — cùng lưới, cùng cặp đỉnh, bố trí theo lực](../figures/ui-force-grid.png){width=82%}

*Hình H8g — cùng lưới, cùng cặp đỉnh, nhưng bố trí **theo lực** (`force`): cạnh ngắn và
đều, cấu trúc lưới đọc ra được. Kết quả thuật toán không đổi — bố trí chỉ là cách nhìn.*

**Ba chiến lược bố trí, và thước đo để chọn.** Bố trí ảnh hưởng tới *cách đọc* hình, không
ảnh hưởng kết quả thuật toán. Hai thước đo dùng ở đây lấy từ lý thuyết graph drawing: **số
giao cắt** (crossing number) và **độ dài cạnh trung bình** — cả hai tính được bằng số thuần
trên `LayoutResult`, nên `LayoutQualityTests` kiểm được:

| Bố trí | Cách đặt | Dùng khi |
|---|---|---|
| `radial` | vòng tròn, thứ tự quanh vòng theo **lượt duyệt sâu** (DFS) từ đỉnh bậc cao nhất | đồ thị nhỏ nhiều chu trình; ổn định, đối xứng |
| `layered` | mỗi mức BFS một hàng, trong hàng xếp theo **trọng tâm** của hàng trên | đồ thị có hướng, thấy được quan hệ “trên → dưới” |
| `force` | lực đẩy giữa mọi cặp đỉnh, lực hút dọc mỗi cạnh (Fruchterman–Reingold, tất định) | đồ thị không có toạ độ; cấu trúc tự bộc lộ |

Con số đo trên `grid-consistent` (20 đỉnh, 31 cạnh): thứ tự quanh vòng **theo id** cho
**50** giao cắt, đổi sang **thứ tự theo lượt duyệt sâu** còn **17** và độ dài cạnh trung
bình giảm từ 0,381 xuống 0,333; trên `flow-directed` (10 cạnh) 7 còn **0**. Một thử nghiệm
bị loại ghi lại cho trung thực: duyệt **rộng** thay vì duyệt sâu cho **97** giao cắt — tệ
hơn cả thứ tự id, vì nhánh của lưới bị trải đều ra bốn phía. Chi tiết bố trí theo lực:
khởi đầu trên vòng tròn theo thứ tự id, 120 vòng lặp, biên độ giảm dần, cuối cùng co mỗi
trục về `[0,06; 0,94]` — không có yếu tố ngẫu nhiên nên cùng đồ thị cho cùng kết quả
từng bit.

**Bảy ảnh đều sinh lại bằng `--render`, không chụp màn hình tay:**

```powershell
GraphLab.App.exe --render out.png small-weighted.csv dijkstra 0   A E        # H8a
GraphLab.App.exe --render out.png small-weighted.csv dijkstra 0.5 A E        # H8b
GraphLab.App.exe --render out.png small-weighted.csv dijkstra 1   A E        # H8c
GraphLab.App.exe --render out.png grid-consistent.csv dijkstra 1 00 04 1 force   # H8g
```

Tham số phân đoạn được đọc theo **invariant culture** (dấu `.`), nên `0.5` là nửa timeline.
Trước khi sửa, nó đọc theo culture hiện tại và trên máy đặt dấu `,` thì `0.5` bị hiểu thành
`5` rồi kẹp về khung cuối — một lỗi chỉ lộ ra khi ảnh H8b của lần chạy đầu **giống hệt**
H8c. Nguyên nhân và cách sửa nằm ở V.5 ("Sáu lỗi thật đã sửa").

**Ảnh được sinh bằng lệnh, không chụp màn hình.** Điểm vào `Program` có nhánh:

```
GraphLab.App.exe --render <out.png> [graph.csv] [algorithm] [phân_đoạn] [nguồn] [đích] [hệ_số_phóng] [bố_trí]
```

Nhánh này gọi **đúng** `GraphViewModel.Run()` rồi `GraphCanvas.Render()` vào một
`RenderTargetBitmap` — không có đường tắt riêng cho báo cáo. Nhờ vậy:

- Ảnh trong báo cáo luôn khớp chương trình đang nộp.
- Sinh lại được sau mỗi lần sửa mã, không phải chụp tay lại.
- Test được cả phần vẽ mà không cần mở cửa sổ.

Thêm một nhánh `--render-window <out.png> [rộng] [cao] [số_bước] [play] [thuật_toán]` vẽ
**cả cửa sổ** chứ không riêng canvas: cửa sổ được tạo, đặt ngoài màn hình
(`ShowInTaskbar = false`, `Position = (-32000, -32000)`), cho hiện một lần để Fluent dựng
xong mẫu điều khiển, rồi chụp `window.Content` vào `RenderTargetBitmap` và đóng lại — không
có cửa sổ nào bật lên màn hình. Hai tham số cuối dùng để soát hai đường hay hỏng: `play`
bấm thật nút **Phát** rồi để đồng hồ chạy vài nhịp (xem thanh tua có đi theo con trỏ không),
và `astar` chọn sẵn thuật toán đó (xem ô heuristic có hiện ra không). Ảnh dùng để soát bố
cục mà không cần mở cửa sổ trên máy.

Giao diện chính xếp theo ba dải ngang. Trên cùng là menu Tệp/Trợ giúp, rồi **thanh thiết
lập** có nhãn nhỏ đặt trên từng ô chọn: nhóm *bài toán* (thuật toán, heuristic, nguồn, đích),
nhóm *cách nhìn* (bố trí), và nút chính **Chạy** ở cuối thanh. Ô **Heuristic** chỉ hiện khi
thuật toán là A\* (`GraphViewModel.ShowHeuristic`), vì `AlgorithmFactory` bỏ qua tham số này
với Dijkstra và Ford–Fulkerson — để nó hiện mãi là hứa một tham số không có tác dụng. Giữa
là **khung vẽ** cùng **thanh vận chuyển** nằm ngay dưới nó (◀ Bước trước, Bước sau ▶, Phát,
thanh tua, chỉ số bước `i/n`, **Vừa khung**) để điều khiển timeline ở sát nơi kết quả hiện
ra; bên phải là panel **Kết quả** (số đo lớn ở trên, tóm tắt bước đang xem ở dưới). Dưới
cùng là thanh trạng thái, xuống tối đa hai dòng cho thông điệp lỗi dài.

Phím tắt của vòng làm việc chính: `Ctrl+O` mở, `Ctrl+S` lưu, `Ctrl+0` vừa khung, `Space`
phát/tạm dừng, `←`/`→` lùi/tiến một bước (bỏ qua khi tiêu điểm ở ô chọn hoặc thanh tua, vì
ở đó phím đã có nghĩa riêng). Menu in sẵn `Ctrl+O`/`Ctrl+S`, và giờ nó **đúng là phím tắt
chạy được**, không chỉ là chữ trang trí.

**Bốn việc phần vẽ phải làm đúng** (mỗi việc có ca kiểm thử riêng trong
`RenderingGeometryTests`, vì chúng là phép tính thuần, không cần giao diện):

| Việc | Cách làm |
|---|---|
| Nhãn không đè lên đỉnh hoặc nhãn khác | `LabelLayout.Place` thử lần lượt 5 vị trí dọc cạnh, lấy vị trí đầu tiên không giao với hộp đã chiếm; cùng một hàm dùng cho cả nhãn đỉnh |
| Cạnh song song không chồng nét | `EdgeCurveBuilder` gom cạnh theo cặp đầu mút rồi cho mỗi cạnh một độ cong lệch dần hai phía |
| Vòng tự thân | cùng builder, vẽ vòng phía trên đỉnh; nhiều vòng thì nới dần và xoay nhẹ |
| Mũi tên và mũi tên ngược | mũi tên xuôi đặt sát biên đỉnh theo tiếp tuyến của đường; cung thặng dư ngược vẽ nét đứt màu tím ở phía đối diện nhãn |

**Zoom và pan** nằm trong `ViewportTransform` (tầng miền, kiểm bằng số): cuộn chuột phóng
quanh vị trí con trỏ nên điểm đang xem không trôi, kéo chuột để di chuyển, nháy đúp hoặc
bấm **Vừa khung** để trở lại. Chỉ **vị trí** đi qua phép đổi hệ toạ độ; cỡ chữ, bán kính
đỉnh và độ cong cạnh là hằng số pixel — nhờ vậy phóng to không làm nhãn phình ra và bố trí
không cần biết tới khung nhìn.

## V.3. Kiểm thử

### Số liệu lấy từ `.trx`, không đếm tay

```powershell
dotnet test tests\GraphLab.Tests --logger "trx;LogFileName=team69.trx"
# Passed! - Failed: 0, Passed: 112, Skipped: 0, Total: 112
```

Cổng 3 của `check_evidence.py` đọc **tệp `.trx`** (không đếm `[Fact]` trong mã) và lấy
thuộc tính `Owner` từ mỗi ca. Lý do: một `[Theory]` có 4 dòng `InlineData` là **4 ca thực
thi**, và đếm `[Fact]` sẽ báo sai.

Kết quả hiện tại: **112 ca, 0 thất bại — Minh 65, Hùng 47.**

### Phân bố theo mô-đun

| Người | Tệp | Ca |
|---|---|---:|
| **Minh** | `EdgeHierarchyTests` (13), `StepRecorderTests` (10), `RenderingGeometryTests` (7), `LayoutQualityTests` (6), `GraphInvariantsTests` (6), `AlgorithmParametersTests` (5), `CsvRepositoryTests` (8), `GraphViewModelTests` (4), `JsonRepositoryTests` (3), `ResidualNetworkTests` (3) | **65** |
| **Hùng** | `LayoutTests` (11), `FordFulkersonTests` (9), `DijkstraTests` (7), `AStarTests` (7), `RenderingGeometryTests` (5), `AlgorithmFactoryTests` (4), `GraphServiceTests` (4) | **47** |
| Hùng — nhánh `demo/grid-layout` | `GridLayoutTests` (4) | **+4 → 116** |

Con số trên là **112 ca trên `master`**; bốn ca `GridLayoutTests` chỉ tồn tại trên nhánh
`demo/grid-layout`, nên tổng khi áp patch là 116. Cả hai con số đều lấy từ `.trx`, không
đếm `[Fact]`.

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
| "Core không phụ thuộc giao diện" | 112 ca chạy **không** khởi tạo Avalonia + cổng 5 quét mã nguồn |
| "Bố trí này đẹp hơn bố trí kia" | không kiểm bằng mắt: `LayoutQualityTests` đếm **số giao cắt** và **độ dài cạnh trung bình** của `LayoutResult` rồi so hai cách xếp (xem V.2) |

**Điều bộ kiểm thử không chứng minh:** rằng các ca kiểm thử có ý nghĩa. Một ca chỉ gọi
thư viện khẳng định với điều kiện luôn đúng cũng "đạt". Nhóm giới hạn rủi ro này bằng cách mỗi ca phải kiểm một
**giá trị cụ thể** (11, 23, 400, dòng 5) chứ không chỉ kiểm "không ném ngoại lệ".

## V.4. Xử lý ngoại lệ và cấu hình

### Ba lớp ngoại lệ

| Lớp | Khi nào ném | Bắt ở đâu |
|---|---|---|
| `GraphLabException` (cơ sở) | — | — |
| `ValidationException` | Dữ liệu vi phạm BR1–BR7, BR10 | `GraphViewModel.Run` (hiện `StatusText`), `MainWindow.OnOpen` |
| `GraphFormatException` | Tệp không tồn tại, sai cú pháp JSON, thiếu header CSV | `MainWindow.OnOpen` |

`ValidationException` mang theo `IReadOnlyList<ValidationIssue>`; mỗi issue có `Message`
và `Line` (nullable). Nhờ vậy tầng giao diện hiển thị được **nhiều** lỗi cùng lúc với số
dòng, thay vì chỉ lỗi đầu tiên.

### Chiến lược bắt ngoại lệ

| Ranh giới | Chiến lược | Lý do |
|---|---|---|
| Repository | **Ném** `ValidationException` / `GraphFormatException` | Tầng này biết chính xác chỗ sai nhưng không biết cách hiển thị |
| `GraphService.Load` | **Không bắt** — để ngoại lệ đi qua | Bắt ở đây sẽ phải quyết định "đồ thị cũ giữ hay bỏ", mà đó là BR9: không có phép gán thì không cần bắt |
| `GraphViewModel.Run` | Bắt `GraphLabException` và `ArgumentException`, đặt `StatusText` **và** `ResultViewModel.ShowError` | Đây là biên giữa nghiệp vụ và giao diện — lý do hiện ở cả thanh trạng thái (tối đa 2 dòng, có tooltip) lẫn panel kết quả, chỗ người dùng đang nhìn |
| `MainWindow` | Bắt `Exception` cho I/O, hiện thông điệp | Lỗi hệ điều hành (quyền ghi) không phải lỗi nghiệp vụ |

**Không có `catch` rỗng nào trong mã nguồn.** Kiểm bằng cách đọc: 8 khối `catch`, tất cả
đều hoặc đặt `StatusText`, hoặc chuyển thành kiểu ngoại lệ khác có thông điệp.

### Cấu hình

Dự án **không** có tệp cấu hình bên ngoài. Lý do và hệ quả:

| Thứ thường nằm trong config | Ở dự án này |
|---|---|
| Đường dẫn dữ liệu | Tính tương đối từ thư mục tệp chạy (`MainWindow` đi ngược lên tìm `data/graphs/`), không hard-code |
| Khoá API, chuỗi kết nối | Không có (không có mạng, không có CSDL) |
| Tham số thuật toán | Người dùng chọn trên giao diện, không phải hằng số trong file |
| Nhịp phát lại | Hằng số 350 ms trong `PlaybackController` — đổi thì sửa một chỗ |

**Đây là quyết định có chủ ý, không phải thiếu sót.** Thêm `appsettings.json` cho bốn
giá trị không ai đổi sẽ tạo thêm một bề mặt lỗi (tệp thiếu, JSON sai) mà không giải
quyết vấn đề nào. Hoá ra điều dòng 19 thực sự cần là **"không gán cứng đường dẫn"** —
và điều đó được kiểm bằng cổng 6.

Nếu bị hỏi "sao không có file cấu hình?", câu trả lời: *"Cấu hình dùng để tách thứ thay
đổi theo môi trường. Ở đây chỉ có một thứ như vậy là đường dẫn dữ liệu, và nó đã được
tính tương đối. Thêm tệp cấu hình cho hằng số không đổi là tăng bề mặt lỗi."*

## V.5. Quản lý mã nguồn

### Quy ước

- Nhánh chính `master`; nhánh tính năng `feature/<việc>` khi một việc kéo dài nhiều ngày,
  hợp nhất bằng `--no-ff`. Trong đợt này phần lớn commit là một tệp báo cáo độc lập nên
  đi thẳng `master`; chỉ nhánh mở rộng `demo/grid-layout` được giữ riêng làm bằng chứng.
- Thông điệp: `type(scope): mô tả` — `feat`, `fix`, `docs`, `test`, `refactor`, `chore`.
- Trước khi commit: `dotnet build` xanh và `dotnet test` xanh.

### Sáu lỗi thật đã sửa (có ca kiểm thử hồi quy)

| Lỗi | Triệu chứng | Nguyên nhân | Ca kiểm thử |
|---|---|---|---|
| Bộ dữ liệu A\* không chứng minh gì | A\* chốt đúng 20 đỉnh như Dijkstra, chênh lệch 0 | nguồn/đích ở hai góc đối diện ⇒ mọi đỉnh nằm trên đường đơn điệu | `AStar_SettlesFewerVerticesThanDijkstra` |
| Nhãn luồng thiếu ở cạnh không được đẩy | Canvas vẽ trọng số `0` trên mạng luồng | chỉ cập nhật nhãn cho cạnh nằm trên đường tăng luồng | `FordFulkerson_FlowConservation_HoldsOnEveryEdgeLabel` |
| Bố trí phân tầng lật ngược | Nguồn (mức 0) vẽ ở đáy | nhầm chiều trục y | `LayeredPutsSourceAboveItsNeighbours` |
| Nhãn cạnh chỉ cộng, không trừ khi huỷ luồng | Đẩy trên cung ngược làm cạnh gốc hiện `1/1` trong khi luồng thật đã về `0` | nhãn cộng `bottleneck` cho mọi cung trên đường, kể cả cung ngược | `FordFulkerson_CancelsFlowThroughReverseArc_AndLabelFollowsTheDecrease` |
| Mở đồ thị khác xong, Nguồn/Đích trống trơn | nạp `grid-consistent` xong thì hai combo rỗng, bấm Chạy báo `BR6: đỉnh nguồn '' …` | `SetGraph` chọn nguồn/đích mặc định **trước** khi báo đổi danh sách đỉnh: combo còn giữ danh sách cũ, xoá lựa chọn rồi ghi `null` ngược vào ViewModel | `SetGraph_AnnouncesNewVertexListBeforeNewEndpoints`, `NullFromComboBox_IsCoercedToEmptyString_InsteadOfClearingTheEndpoint` |
| Ảnh H8b giống hệt H8c | Phân đoạn `0.5` bị hiểu thành `5` rồi kẹp về khung cuối | `double.TryParse` đọc theo culture hiện tại (máy đặt dấu `,`) | kiểm bằng mắt trên cặp ảnh H8b/H8c, sửa bằng cách đọc theo **văn hoá bất biến** (`InvariantCulture`) |

Mỗi lỗi đều có ca kiểm thử **sẽ đỏ nếu lỗi quay lại** — đó là điều kiện để gọi là "đã
sửa" chứ không phải "đã vá". Lỗi `--render` là ngoại lệ duy nhất: nó nằm ở nhánh dòng lệnh
của tầng trình bày, nơi bộ kiểm thử cố ý không chạm tới, nên chỉ kiểm được bằng mắt.

Ba lỗi giao diện nữa không có ca kiểm thử tự động (chúng nằm ở `.axaml` và ở hàm dựng cửa
sổ, ngoài phần logic mà bộ kiểm thử chạm tới): hệ điều hành ở chế độ Tối làm Fluent đổi
màu chữ thành trắng trên các nền sáng viết cứng, cả thanh công cụ và bảng kết quả không
đọc được (vá: ghim biến thể **Sáng**); chạy `dotnet run` thì không thấy dữ liệu mẫu vì
chỉ tìm cạnh tệp chạy (vá: tìm ngược lên gốc repo như nhánh `--render` vẫn làm); và bấm
**Phát** thì số bước nhảy (`12/18`) trong khi **thanh tua đứng im ở ô đầu** — cửa sổ chỉ
nghe `TotalSteps` để đồng bộ thanh tua, mà lúc phát thì chỉ có `CurrentIndex` đổi. Vá: nghe
cả `CurrentIndex`. Cùng chỗ đó lộ thêm lỗi thứ hai: phát hết bước thì `Finished` gọi
`TogglePlay`, mà `TogglePlay` thấy đã ở cuối sẽ tua về 0 rồi bật lại cờ đang phát. Cả ba
được kiểm bằng cách bấm thật nút **Phát** trên cửa sổ dựng ngoài màn hình
(`--render-window out.png 1100 680 2 play`, ảnh cho `12/18` với thanh tua đúng vị trí) và
đọc số trên ảnh.

### Phân công theo mô-đun

| Mảng | Minh | Hùng |
|---|---|---|
| Mã nguồn | `Model`, `Steps`, `Persistence`, `Services`, `Error`, `Util`, `Rendering` | `Algorithms`, `Layout`, `App` (View, ViewModel, Control) |
| Kiểm thử | 65 ca | 47 ca |
| Báo cáo | Phần I, II | Phần III, IV, V, mục AI |
| Khác | `diagrams/`, `scripts/` | `docs/DEMO.md`, nhánh mở rộng, đóng gói |

Trên `master`, tính đến commit sửa lỗi thanh tua (`60a34b4`), lịch sử có **68 commit** (không
tính merge): `minhlol` 58 và `Đoàn Việt Hùng` 10 — cổng 7 đạt (Phụ lục E.3).

## V.6. Kết luận và hạn chế

### Đối chiếu mục tiêu ban đầu

| Mục tiêu | Kết quả | Bằng chứng |
|---|---|---|
| Cài đặt đúng ba thuật toán | Đạt | 112 ca kiểm thử; luồng 23 khớp CLRS; chi phí 11 và 400 khớp tính tay |
| Kiến trúc tách rời, Core không biết UI | Đạt | Cổng 5: 0 vi phạm; 112 ca chạy không khởi tạo Avalonia |
| Timeline tua lui/phát lại được, có giải thích | Đạt | Command + Observer; 10 ca cho `StepRecorder` |
| Đóng gói chạy được trên máy khác | Đạt | Một tệp exe 47.5 MB, chạy từ thư mục copy, không cần .NET |
| Tám use case | Đạt | Bảng đặc tả I.3; cổng 1 kiểm điểm vào code |

### Hạn chế đã biết

1. **Chưa có thuật toán nào chạy được với cạnh âm.** BR3 cho phép trọng số âm (dữ liệu
   hợp lệ) nhưng cả hai thuật toán tìm đường đều chốt đỉnh vĩnh viễn, nên BR12 **từ chối**
   thay vì trả lời sai. Thêm một thuật toán xử lý được cạnh âm là việc của tương lai
   (xem "Hướng phát triển"), không phải của bản nộp này.
2. **Id cạnh do `Graph` cấp, không do tệp quyết định.** Cạnh song song đã biểu diễn được:
   `Graph.NextEdgeId` cấp `A->B`, rồi `A->B#2`, `A->B#3`… Nhưng id đó là **sinh tự động**,
   nên id đỉnh vẫn bị cấm chứa `->` và `,`, và một id cạnh sửa tay trong tệp sẽ không được
   giữ nguyên qua vòng đọc–ghi; muốn id tường minh thì phải đổi định dạng dữ liệu.
3. **A\* chỉ tối ưu khi BR7 thoả.** Hình học không nhất quán thì hệ thống **từ chối**
   chứ không tự thay bằng `h = 0`; nếu người dùng chọn tường minh `ZeroHeuristic` thì A\*
   suy biến thành Dijkstra và **không** cắt được đỉnh.
4. **Không có đồ thị động.** Thêm/xoá đỉnh khi đang chạy sẽ buộc mỗi bước phải mô tả cả
   thay đổi cấu trúc, không chỉ thay đổi trạng thái — thay đổi bản chất timeline.
5. **Lỗi `Undo()` không tự báo.** Nếu một bước hoàn tác sai, chương trình chỉ tua sai chứ
   không ném ngoại lệ. `FlowStateStep` có kiểm trạng thái trước/sau nên bắt được trường
   hợp lệch, nhưng các bước chỉ đổi hiển thị thì không. Đây là giá phải trả của thiết kế
   "timeline là bản ghi".
6. **Số commit theo người.** Cổng 7 cần ≥10 commit mỗi người. Tại HEAD (`c0ca388`), lịch sử
   có `minhlol` 53 và `Đoàn Việt Hùng` 10 — cổng 7 đạt (tại mốc `3d4611e` là 46 và 10). Điều kiện thật là mỗi người ≥ 10
   commit **dưới một tên duy nhất**, nên trước đó nhóm đã gộp hai tên hiển thị của Minh về
   một (Phụ lục E.3): con số phải đúng vì lý do đúng, không phải vì tên bị chia.

### Hướng phát triển

1. Bellman–Ford để minh hoạ giới hạn của Dijkstra với cạnh âm.
2. Tối ưu số giao cắt bằng vòng lặp hoán vị trong hàng (barycentre mới chạy **một** lượt).
3. Lưu timeline ra JSON để phát lại trên trình duyệt.
4. So sánh hai thuật toán song song trên cùng canvas.
5. Ảo hoá canvas cho đồ thị lớn (hiện tại vẽ toàn bộ mỗi khung).

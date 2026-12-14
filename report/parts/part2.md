# Phần II — Thiết kế hệ thống

> Ứng với mục **"Thiết kế & Code (2 điểm)"** — các dòng 5, 6, 7, 8 của bảng chấm.

## II.1. Kiến trúc bốn tầng

![Hình H2 — kiến trúc bốn tầng và chiều phụ thuộc một chiều](../figures/layers.png){width=70%}

*Hình H2 — bốn tầng và chiều phụ thuộc một chiều. Nguồn `diagrams/layers.puml`.*

| Tầng | Thư mục / namespace | Trách nhiệm | Được phép phụ thuộc |
|---|---|---|---|
| 1. Trình bày | `GraphLab.App` (`Views`, `ViewModels`, `Controls`) | Bố trí màn hình, đồng hồ phát lại, vẽ | 2, 3, 4 |
| 2. Ứng dụng | `GraphLab.Core/Services` | Điều phối một use case trọn vẹn | 3, 4 |
| 3. Miền | `GraphLab.Core/{Model, Algorithms, Steps, Layout, Rendering}` | Thực thể, thuật toán, bước hoàn tác, bố trí, hình học vẽ | 3 |
| 4. Lưu trữ | `GraphLab.Core/Persistence` | Đọc/ghi CSV và JSON | 3 |

Chiều phụ thuộc: **1 → 2 → 3**, **2 → 4**, **4 → 3**. Không có chiều ngược:
tầng miền không biết tầng ứng dụng tồn tại, tầng lưu trữ không biết tầng ứng dụng.

**Vì sao hình học vẽ nằm ở tầng miền.** `GraphLab.Core/Rendering` chứa `Vector2`,
`EdgeCurve`, `LabelLayout`, `ViewportTransform` — toàn bộ phép tính vị trí cạnh, vị trí
nhãn và đổi hệ toạ độ. Chúng **không** dùng một kiểu nào của Avalonia, nên kiểm thử được
bằng số thuần (12 ca trong `RenderingGeometryTests`), và nhờ vậy lớp vẽ ở tầng 1 chỉ còn
việc dịch `Vector2` sang `Point` rồi gọi `DrawingContext`. Nếu đặt phần này ở tầng 1 thì
"nhãn có đè nhau không" và "zoom có giữ đúng điểm dưới con trỏ không" chỉ kiểm được bằng
mắt — đúng thứ mà đồ án muốn tránh.

**Vị trí đặt giao diện.** `IGraphRepository` khai báo **trong tầng lưu trữ** và
`GraphService` (tầng 2) phụ thuộc **giao diện** đó — đây là chiều 2 → 4, không phải
"tầng ứng dụng nằm trong tầng lưu trữ". Cách khác (đặt `IGraphRepository` ở tầng ứng
dụng) sẽ đảo chiều 4 → 2, và khi đó tầng lưu trữ buộc phải biết tầng ứng dụng.

**Bốn tầng này được kiểm bằng máy, không bằng lời khai:**

- Cổng 5 (`scripts/check_evidence.py`) đọc mọi tệp `.cs` trong `GraphLab.Core` và báo
  lỗi nếu thấy `Avalonia`, `GraphLab.App` hay `CommunityToolkit.Mvvm`. Hiện tại **0 vi phạm**.
- Cổng 6 báo lỗi nếu có đường dẫn tuyệt đối trong `src/`.

Hệ quả thực dụng: **108 ca kiểm thử chạy mà không khởi tạo Avalonia**, nên kiểm thử nhanh
(≈100 ms) và không phụ thuộc môi trường đồ hoạ.

## II.2. Sơ đồ lớp

![Hình H3 — sơ đồ lớp tổng thể, 68 kiểu](../figures/class-diagram.png){width=100%}

*Hình H3 — sơ đồ lớp tổng thể: 68 kiểu, 206 thành viên, 90 quan hệ. Nguồn `diagrams/class-diagram.puml`.*

Sơ đồ lớp chuẩn của báo cáo (68 kiểu, 206 thành viên, 90 quan hệ). Mọi mục sau đây trích
"Hình H3", không vẽ lại. Nguồn `diagrams/class-diagram.puml`.

Sơ đồ vẽ **đủ 68 kiểu** trong mã nguồn, chia 9 gói: Domain (15 thực thể), Support (5 kiểu
hỗ trợ), Algorithms (10), Steps (9), Layout (6), Rendering (7), Persistence & Service (5),
Error (3), Presentation (8). Tổng cộng **206 thành viên** và **90 quan hệ**.

**Sơ đồ này đồng bộ với mã theo ba chiều, và cả ba đều kiểm tự động** (cổng 4):

1. **Tập kiểu**: mọi kiểu trong `src/` phải có mặt trong sơ đồ, và ngược lại — kiểm
   theo **tên kiểu**, không theo số lượng (kiểm số lượng sẽ bỏ sót trường hợp một lớp
   thiếu và một lớp thừa bù nhau).
2. **Thành viên**: mỗi thành viên khai trong sơ đồ phải tồn tại **bên trong thân lớp**
   tương ứng trong mã (không chỉ là chuỗi xuất hiện trong tệp).
3. **Hai đầu quan hệ**: mỗi mũi tên phải trỏ tới kiểu có thật.

Điều cổng 4 **không** kiểm: ngữ nghĩa quan hệ. Nhóm đã rà tay 90 quan hệ và sửa năm chỗ
sai ở bản nháp đầu:

| Sai | Đúng | Vì sao |
|---|---|---|
| `Graph ..> GraphEdge` | bỏ | `Graph` không tham chiếu `GraphEdge`; nó khai `Edges` kiểu `WeightedEdge` |
| `Vertex <-- DistanceLabel` | `DistanceLabel --> Vertex` | mũi tên ngược chiều |
| `IGraphStep ..> VisualizationState` | từng lớp bước `..> VisualizationState` | giao diện không biết receiver; chỉ 5 lớp cụ thể giữ nó |
| `GraphService *-- Graph` | `GraphService --> Graph` | service không tạo ra đồ thị (repository tạo) |
| (thiếu) | `VisualizationState ..> VertexVisualState` | bổ sung |

### Vì sao 68 kiểu, không phải ít hơn

Số lớp chỉ đáng bàn khi mỗi lớp có một lý do đổi riêng. Bốn phép thử gộp:

1. **Gộp 5 lớp bước.** Mỗi lớp giữ đúng dữ liệu `Undo()` của nó cần:
   `FlowStateStep` giữ sức chứa dư **trước và sau** của từng `ResidualArc`;
   `VertexStateStep` giữ hai `VertexVisualState`. Gộp lại thì mọi bước mang hợp của mọi
   trường và `Undo()` phải rẽ nhánh theo loại — đúng thứ Command sinh ra để loại bỏ.
2. **Gộp 3 thuật toán.** Chúng khác cấu trúc dữ liệu và điều kiện dừng: Dijkstra/A\*
   dùng hàng đợi ưu tiên trên `DistanceLabel`; Ford–Fulkerson dùng DFS trên
   `ResidualNetwork`. Gộp thì `Solve()` thành một khối `switch`.
3. **Gộp `ShortestPathRun` với `MaxFlowRun`.** Không có trường chung: một bên là
   `GraphPath` + số đỉnh chốt, một bên là `Augmentations` + `MinimumCut`. Gộp thì một
   nửa số trường luôn `null`.
4. **Gộp CSV với JSON.** Mỗi lớp là một bộ phân tích cú pháp; gộp thì phép chọn theo
   đuôi tệp tràn vào tầng ứng dụng thay vì nằm ở biên.

Chỗ nào gộp được thì đã gộp: `AbstractStep` không tồn tại (5 lớp bước cài thẳng
`IGraphStep`); `Node` trong hàng đợi là một tuple, không phải lớp (`PriorityEntry` đã
bị bỏ — lý do ở mục III.1).

**Tiêu chí giữ một lớp.** Một lớp được giữ khi nó làm được ít nhất một trong năm việc
sau: (1) tách một lý do đổi độc lập; (2) đặt ranh giới kiến trúc giữa hai tầng; (3) gói
một bất biến có nghĩa; (4) cho phép thay thế hoặc kiểm thử; (5) chặn một phụ thuộc
không đúng chiều giữa các tầng. Một lớp chỉ bọc lớp khác mà không thêm việc nào trong
năm việc trên là ứng viên để bỏ — `AbstractStep` và `PriorityEntry` là hai chỗ đã bỏ
theo đúng tiêu chí này.

**Bỏ một nhóm thì mất gì.** Bảng dưới nói theo nhóm cơ chế, để câu hỏi "sao không ít
hơn" có câu trả lời cụ thể thay vì "cần thiết":

| Nhóm cơ chế | Trách nhiệm mất đi nếu bỏ nhóm |
|---|---|
| **Steps** — `IGraphStep`, 5 lớp bước, `StepRecorder`, `IStepObserver`, `VisualizationState`, `TimelineSnapshot` | Không còn đối tượng nào để tua lui; gộp 5 lớp bước thành một thì `Undo()` phải rẽ nhánh theo loại — đúng thứ Command sinh ra để loại bỏ |
| **Algorithms** — `IGraphAlgorithm`, `ShortestPathAlgorithmBase` + hai lớp con, `FordFulkersonAlgorithm`, hai heuristic, ba factory, `DistanceLabel`, `ResidualNetwork`, `ResidualArc` | Lời gọi thuật toán rơi về `switch` theo id nằm trong ViewModel; mạng thặng dư mất ranh giới riêng (BR5) |
| **Persistence & Service** — `IGraphRepository`, `CsvGraphRepository`, `JsonGraphRepository`, `GraphService`, `Fmt` | Tầng trình bày đọc/ghi tệp trực tiếp; đổi định dạng chạm tầng ứng dụng và BR9 (nạp lỗi không thay đồ thị) không còn nơi cài |
| **Layout** — `ILayoutStrategy`, ba lớp bố trí, `LayoutFactory`, `LayoutResult` | Mỗi lần thêm bố trí phải sửa ViewModel thay vì thêm lớp (III.4, phép đo 2) |
| **Rendering** — `GraphRenderer`, `EdgeCurve`, `EdgeCurveBuilder`, `LabelLayout`, `GraphCanvas` | Phép vẽ không tách khỏi control nên không kiểm được nếu không dựng Avalonia |
| **Presentation** — `GraphViewModel`, `ResultViewModel`, `PlaybackController`, `MainWindow`, `ObservableObjectBase` | Mất chỗ duy nhất biết cả service lẫn canvas; hoặc service bị kéo xuống control, phạm ranh giới tầng (cổng 5) |
| **Error** — `GraphLabException`, hai lớp con, `ValidationIssue` | Mỗi nơi gọi tự `catch`; lỗi hệ thống lọt vào cùng nhánh với lỗi nghiệp vụ |

## II.3. Quan hệ giữa các lớp

Bảng dưới đây là bảng **ký pháp ↔ cài đặt**: mỗi quan hệ có ít nhất một ví dụ thật
trong mã, và cách C# thể hiện nó.

| Quan hệ | Ký pháp UML | Ví dụ trong dự án | Cài trong C# |
|---|---|---|---|
| **Kế thừa** (generalization) | **──▷** nét liền, tam giác rỗng | `WeightedEdge : GraphEdge`; `FlowEdge : WeightedEdge`; `ShortestPathAlgorithmBase` → `DijkstraAlgorithm`, `AStarAlgorithm`; `AlgorithmRun` → `ShortestPathRun`, `MaxFlowRun`; `GraphLabException` → `ValidationException`, `GraphFormatException` | `class Con : Cha` |
| **Thực thi** (realization) | **┄┄▷** nét đứt, tam giác rỗng | `CsvGraphRepository : IGraphRepository`; `DijkstraAlgorithm : IGraphAlgorithm` (qua lớp cơ sở); `VertexStateStep : IGraphStep`; `GraphViewModel : IStepObserver`; `RadialLayout : ILayoutStrategy` | `class X : IGiao` + `<<interface>>` |
| **Hợp thành** (composition) | **◆──** hình thoi đặc | `Graph` ◆── `Vertex`; `Graph` ◆── `WeightedEdge`; `StepRecorder` ◆── `IGraphStep`; `StepRecorder` ◆── `VisualizationState`; `ResidualNetwork` ◆── `ResidualArc`; `MaxFlowRun` ◆── `Augmentation`, ◆── `MinimumCut`; `ShortestPathRun` ◆── `GraphPath`; `GraphViewModel` ◆── `ResultViewModel`; `MainWindow` ◆── `PlaybackController` | trường tạo trong hàm dựng, không nhận từ ngoài; vòng đời gắn với vật chứa |
| **Kết tập** (aggregation) | **◇──** hình thoi rỗng | `GraphPath` ◇── `Vertex` (giữ tham chiếu đỉnh do `Graph` sở hữu); `StepRecorder` ◇── `IStepObserver` (observer sống độc lập, có thể huỷ đăng ký) | trường nhận từ tham số, không sở hữu vòng đời |
| **Phụ thuộc** (dependency) | `┄┄>` nét đứt, mũi tên hở | `ShortestPathAlgorithmBase` ⇢ `DistanceLabel` (tạo trong `Solve`); `AlgorithmFactory` ⇢ `IGraphAlgorithm`; `GraphCanvas` ⇢ `GraphRenderer` ⇢ `TimelineSnapshot`; `MainWindow` ⇢ `GraphService` | tham số, biến cục bộ, hoặc gọi hàm tĩnh |
| **Liên kết** (association) | `──>` nét liền, mũi tên hở | `DistanceLabel ──> Vertex`; `ResidualArc ──> ResidualArc` (`Twin`); `GraphCanvas ──> GraphViewModel` | trường tham chiếu |

### Vì sao `Graph` ◆── `Vertex` là hợp thành, không phải kết tập

Tiêu chí phân biệt là **vòng đời**, không phải "có danh sách hay không". Ba bằng chứng
trong mã:

1. `Graph.AddVertex` **tạo** đối tượng `Vertex` và giữ nó; người dùng không đưa
   `Vertex` từ ngoài vào.
2. `Graph.AddEdge` từ chối cạnh có đầu mút không phải **chính đối tượng** đỉnh mà đồ thị
   sở hữu (kiểm `ReferenceEquals`, BR2). Nhờ vậy một `Vertex` không thể thuộc hai đồ thị
   — bộ phận không thể tách khỏi toàn thể một cách tuỳ ý.
3. Bỏ `Graph` là bỏ luôn toàn bộ đỉnh: không ai khác giữ tham chiếu tới chúng.

Ngược lại `GraphPath` ◇── `Vertex` là kết tập: `GraphPath` chỉ **giữ tham chiếu** tới đỉnh
đã tồn tại; đỉnh sống độc lập với đường đi, và cùng một đỉnh xuất hiện trong nhiều
`GraphPath`.

### Vì sao `ShortestPathAlgorithmBase` là lớp trừu tượng, không phải giao diện

Có ba thuật toán nhưng chỉ **hai** chia sẻ khung vòng lặp (Dijkstra và A\*);
Ford–Fulkerson có cấu trúc hoàn toàn khác. Về cơ chế, lớp cơ sở trừu tượng này là
**Template Method**: `Solve()` cố định khung vòng lặp, hai lớp con chỉ điền hai điểm biến
thiên (`Priority`, `Prepare`). Đặt khung vào lớp cơ sở để không phải chép vòng lặp hai
lần và không nhét Ford–Fulkerson vào một khung không liên quan. Một thiết kế chỉ có giao
diện vẫn làm được, nhưng phải thêm một cơ chế khác (lớp trợ giúp hoặc phương thức dùng
chung) để chia sẻ phần cài đặt — tức thêm một cộng sự không có lý do đổi riêng:

``
IGraphAlgorithm
   ├── ShortestPathAlgorithmBase (abstract: vòng lặp, lazy deletion, dựng đường)
   │      ├── DijkstraAlgorithm      (Priority = g)
   │      └── AStarAlgorithm         (Priority = g + h; Prepare → BR7)
   └── FordFulkersonAlgorithm
``

Bản nháp đầu tiên cho `AStarAlgorithm : DijkstraAlgorithm` — sai về ngữ nghĩa ("A\* **là một**
Dijkstra" không đúng) và là phản ví dụ về nguyên lý thay thế được. Đổi sang lớp cơ sở
trừu tượng, `DijkstraAlgorithm` còn 9 dòng.

## II.4. Bốn sơ đồ tương tác

Cả bốn phản ánh **đúng thứ tự gọi hàm khi chạy**. Tên phương thức trên sơ đồ là tên
thật trong mã.

### H4 — Chạy Dijkstra từ lúc bấm nút tới lần vẽ lại (UC4 + UC5)

![Hình H4 — tuần tự: chạy Dijkstra từ nút bấm tới lần vẽ lại](../figures/run-dijkstra.png){width=92%}

*Hình H4 — chạy Dijkstra từ nút bấm tới lần vẽ lại. Nguồn `diagrams/sequence/run-dijkstra.puml`.*

Thứ tự then chốt: `Solve()` **kiểm dữ liệu trước** (`graph.Validate()` → BR1,
`parameters.ValidateFor()` → BR6), rồi mới vào vòng lặp; mọi bước đều đi qua
`StepRecorder.Record`, nên timeline và trạng thái hiển thị **không thể lệch nhau**.

Điểm dễ sai khi đọc sơ đồ: `Settle()` sinh **hai** bước cho mỗi đỉnh được chốt — một
`VertexStateStep` (nhãn + cờ đã chốt) và một `MetricUpdateStep` (số đỉnh đã chốt). Vì
vậy `TotalSteps` lớn hơn số đỉnh chốt, và thanh tua dài hơn số đỉnh.

### H5 — Tua lui và kéo thanh tua (UC5)

![Hình H5 — tuần tự: tua lui và kéo thanh tua](../figures/undo-seek.png){height=19cm}

*Hình H5 — tua lui và kéo thanh tua. Nguồn `diagrams/sequence/undo-seek.puml`.*

Điều sơ đồ này chứng minh: **đường tua lui không đi qua `Solve()`**. Timeline là **bản
ghi** của một lần chạy, không phải lần chạy lại. Hệ quả: tính tất định chỉ cần đúng một
lần (lúc ghi); điều kiện còn lại là từng cặp `Apply()/Undo()` phải đúng (BR10).

Đây cũng là **điểm yếu cố hữu** của thiết kế, và nhóm ghi rõ: nếu một `Undo()` sai,
chương trình không ném ngoại lệ nào — nó chỉ tua lại sai. Vì vậy `StepRecorder` và 5 lớp
bước chiếm phần lớn ca kiểm thử (11 ca).

### H6 — Ford–Fulkerson trên mạng thặng dư (UC4)

![Hình H6 — tuần tự: Ford–Fulkerson trên mạng thặng dư](../figures/ford-fulkerson.png){width=92%}

*Hình H6 — Ford–Fulkerson trên mạng thặng dư. Nguồn `diagrams/sequence/ford-fulkerson.puml`.*

Hai chi tiết quan trọng:

1. `ResidualNetwork.From` kiểm **BR5** ngay ở hàm dựng, trước khi thuật toán chạy — nhờ
   vậy vòng lặp không phải kiểm lại "cạnh này có sức chứa không".
2. Trước vòng lặp, thuật toán ghi **nhãn `0/sức chứa` cho mọi cạnh**. Nếu thiếu bước này,
   cạnh chưa từng được đẩy luồng sẽ không có nhãn và canvas sẽ vẽ trọng số `0` — vô
   nghĩa trên mạng luồng. Lỗi này có thật trong bản nháp đầu, phát hiện bằng ca kiểm thử
   `FordFulkerson_FlowConservation_HoldsOnEveryEdgeLabel`.

### H7 — Hoạt động: nạp tệp có xử lý lỗi (UC1)

![Hình H7 — hoạt động: nạp tệp có xử lý lỗi](../figures/load-graph.png){height=18cm}

*Hình H7 — hoạt động nạp tệp có nhánh lỗi. Nguồn `diagrams/activity/load-graph.puml`.*

Sơ đồ này thể hiện hai quy tắc:

- **BR8**: lỗi được **gom** vào danh sách `ValidationIssue` kèm số dòng, ném một lần
  sau khi đọc hết tệp — không dừng ở lỗi đầu tiên, để người dùng sửa được cả tệp trong
  một lượt.
- **BR9**: nhánh lỗi **không có phép gán nào** vào `GraphService.Current`. Đồ thị đang
  mở chỉ bị thay ở nhánh thành công, sau khi đã dựng xong đồ thị tạm.

## II.5. Đối chiếu use case với lớp

Bảng này là cầu nối giữa Phần I và Phần II: mỗi use case do những lớp nào thực hiện.

| Use case | Lớp tham gia chính | Lớp sinh ra kết quả |
|---|---|---|
| UC1 Mở đồ thị | `MainWindow`, `GraphService`, `CsvGraphRepository` / `JsonGraphRepository`, `Graph` | `Graph`, `ValidationIssue` |
| UC2 Lưu đồ thị | `MainWindow`, `GraphService`, hai repository | — (tệp) |
| UC3 Chọn thuật toán | `GraphViewModel`, `AlgorithmFactory`, `HeuristicFactory` | `IGraphAlgorithm`, `IHeuristic` |
| UC4 Chạy thuật toán | `GraphViewModel`, `IGraphAlgorithm`, `ShortestPathAlgorithmBase`, `FordFulkersonAlgorithm`, `StepRecorder`, `AlgorithmParameters` | `AlgorithmRun` (2 lớp con), `GraphPath`, `MinimumCut` |
| UC5 Tua bước | `StepRecorder`, `IGraphStep` (5 lớp), `VisualizationState` | `TimelineSnapshot` |
| UC6 Phát lại | `PlaybackController`, `GraphViewModel`, `StepRecorder` | `TimelineSnapshot` |
| UC7 Đổi bố trí | `GraphViewModel`, `LayoutFactory`, `ILayoutStrategy` (3 lớp) | `LayoutResult` |
| UC8 Xuất kết quả | `MainWindow`, `GraphService`, `Program` (nhánh `--render`) | tệp CSV/JSON/PNG |

Cổng 1 kiểm tự động rằng mọi cặp `Lớp.Phương thức` nêu ở bảng đặc tả Phần I đều là
thành viên thật của lớp tương ứng.

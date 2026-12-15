# Phần II — Thiết kế hệ thống

> Ứng với mục **"Thiết kế & Code (2 điểm)"** — các dòng 5, 6, 7, 8 của bảng chấm.

## II.1. Kiến trúc bốn tầng

![Hình H2 — kiến trúc bốn tầng và chiều phụ thuộc một chiều](../figures/layers.png){width=60%}

*Hình H2 — bốn tầng và chiều phụ thuộc một chiều. Nguồn `diagrams/layers.puml`.*

Hình chỉ vẽ bốn tầng ở mức gói; thành phần bên trong từng tầng ở bảng dưới.

| Tầng (thư mục / namespace) | Trách nhiệm | Được phép phụ thuộc |
|---|---|---|
| 1. Trình bày — `GraphLab.App` (`Views`, `ViewModels`, `Controls`) | Bố trí màn hình, đồng hồ phát lại, vẽ | 2, 3, 4 |
| 2. Ứng dụng — `GraphLab.Core/Services` | Điều phối một use case trọn vẹn | 3, 4 |
| 3. Miền — `GraphLab.Core/{Model, Algorithms, Steps, Layout, Rendering}` | Thực thể, thuật toán, bước hoàn tác, bố trí, hình học vẽ | 3 |
| 4. Lưu trữ — `GraphLab.Core/Persistence` | Đọc/ghi CSV và JSON | 3 |

Chiều phụ thuộc: 1 → 2 → 3, 2 → 4, 4 → 3. Không có chiều ngược: tầng miền không biết
tầng ứng dụng tồn tại, tầng lưu trữ cũng không.

**Vì sao hình học vẽ nằm ở tầng miền.** `GraphLab.Core/Rendering` chứa `Vector2`,
`EdgeCurve`, `LabelLayout` và `ViewportTransform`, tức phép tính vị trí cạnh, vị trí
nhãn và đổi hệ toạ độ. Chúng không dùng kiểu nào của Avalonia nên kiểm thử được bằng số
thuần (12 ca trong `RenderingGeometryTests`). Lớp vẽ ở tầng 1 chỉ còn dịch `Vector2` sang
`Point` rồi gọi `DrawingContext`. Nếu đặt phần này ở tầng 1 thì hai câu hỏi "nhãn có đè
nhau không" và "zoom có giữ đúng điểm dưới con trỏ không" chỉ kiểm được bằng mắt.

**Vị trí đặt giao diện.** `IGraphRepository` được khai báo trong tầng lưu trữ, và
`GraphService` (tầng 2) phụ thuộc vào giao diện đó — chiều phụ thuộc là 2 → 4. Đặt
`IGraphRepository` ở tầng ứng dụng sẽ đảo chiều thành 4 → 2, và tầng lưu trữ khi đó buộc
phải biết tầng ứng dụng.

Ranh giới này được kiểm tự động bởi cổng 5 (mục I.6): Core không có tham chiếu nào tới
Avalonia, và 134 ca kiểm thử chạy mà không khởi tạo Avalonia.

## II.2. Sơ đồ lớp

Sơ đồ lớp của báo cáo gồm 11 hình: **Hình H3a** là sơ đồ gói, **Hình H3b–H3k** là sơ đồ
lớp của từng gói. Cách trình bày này do kích thước: sơ đồ gộp 72 kiểu rộng 163 cm ở cỡ
chữ 13 pt, in vào cột chữ 16,5 cm thì chữ chỉ còn khoảng 1,3 pt. Tách theo gói, chữ
trong hình còn 8–10 pt, đọc được trên bản in. Cả 11 hình sinh từ một tệp nguồn duy nhất
`diagrams/class-diagram.puml` qua `scripts/split-class-diagram.py`; cổng 4 kiểm tệp nguồn
này, nên các hình không thể lệch khỏi mã.

Sơ đồ vẽ đủ 72 kiểu trong mã nguồn, chia 9 gói: Domain (15 thực thể), Support (5 kiểu hỗ
trợ), Algorithms (10), Steps (9), Layout (10), Rendering (7), Persistence & Service (5),
Error (3), Presentation (8); tổng cộng 218 thành viên. Trong 96 quan hệ, 61 quan hệ nằm
trọn trong một hình, 31 quan hệ giữa các gói vẽ ở Hình H3a, và 4 quan hệ nối hai nửa của
gói Domain và Layout được vẽ ở hình chứa đầu nhận, với đầu còn lại là ô «xem Hình …»
(3 quan hệ ở Hình H3b, 1 quan hệ ở Hình H3h).

Các mục sau đây trích các hình này, không vẽ lại.

![Hình H3a — quan hệ giữa 9 gói](../figures/class-packages.png){width=98%}

*Hình H3a — 9 gói và 31 quan hệ giữa các gói; số cạnh mũi tên là số quan hệ. Nguồn `diagrams/class-diagram.puml`.*

![Hình H3b — gói Domain, phần 1: đồ thị, cạnh, đường đi](../figures/class-domain-graph.png){width=100%}

*Hình H3b — Domain 7/15 thực thể: `Graph`, `Vertex`, `GraphEdge`, `WeightedEdge`, `FlowEdge`, `GraphPath`, `DistanceLabel`. Hai ô «xem H3c» mang hai quan hệ `ResidualNetwork ..> Graph`, `ResidualNetwork ..> FlowEdge`.*

![Hình H3c — gói Domain, phần 2: tham số, kết quả, mạng thặng dư](../figures/class-domain-run.png){width=90%}

*Hình H3c — Domain 8/15 thực thể: `AlgorithmParameters`, `AlgorithmRun`, `ShortestPathRun`, `MaxFlowRun`, `Augmentation`, `MinimumCut`, `ResidualNetwork`, `ResidualArc`.*

![Hình H3d — năm kiểu hỗ trợ](../figures/class-support.png){width=57%}

*Hình H3d — Support: `ValidationIssue`, `VertexVisualState`, `EdgeVisualState`, `TimelineSnapshot`, `AlgorithmKind`.*

![Hình H3e — gói Algorithms](../figures/class-algorithms.png){width=80%}

*Hình H3e — Algorithms: `IGraphAlgorithm`, `ShortestPathAlgorithmBase` và hai lớp con, `FordFulkersonAlgorithm`, hai heuristic, ba factory.*

![Hình H3f — gói Steps (Command + Observer)](../figures/class-steps.png){width=100%}

*Hình H3f — Steps: `IGraphStep`, 5 lớp bước, `StepRecorder`, `IStepObserver`, `VisualizationState`.*

![Hình H3g — gói Layout, phần 1: chiến lược](../figures/class-layout-strategies.png){width=100%}

*Hình H3g — Layout 7/10 kiểu: `ILayoutStrategy`, năm lớp bố trí, `LayoutFactory`.*

![Hình H3h — gói Layout, phần 2: kết quả, tinh chỉnh, đo lường](../figures/class-layout-support.png){width=100%}

*Hình H3h — Layout 3/10 kiểu: `LayoutResult`, `LayoutRefinement`, `LayoutMetrics`; ô «xem H3g» mang quan hệ `ILayoutStrategy ..> LayoutResult`.*

![Hình H3i — gói Rendering](../figures/class-rendering.png){width=100%}

*Hình H3i — Rendering: `Vector2`, `CurveKind`, `EdgeCurve`, `EdgeCurveBuilder`, `LabelBox`, `LabelLayout`, `ViewportTransform`.*

![Hình H3j — gói Persistence & Service và Error](../figures/class-persistence.png){width=100%}

*Hình H3j — `IGraphRepository`, hai repository, `GraphService`, `Fmt`, và ba lớp ngoại lệ.*

![Hình H3k — gói Presentation](../figures/class-presentation.png){width=73%}

*Hình H3k — Presentation: `GraphViewModel`, `ResultViewModel`, `PlaybackController`, `GraphCanvas`, `GraphRenderer`, `MainWindow`, `App`, `ObservableObjectBase`.*

Sơ đồ đồng bộ với mã theo ba chiều, và cả ba đều được cổng 4 kiểm tự động:

1. Tập kiểu: mọi kiểu trong `src/` phải có mặt trong sơ đồ và ngược lại. Cổng so theo
   tên kiểu chứ không theo số lượng, vì kiểm số lượng sẽ bỏ sót trường hợp một lớp thiếu
   và một lớp thừa bù nhau.
2. Thành viên: mỗi thành viên khai trong sơ đồ phải tồn tại bên trong thân lớp tương
   ứng trong mã, không chỉ là một chuỗi xuất hiện trong tệp.
3. Hai đầu quan hệ: mỗi mũi tên phải trỏ tới kiểu có thật.

Cổng 4 không kiểm ngữ nghĩa của quan hệ. Nhóm đã rà tay 96 quan hệ và sửa năm chỗ sai ở
bản nháp đầu:

| Sai | Đúng | Vì sao |
|---|---|---|
| `Graph ..> GraphEdge` | bỏ | `Graph` không tham chiếu `GraphEdge`; nó khai `Edges` kiểu `WeightedEdge` |
| `Vertex <-- DistanceLabel` | `DistanceLabel --> Vertex` | mũi tên ngược chiều |
| `IGraphStep ..> VisualizationState` | từng lớp bước `..> VisualizationState` | giao diện không biết receiver; chỉ 5 lớp cụ thể giữ nó |
| `GraphService *-- Graph` | `GraphService --> Graph` | service không tạo ra đồ thị (repository tạo) |
| (thiếu) | `VisualizationState ..> VertexVisualState` | bổ sung |

### Vì sao 72 kiểu, không phải ít hơn

Một lớp chỉ đáng giữ khi nó có lý do thay đổi riêng. Nhóm dùng năm tiêu chí: lớp phải
làm được ít nhất một việc — tách một lý do đổi độc lập; đặt ranh giới kiến trúc giữa
hai tầng; gói một bất biến có nghĩa; cho phép thay thế hoặc kiểm thử; hoặc chặn một phụ
thuộc sai chiều giữa các tầng. Lớp chỉ bọc lớp khác mà không thêm việc nào trong năm
việc trên là ứng viên để bỏ.

Chỗ nào gộp được thì đã gộp: `AbstractStep` không tồn tại (5 lớp bước cài thẳng
`IGraphStep`); `Node` trong hàng đợi là một tuple chứ không phải lớp (`PriorityEntry` đã
bị bỏ theo đúng tiêu chí trên).

Bảng dưới đây cho biết mỗi nhóm cơ chế giữ trách nhiệm gì.

| Nhóm cơ chế | Trách nhiệm mất đi nếu bỏ nhóm |
|---|---|
| **Steps** — `IGraphStep`, 5 lớp bước, `StepRecorder`, `IStepObserver`, `VisualizationState`, `TimelineSnapshot` | Không còn đối tượng nào để tua lui. Mỗi lớp bước giữ đúng dữ liệu `Undo()` của nó cần (`FlowStateStep` giữ sức chứa dư trước/sau; `VertexStateStep` giữ hai `VertexVisualState`); gộp 5 lớp thì mọi bước mang hợp của mọi trường và `Undo()` phải rẽ nhánh theo loại |
| **Algorithms** — `IGraphAlgorithm`, `ShortestPathAlgorithmBase` + hai lớp con, `FordFulkersonAlgorithm`, hai heuristic, ba factory, `DistanceLabel`, `ResidualNetwork`, `ResidualArc` | Lời gọi thuật toán rơi về `switch` theo id trong ViewModel. Ba thuật toán khác cấu trúc dữ liệu và điều kiện dừng (hàng đợi ưu tiên so với DFS trên mạng thặng dư), nên gộp thì `Solve()` thành một khối `switch`; mạng thặng dư cũng mất ranh giới riêng (BR5) |
| **AlgorithmRun** — `ShortestPathRun`, `MaxFlowRun` | Hai lớp con không có trường chung (`GraphPath` + số đỉnh chốt so với `Augmentations` + `MinimumCut`); gộp thì một nửa số trường luôn `null` |
| **Persistence & Service** — `IGraphRepository`, `CsvGraphRepository`, `JsonGraphRepository`, `GraphService`, `Fmt` | Tầng trình bày đọc/ghi tệp trực tiếp; phép chọn theo đuôi tệp tràn vào tầng ứng dụng thay vì nằm ở biên; đổi định dạng chạm tầng ứng dụng và BR9 không còn nơi cài |
| **Layout** — `ILayoutStrategy`, năm lớp bố trí (`RadialLayout`, `LayeredLayout`, `ForceDirectedLayout`, `GivenCoordinatesLayout`, `AutoLayout`), `LayoutFactory`, `LayoutResult`, `LayoutRefinement` | Mỗi lần thêm bố trí phải sửa ViewModel thay vì thêm lớp (III.4, phép đo 2) |
| **Rendering** — `GraphRenderer`, `EdgeCurve`, `EdgeCurveBuilder`, `LabelLayout`, `GraphCanvas` | Phép vẽ không tách khỏi control nên không kiểm được nếu không dựng Avalonia |
| **Presentation** — `GraphViewModel`, `ResultViewModel`, `PlaybackController`, `MainWindow`, `ObservableObjectBase` | Mất chỗ duy nhất biết cả service lẫn canvas; hoặc service bị kéo xuống control, phạm ranh giới tầng (cổng 5) |
| **Error** — `GraphLabException`, hai lớp con, `ValidationIssue` | Mỗi nơi gọi tự `catch`; lỗi hệ thống lọt vào cùng nhánh với lỗi nghiệp vụ |

## II.3. Quan hệ giữa các lớp

Bảng dưới đây đối chiếu ký pháp UML với cách cài đặt: mỗi quan hệ có ít nhất một ví dụ
thật trong mã, kèm cách C# thể hiện nó.

| Quan hệ | Ký pháp UML | Ví dụ trong dự án | Cài trong C# |
|---|---|---|---|
| **Kế thừa** (generalization) | **──▷** nét liền, tam giác rỗng | `WeightedEdge : GraphEdge`; `FlowEdge : WeightedEdge`; `ShortestPathAlgorithmBase` → `DijkstraAlgorithm`, `AStarAlgorithm`; `AlgorithmRun` → `ShortestPathRun`, `MaxFlowRun`; `GraphLabException` → `ValidationException`, `GraphFormatException` | `class Con : Cha` |
| **Thực thi** (realization) | **┄┄▷** nét đứt, tam giác rỗng | `CsvGraphRepository : IGraphRepository`; `DijkstraAlgorithm : IGraphAlgorithm` (qua lớp cơ sở); `VertexStateStep : IGraphStep`; `GraphViewModel : IStepObserver`; `RadialLayout : ILayoutStrategy` | `class X : IGiao` + `<<interface>>` |
| **Hợp thành** (composition) | **◆──** hình thoi đặc | `Graph` ◆── `Vertex`; `Graph` ◆── `WeightedEdge`; `StepRecorder` ◆── `IGraphStep`; `StepRecorder` ◆── `VisualizationState`; `ResidualNetwork` ◆── `ResidualArc`; `MaxFlowRun` ◆── `Augmentation`, ◆── `MinimumCut`; `ShortestPathRun` ◆── `GraphPath`; `GraphViewModel` ◆── `ResultViewModel`; `MainWindow` ◆── `PlaybackController` | trường tạo trong hàm dựng, không nhận từ ngoài; vòng đời gắn với vật chứa |
| **Kết tập** (aggregation) | **◇──** hình thoi rỗng | `GraphPath` ◇── `Vertex` (giữ tham chiếu đỉnh do `Graph` sở hữu); `StepRecorder` ◇── `IStepObserver` (observer sống độc lập, có thể huỷ đăng ký) | trường nhận từ tham số, không sở hữu vòng đời |
| **Phụ thuộc** (dependency) | `┄┄>` nét đứt, mũi tên hở | `ShortestPathAlgorithmBase` ⇢ `DistanceLabel` (tạo trong `Solve`); `AlgorithmFactory` ⇢ `IGraphAlgorithm`; `GraphCanvas` ⇢ `GraphRenderer` ⇢ `TimelineSnapshot`; `MainWindow` ⇢ `GraphService` | tham số, biến cục bộ, hoặc gọi hàm tĩnh |
| **Liên kết** (association) | `──>` nét liền, mũi tên hở | `DistanceLabel ──> Vertex`; `ResidualArc ──> ResidualArc` (`Twin`); `GraphCanvas ──> GraphViewModel` | trường tham chiếu |

### Vì sao `Graph` ◆── `Vertex` là hợp thành, không phải kết tập

Điều phân biệt hợp thành với kết tập ở đây là vòng đời của đối tượng, không phải việc
lớp có giữ danh sách hay không. Trong mã có ba dấu hiệu:

1. `Graph.AddVertex` tạo ra đối tượng `Vertex` rồi tự giữ lấy; không có đường nào để
   đưa một `Vertex` có sẵn từ ngoài vào đồ thị.
2. `Graph.AddEdge` từ chối cạnh có đầu mút không phải chính đối tượng đỉnh mà đồ thị
   đang sở hữu (kiểm bằng `ReferenceEquals`, BR2). Vì vậy một `Vertex` không thể nằm
   trong hai đồ thị cùng lúc.
3. `Graph` là nơi duy nhất tạo đỉnh, và không có thao tác nào để gỡ một `Vertex` ra
   khỏi đồ thị. Mã bên ngoài vẫn giữ được tham chiếu tới đỉnh qua `Graph.Vertices`,
   nhưng đỉnh không có đời sống riêng: nó chỉ được tạo, nối cạnh và bỏ cùng đồ thị
   sở hữu.

Với `GraphPath` ◇── `Vertex` thì khác: `GraphPath` chỉ giữ tham chiếu tới đỉnh đã có sẵn.
Đỉnh vẫn tồn tại khi đường đi không còn, và một đỉnh có thể xuất hiện trong nhiều
`GraphPath`.

### Vì sao `ShortestPathAlgorithmBase` là lớp trừu tượng, không phải giao diện

Có ba thuật toán nhưng chỉ hai thuật toán chia sẻ khung vòng lặp (Dijkstra và A\*);
Ford–Fulkerson có cấu trúc hoàn toàn khác. Về cơ chế, lớp cơ sở trừu tượng này là một
Template Method: `Solve()` cố định khung vòng lặp, hai lớp con chỉ điền hai điểm biến
thiên (`Priority`, `Prepare`). Cách này tránh chép vòng lặp hai lần và không nhét
Ford–Fulkerson vào một khung không liên quan. Một thiết kế chỉ có giao diện vẫn làm
được, nhưng phải thêm một cơ chế khác (lớp trợ giúp hoặc phương thức dùng chung) để
chia sẻ phần cài đặt, tức thêm một cộng sự không có lý do đổi riêng.

```
IGraphAlgorithm
   ├── ShortestPathAlgorithmBase (abstract: vòng lặp, dựng đường)
   │      ├── DijkstraAlgorithm   (Priority = g)
   │      └── AStarAlgorithm      (Priority = g + h; Prepare → BR7)
   └── FordFulkersonAlgorithm
```

Bản nháp đầu cho `AStarAlgorithm : DijkstraAlgorithm`. Quan hệ đó sai về ngữ nghĩa
("A\* là một Dijkstra" không đúng) và là phản ví dụ cho nguyên lý thay thế được. Đổi
sang lớp cơ sở trừu tượng, `DijkstraAlgorithm` chỉ còn 9 dòng.

## II.4. Bốn sơ đồ tương tác

Cả bốn sơ đồ phản ánh đúng thứ tự gọi hàm khi chạy; tên phương thức trên sơ đồ là tên
thật trong mã. Mỗi sơ đồ vẽ các cột chính để chữ còn đọc được khi in; lời gọi phụ (tạo
tham số, `ValidateFor`, `IGraphStep.Apply`) ghi trong note.

### H4 — Chạy Dijkstra từ lúc bấm nút tới lần vẽ lại (UC4 + UC5)

![Hình H4 — tuần tự: chạy Dijkstra từ nút bấm tới lần vẽ lại](../figures/run-dijkstra.png){width=100%}

*Hình H4 — chạy Dijkstra từ nút bấm tới lần vẽ lại. Nguồn `diagrams/sequence/run-dijkstra.puml`.*

Thứ tự then chốt: `Solve()` kiểm dữ liệu trước (`graph.Validate()` → BR1,
`parameters.ValidateFor()` → BR6) rồi mới vào vòng lặp. Mọi bước đều đi qua
`StepRecorder.Record`, nên timeline và trạng thái hiển thị không thể lệch nhau.

`Settle()` sinh hai bước cho mỗi đỉnh được chốt: một `VertexStateStep` (nhãn và cờ đã
chốt) và một `MetricUpdateStep` (số đỉnh đã chốt). Vì vậy `TotalSteps` lớn hơn số đỉnh
chốt, và thanh tua dài hơn số đỉnh.

### H5 — Tua lui và kéo thanh tua (UC5)

![Hình H5 — tuần tự: tua lui và kéo thanh tua](../figures/undo-seek.png){width=96%}

*Hình H5 — tua lui và kéo thanh tua. Nguồn `diagrams/sequence/undo-seek.puml`.*

Sơ đồ này cho thấy đường tua lui không đi qua `Solve()`. Timeline là bản ghi của một lần
chạy, không phải lần chạy lại: tính tất định chỉ cần đúng một lần (lúc ghi), và điều
kiện còn lại là từng cặp `Apply()/Undo()` phải đúng (BR10). Đây cũng là điểm yếu cố hữu
của thiết kế. Nếu một `Undo()` sai, chương trình không ném ngoại lệ nào mà chỉ tua lại
sai; vì vậy `StepRecorder` và 5 lớp bước chiếm phần lớn ca kiểm thử (11 ca).

### H6 — Ford–Fulkerson trên mạng thặng dư (UC4)

![Hình H6 — tuần tự: Ford–Fulkerson trên mạng thặng dư](../figures/ford-fulkerson.png){width=100%}

*Hình H6 — Ford–Fulkerson trên mạng thặng dư. Nguồn `diagrams/sequence/ford-fulkerson.puml`.*

Hai chi tiết đáng chú ý:

1. `ResidualNetwork.From` kiểm BR5 ngay ở hàm dựng, trước khi thuật toán chạy, nên vòng
   lặp không phải kiểm lại xem từng cạnh có sức chứa hay không.
2. Trước vòng lặp, thuật toán ghi nhãn `0/sức chứa` cho mọi cạnh. Nếu thiếu bước này,
   cạnh chưa từng được đẩy luồng sẽ không có nhãn và canvas vẽ trọng số `0`, vô nghĩa
   trên mạng luồng. Lỗi này có thật trong bản nháp đầu và được phát hiện bằng ca kiểm
   thử `FordFulkerson_FlowConservation_HoldsOnEveryEdgeLabel`.

### H7 — Hoạt động: nạp tệp có xử lý lỗi (UC1)

![Hình H7 — hoạt động: nạp tệp có xử lý lỗi](../figures/load-graph.png){width=84%}

*Hình H7 — hoạt động nạp tệp có nhánh lỗi. Nguồn `diagrams/activity/load-graph.puml`.*

Sơ đồ này thể hiện hai quy tắc:

- **BR8**: lỗi được gom vào danh sách `ValidationIssue` kèm số dòng và ném một lần sau
  khi đọc hết tệp, không dừng ở lỗi đầu tiên, để người dùng sửa được cả tệp trong một
  lượt.
- **BR9**: nhánh lỗi không có phép gán nào vào `GraphService.Current`. Đồ thị đang mở
  chỉ bị thay ở nhánh thành công, sau khi đồ thị tạm đã dựng xong.

## II.5. Đối chiếu use case với lớp

Bảng này nối Phần I với Phần II: mỗi use case do những lớp nào thực hiện.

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

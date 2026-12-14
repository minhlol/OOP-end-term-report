# Phần IV — Nguyên lý lập trình hướng đối tượng

> Ứng với mục **"Nguyên lý LTHĐT & Code (2 điểm)"** — các dòng 13, 14, 15, 16.
> Mỗi khẳng định dưới đây trỏ tới một `Tệp:Lớp.Phương thức` cụ thể; cổng 1 kiểm tự động
> rằng những cặp đó là thành viên thật.

## IV.1. Trừu tượng hoá và đóng gói

### Trừu tượng hoá — bốn hợp đồng

| Giao diện | Trừu tượng hoá cái gì | Số thành viên | Ai cài |
|---|---|---:|---|
| `IGraphAlgorithm` | "một thuật toán chạy được trên đồ thị" | 3 | 3 lớp (qua lớp cơ sở) |
| `IGraphRepository` | "một định dạng tệp đọc/ghi được" | 2 | 2 lớp |
| `ILayoutStrategy` | "một cách bố trí đỉnh" | 3 | 3 lớp |
| `IStepObserver` | "một view muốn biết timeline đổi" | 1 | 2 lớp |

Giao diện được giữ **nhỏ có chủ ý**: `IStepObserver` có đúng 1 phương thức, `IGraphStep`
đúng 3 (`Apply`, `Undo`, `Description`). Giao diện nhỏ làm lớp cài dễ viết và giảm nguy
cơ phải sửa mọi lớp cài khi thêm thành viên.

Minh hoạ tách **đặc tả** khỏi **cài đặt**: `GraphViewModel.Run` không biết nó đang chạy
Dijkstra hay Ford–Fulkerson; nó chỉ biết `IGraphAlgorithm`. Ba thuật toán có cấu trúc dữ
liệu khác hẳn nhau (hàng đợi ưu tiên so với DFS trên mạng thặng dư) mà nơi gọi không
phải có một dòng `if` nào.

### Đóng gói — che trạng thái, kiểm tại biên

| Lớp | Trạng thái được che | Cách kiểm |
|---|---|---|
| `Graph` | `_vertices`, `_edges`, `_verticesById`, `_edgeIds` — `private readonly`; bên ngoài chỉ thấy `IReadOnlyList` | `AddVertex`, `AddEdge` kiểm BR1, BR2 |
| `Vertex` | Toàn bộ thuộc tính `get`-only; đặt qua hàm dựng | Hàm dựng từ chối id rỗng và id chứa `->` / `,` |
| `WeightedEdge` | `Weight` là `get`-only | Hàm dựng kiểm BR3 (hữu hạn; trọng số âm là dữ liệu hợp lệ, BR12 thuộc về thuật toán) |
| `FlowEdge` | `Capacity` là `get`-only | Hàm dựng kiểm BR4 |
| `StepRecorder` | `_steps`, `_observers`, `Cursor` — con trỏ chỉ đổi được qua `StepForward`/`StepBack`/`SeekTo` | Không có setter công khai cho `Cursor` |
| `GraphService` | `Current` có setter **private** | Chỉ đổi ở nhánh thành công của `Load` (BR9) |

**Điểm đáng nêu:** `Graph` trả `IReadOnlyList<Vertex>` chứ không trả `List<Vertex>`. Nếu
trả `List`, người dùng có thể thêm đỉnh vòng qua `Graph.AddVertex` và phá vỡ bất biến id duy nhất mà
`AddVertex` bảo vệ. Đóng gói ở đây không phải "cho vui" — nó là điều kiện để BR1 có giá
trị.

**Đóng gói không đồng nghĩa với "mọi thứ private".** `VisualizationState` có setter
công khai (`SetVertex`, `SetEdge`) vì nó **là** đối tượng nhận của Command: các lớp bước
phải ghi được vào nó. Cái được che ở đây là **ai** giữ tham chiếu tới nó: chỉ
`StepRecorder` sở hữu `VisualizationState`, và tầng vẽ chỉ đọc qua `Snapshot()`.

### Nơi kiểm quy tắc — nguyên tắc đã dùng

Hàm dựng chỉ giữ **bất biến cục bộ** (một mình đối tượng quyết định được). Quy tắc phụ
thuộc ngữ cảnh nằm ở nơi có đủ ngữ cảnh:

| Quy tắc | Nơi kiểm | Vì sao không ở hàm dựng |
|---|---|---|
| BR3, BR4 (trọng số, sức chứa) | `WeightedEdge`, `FlowEdge` — **hàm dựng** | Cục bộ: một mình `WeightedEdge` biết trọng số hợp lệ hay không |
| BR1, BR2 (id, hai đầu mút) | `Graph.AddVertex`, `Graph.AddEdge` | Cần biết **toàn bộ** đồ thị mới quyết định được id có trùng |
| BR5 (có hướng + toàn `FlowEdge`) | `ResidualNetwork.EnsureFlowCapable` | Cần biết **mọi** cạnh của đồ thị |
| BR6 (nguồn/đích) | `AlgorithmParameters.ValidateFor` | Cần biết **loại thuật toán** |
| BR7 (hình học heuristic) | `EuclideanHeuristic.ValidateFor` | Cần biết **mọi đỉnh và mọi cạnh** |
| BR9 (không thay đồ thị khi lỗi) | `GraphService.Load` | Cần biết **trạng thái đang mở** |

Nhồi BR1 vào hàm dựng `Graph` sẽ là sai về ngữ nghĩa: một `Graph` rỗng là hợp lệ **trong
lúc dựng**, chỉ không hợp lệ **khi chạy thuật toán** — và đó là lý do `Validate()` tồn tại
như một phương thức riêng, không phải một phép kiểm trong hàm dựng.

## IV.2. Kế thừa, đa hình và khả năng thay thế

### Bốn cây kế thừa

```
1. GraphEdge (abstract)                2. AlgorithmRun (abstract)
     └─ WeightedEdge                        ├─ ShortestPathRun
          └─ FlowEdge                       └─ MaxFlowRun

3. ShortestPathAlgorithmBase (abstract)  4. GraphLabException
     ├─ DijkstraAlgorithm                    ├─ ValidationException
     └─ AStarAlgorithm                       └─ GraphFormatException
```

Cộng thêm `IGraphAlgorithm` (giao diện) với ba cài đặt, và `ObservableObjectBase` →
`GraphViewModel`, `ResultViewModel` (hai ViewModel).

### Vì sao mỗi cây hợp lý

| Cây | Quan hệ ngữ nghĩa | Dấu hiệu nó đúng |
|---|---|---|
| `GraphEdge` → `WeightedEdge` → `FlowEdge` | "cạnh có trọng số **là một** cạnh"; "cạnh có sức chứa **là một** cạnh có trọng số" | Mỗi mức thêm **đúng một** thuộc tính và **không** siết tiền điều kiện của lớp cha |
| `AlgorithmRun` → 2 lớp con | "kết quả tìm đường **là một** kết quả chạy" | Lớp cha chỉ có thuộc tính chung thật (`Parameters`, `StepCount`, `Summary` trừu tượng); không lớp con nào có trường thừa phải để `null` |
| `ShortestPathAlgorithmBase` → 2 lớp con | "Dijkstra và A\* **là** thuật toán tìm đường một nguồn" | Chúng chia sẻ **nguyên** vòng lặp; khác nhau đúng hai điểm (`Priority`, `Prepare`) |
| `GraphLabException` → 2 lớp con | "lỗi định dạng **là một** lỗi của thư viện" | Một `catch (GraphLabException)` bắt được mọi lỗi nghiệp vụ, và không lọt lỗi hệ thống |

### Nguyên lý thay thế được (LSP) — kiểm bằng test

Không phát biểu suông. Ba ca kiểm thử khẳng định trực tiếp:

| Ca kiểm thử | Khẳng định |
|---|---|
| `FlowEdge_IsSubstitutableWhereWeightedEdgeIsExpected` | Trong phạm vi hợp đồng lớp cha, `FlowEdge` thay được `WeightedEdge`: `Graph.AddEdge` nhận nó, `Neighbours` trả nó, `Weight` vẫn đúng |
| `AStar_WithZeroHeuristicMatchesDijkstra` | Hai cài đặt khác nhau của cùng giao diện cho **cùng kết quả** khi heuristic bằng 0 — thay thế được mà không đổi hành vi quan sát được |
| `Factory_CreatesEverySupportedAlgorithm` | Cùng một biến kiểu `IGraphAlgorithm` chạy được cả ba thuật toán |

Phạm vi của khẳng định phải nói đúng: thay thế được **trong hợp đồng kế thừa**, không
phải ở mọi thao tác trên đồ thị. Thuật toán luồng đòi thêm tiền điều kiện riêng — mọi
cạnh phải là `FlowEdge` (BR5) — và `ResidualNetwork.From` **kiểm** tiền điều kiện đó
trước khi dựng mạng thặng dư, thay vì ép kiểu ngầm. Các ca kiểm thử trên chứng minh hợp
đồng lớp cha được giữ nguyên; chúng không chứng minh rằng mọi thao tác đồ thị chấp nhận
mọi kiểu con.

**Phản ví dụ đã sửa.** Bản nháp đầu cho `AStarAlgorithm : DijkstraAlgorithm`. Về mặt
máy móc nó chạy đúng, nhưng nó khẳng định "A\* **là một** Dijkstra" — sai ngữ nghĩa, vì
một `AStarAlgorithm` không thể thay `DijkstraAlgorithm` ở nơi kỳ vọng hành vi
"luôn chốt theo `g`". Đổi sang lớp cơ sở trừu tượng `ShortestPathAlgorithmBase` để quan
hệ nói đúng điều đúng: cả hai **là** thuật toán tìm đường, và khác nhau ở **cách chọn
khoá ưu tiên**.

Đây cũng là lý do `DijkstraAlgorithm` chỉ còn 9 dòng: nó không "là cơ sở", nó chỉ khai
`Kind`, `DisplayName` và dùng `Priority = g` mặc định của lớp cơ sở.

### Đa hình thể hiện ở đâu

| Chỗ | Cơ chế |
|---|---|
| `IGraphAlgorithm.Solve` | Phân giải tới lớp cài đặt tương ứng |
| `Priority(label, target)` trong lớp cơ sở | Phân giải tới `DijkstraAlgorithm` hoặc `AStarAlgorithm` (**đa hình lần hai trong cùng một lời gọi**) |
| `IGraphStep.Apply()` | Phân giải tới 5 lớp bước |
| `IStepObserver.OnTimelineChanged` | Phân giải tới `GraphViewModel` và `ResultViewModel` — **một nguồn, hai view** |
| `AlgorithmRun.Summary` (trừu tượng) | Phân giải tới `ShortestPathRun` hoặc `MaxFlowRun` |
| `GraphLabException` | `catch` một kiểu bắt được hai loại lỗi cụ thể |

## IV.3. Trách nhiệm đơn nhất và quy ước mã

### Mỗi lớp một nhiệm vụ

| Lớp | Nhiệm vụ duy nhất | Nếu gộp sẽ hỏng gì |
|---|---|---|
| `Graph` | Giữ bất biến cấu trúc đồ thị | Nếu nó cũng chạy thuật toán: không dùng lại được cho Ford–Fulkerson |
| `DistanceLabel` | Giữ trạng thái một đỉnh trong lúc tìm kiếm | Nếu đặt trong `Vertex`: đồ thị đã nạp bị bẩn sau mỗi lần chạy |
| `StepRecorder` | Giữ lịch sử bước và con trỏ | Nếu nó cũng vẽ: Core phụ thuộc Avalonia |
| `GraphCanvas` | Vẽ | Nếu nó cũng chạy thuật toán: không kiểm thử được mà không dựng UI |
| `GraphService` | Điều phối một use case I/O | Nếu repository tự chọn định dạng: thêm định dạng phải sửa từng repository |
| `ResultViewModel` | Hiển thị kết quả | Nếu gộp vào `GraphViewModel`: hai lý do đổi trong một lớp |

Bằng chứng gián tiếp: mỗi lớp trên có **một** nhóm ca kiểm thử tương ứng, và mỗi ca
kiểm thử dựng đúng lớp đó mà không cần các lớp khác (trừ lớp cơ sở).

### Quy ước mã (áp dụng nhất quán toàn dự án)

| Quy ước | Ví dụ |
|---|---|
| Kiểu và thành viên công khai: `PascalCase` | `Graph`, `ShortestPathRun`, `AddVertex`, `OnTimelineChanged` |
| Trường private: `_camelCase` | `_vertices`, `_steps`, `_currentIndex` |
| Giao diện tiền tố `I` | `IGraphAlgorithm`, `IStepObserver`, `ILayoutStrategy` |
| Tên tệp = tên kiểu | `ResidualNetwork.cs` chứa `ResidualNetwork` |
| Tham số: `camelCase`; tham số kiểu `out`/`ref` đặt tên theo nghĩa | `TryGetVertex(string id, out Vertex vertex)` |
| Mã quy tắc xuất hiện trong thông điệp ngoại lệ | `"BR12: Dijkstra yêu cầu trọng số không âm"` |
| Không dùng `var` cho kiểu nguyên thuỷ; dùng cho kiểu hiển nhiên từ vế phải | `var label = new DistanceLabel(v)` |

Quy ước này do nhóm tự đặt (giáo trình không quy định bộ quy ước cụ thể) và được giữ
nhất quán trên **68 kiểu trong 69 tệp nguồn** — đó là điều dòng 15 yêu cầu.

**Mã quy tắc trong thông điệp ngoại lệ** là quyết định có chủ ý: nó làm cho việc kiểm
"BR nào được cài ở đâu" trở thành việc **grep được**, và cổng 2 dựa vào chính nó.

### Giao diện nhỏ

| Giao diện | Số thành viên | Ghi chú |
|---|---:|---|
| `IStepObserver` | 1 | Đúng một phương thức |
| `IGraphRepository` | 2 | Đọc và ghi — cố ý gộp vì cùng khái niệm "định dạng tệp" |
| `IGraphStep` | 3 | `Description`, `Apply`, `Undo` |
| `IGraphAlgorithm` | 3 | `Kind`, `DisplayName`, `Solve` |
| `IHeuristic` | 4 | `Id`, `DisplayName`, `Estimate`, `ValidateFor` |
| `ILayoutStrategy` | 3 | `Id`, `DisplayName`, `Compute` |

Không giao diện nào vượt 4 thành viên. Kiểm thử dựng đối tượng giả (ví dụ
`CollectingObserver` trong `StepRecorderTests`) chỉ phải cài một phương thức — đó là
lợi ích thực dụng của giao diện nhỏ.

## IV.4. Phụ thuộc qua giao diện

### Ai phụ thuộc vào cái gì

| Nơi phụ thuộc | Phụ thuộc vào | **Không** phụ thuộc vào |
|---|---|---|
| `GraphViewModel` | `IGraphAlgorithm`, `ILayoutStrategy`, `StepRecorder` | `DijkstraAlgorithm`, `RadialLayout` (tên lớp cụ thể) |
| `GraphViewModel`, `ResultViewModel` | `IStepObserver` (với tư cách người cài) | — |
| `GraphService` | `IGraphRepository` | `CsvGraphRepository`, `JsonGraphRepository` |
| `AStarAlgorithm` | `IHeuristic` | `ZeroHeuristic`, `EuclideanHeuristic` |
| `StepRecorder` | `IGraphStep`, `IStepObserver` | 5 lớp bước cụ thể, 2 ViewModel |
| `FordFulkersonAlgorithm` | `ResidualNetwork` (kiểu cụ thể — xem dưới) | — |

### Bằng chứng: đổi nơi lưu trữ chỉ đổi một dòng

`GraphService.RepositoryFor` là **nơi duy nhất** biết định dạng:

```csharp
public static IGraphRepository RepositoryFor(string path) =>
    path.EndsWith(".json", StringComparison.OrdinalIgnoreCase)
        ? new JsonGraphRepository()
        : new CsvGraphRepository();
```

Muốn thêm định dạng thứ ba (ví dụ XML): thêm một lớp cài `IGraphRepository`, thêm một
nhánh trong đúng hàm này. `GraphService.Load`, `GraphService.Save`, `GraphViewModel`,
`MainWindow` và **không ca kiểm thử nào** phải sửa.

Cùng lập luận với `AlgorithmFactory`, `HeuristicFactory`, `LayoutFactory` — bốn chỗ duy
nhất trong toàn dự án có `new` cho tầng miền.

### Trường hợp cố ý **không** dùng giao diện

`FordFulkersonAlgorithm` phụ thuộc trực tiếp vào lớp `ResidualNetwork`, không qua giao
diện. Lý do: `ResidualNetwork` không có cài đặt thứ hai và **không nên** có — nó mã hoá
định lý max-flow min-cut, và một "giao diện mạng thặng dư" sẽ cho phép tồn tại cài đặt
sai định lý. Trừu tượng hoá chỉ có giá trị khi có ≥2 cài đặt thật.

Tương tự, `StepRecorder` phụ thuộc lớp `VisualizationState` cụ thể vì đó là **receiver**
duy nhất của các bước; thêm receiver thứ hai sẽ là thêm một trục thay đổi không có nhu cầu.

Đây là điểm cần nói rõ khi bảo vệ: **trừu tượng hoá có chi phí**, và không trừu tượng
hoá một thứ chỉ có một cài đặt là quyết định đúng, không phải thiếu sót.

### Ranh giới tích hợp giữa hai thành viên

Bốn giao diện (gom thành ba nhóm hợp đồng) là **hợp đồng** giữa hai người; không ai đổi
mà không báo người kia:

| Giao diện | Minh cài | Hùng cài |
|---|---|---|
| `IGraphAlgorithm` | — (Minh không cài lớp nào; chỉ dùng qua `AlgorithmFactory`) | 3 thuật toán |
| `IGraphRepository` | 2 repository | (Hùng không cài) |
| `IGraphStep` / `IStepObserver` | 5 lớp bước, `StepRecorder` | 2 ViewModel |

Nhờ đó hai người làm song song được: Minh hoàn thành `StepRecorder` trước khi có canvas,
Hùng dựng canvas trước khi có thuật toán xong — vì cả hai chỉ cần biết giao diện.

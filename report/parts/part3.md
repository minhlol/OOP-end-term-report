# Phần III — Mẫu thiết kế

> Ứng với mục **"Design Pattern & Code (2 điểm)"** — các dòng 9, 10, 11, 12.

## III.1. Bốn mẫu và lý do chọn

Đề bài yêu cầu tối thiểu ba mẫu; nhóm dùng bốn (Command, Observer, Strategy, Factory).
Nhóm không chọn thêm vì mỗi mẫu phải giải quyết một vấn đề có thật trong bài toán này,
chứ không phải một mẫu có thể gắn vào. Thêm một mẫu cũng có nghĩa thêm một cơ chế phải
cài cho đúng và phải giải thích được.

| Mẫu | Vấn đề nếu **không** dùng | Mẫu giải quyết gì | Phương án đã loại |
|---|---|---|---|
| **Command** | Không tua lui được; hoặc phải lưu ảnh trạng thái toàn bộ mỗi bước | Đóng gói mỗi bước thành đối tượng có `Apply()`/`Undo()` | Lưu ảnh trạng thái: bộ nhớ O(bước × kích thước ảnh), và **không giải thích được** vì sao trạng thái đổi |
| **Observer** | `StepRecorder` phải biết cụ thể canvas và panel kết quả ⇒ tầng miền phụ thuộc tầng trình bày | Một nguồn sự thật, nhiều view tự cập nhật | Gọi trực tiếp: Core phải tham chiếu Avalonia — vi phạm ranh giới tầng, cổng 5 sẽ báo lỗi |
| **Strategy** | `switch` theo id thuật toán/bố trí nằm rải trong ViewModel, UI và test | Thay thuật toán/bố trí/heuristic khi chạy mà không sửa nơi gọi | Kế thừa cứng: thêm thuật toán phải sửa lớp cha |
| **Factory** | Nơi gọi phải biết tên lớp cụ thể; thêm thuật toán phải sửa 3 nơi | Ánh xạ id (dữ liệu) sang lớp cài đặt | `if/else` rải rác: chính là vấn đề cần tránh |

### Những thứ cố ý không dùng như mẫu chính

| Cấu trúc | Có trong mã? | Vì sao không phải mẫu chính |
|---|---|---|
| **Facade** | `GraphService` là một lớp che 3 lớp (2 repository + `Graph`), nhưng chỉ **một** điểm vào | Muốn gọi là Facade thì phải có hệ thống con phức tạp với nhiều lối vào. Dự án chỉ có một, nên đây chỉ là một tầng gọi thêm. Báo cáo không nhận danh hiệu mẫu cho nó. |
| **Template Method** | `ShortestPathAlgorithmBase.Solve()` cố định khung, lớp con override `Priority()`/`Prepare()` | Đúng là Template Method về cơ chế, nhưng giáo trình môn không dạy mẫu này; gọi tên một mẫu ngoài tài liệu sẽ buộc phải giải thích thêm mà không được điểm thêm. Mô tả bằng cơ chế ("khung cố định, lớp con chỉ đổi hai điểm") là đủ. |
| **Repository** | `IGraphRepository` + 2 cài đặt | Cùng lý do: mẫu thuộc PoEAA, không thuộc GoF và không có trong bài giảng. Báo cáo mô tả nó là **trừu tượng hoá lưu trữ**, phục vụ dòng 16 (phụ thuộc qua giao diện), không tính vào số mẫu. |
| **Singleton** | Không có | Không có nhu cầu đúng-một-thể-hiện; mọi lớp đều được tiêm từ ngoài nên kiểm thử được. |
| **Adapter** | Không có | Không có hệ thống cũ nào cần chuyển đổi giao diện. Gọi repository là Adapter sẽ là gọi sai tên. |

Cả bốn mẫu được đếm đều có trong bài giảng (Bai 16), nên đối chiếu được với mã.

## III.2. Vai trò từng lớp trong mẫu

Bảng dưới đối chiếu participant, lớp cụ thể và tệp — nội dung trả lời câu hỏi "vai trò
của từng lớp trong sơ đồ Design Pattern là gì".

### Command

| Vai trò (GoF) | Lớp cụ thể | Tệp |
|---|---|---|
| **Command** (giao diện) | `IGraphStep` — `Description`, `Apply()`, `Undo()` | `Steps/IGraphStep.cs` |
| **ConcreteCommand** ×5 | `VertexStateStep`, `EdgeStateStep`, `MetricUpdateStep`, `FlowStateStep`, `HighlightPathStep` | `Steps/*Step.cs` |
| **Receiver** | `VisualizationState` (trạng thái hiển thị), `ResidualArc` (sức chứa dư) | `Steps/VisualizationState.cs`, `Model/ResidualArc.cs` |
| **Invoker** | `StepRecorder` — giữ danh sách bước và con trỏ | `Steps/StepRecorder.cs` |
| **Client** | `ShortestPathAlgorithmBase`, `FordFulkersonAlgorithm` — tạo bước và gọi `Record` | `Algorithms/*.cs` |

### Observer

| Vai trò | Lớp cụ thể | Tệp |
|---|---|---|
| **Subject** | `StepRecorder` — `Subscribe`, `Unsubscribe`, phát khi con trỏ đổi | `Steps/StepRecorder.cs` |
| **Observer** (giao diện) | `IStepObserver` — một phương thức `OnTimelineChanged` | `Steps/IStepObserver.cs` |
| **ConcreteObserver** ×2 | `GraphViewModel` (vẽ canvas), `ResultViewModel` (panel kết quả) | `App/ViewModels/*.cs` |
| **Dữ liệu thông báo** | `TimelineSnapshot` — bất biến, sao chép khi phát | `Steps/TimelineSnapshot.cs` |

### Strategy

Strategy được dùng ba lần:

| Vai trò | Lần 1 — thuật toán | Lần 2 — heuristic | Lần 3 — bố trí |
|---|---|---|---|
| **Strategy** | `IGraphAlgorithm` | `IHeuristic` | `ILayoutStrategy` |
| **Concrete Strategy** | `DijkstraAlgorithm`, `AStarAlgorithm`, `FordFulkersonAlgorithm` | `ZeroHeuristic`, `EuclideanHeuristic` | `RadialLayout`, `LayeredLayout` (+ `GridLayout` ở phần mở rộng) |
| **Context** | `GraphViewModel` | `AStarAlgorithm` (được tiêm hàm ước lượng) | `GraphViewModel` |
| **Client chọn** | `AlgorithmFactory` | `HeuristicFactory` | `LayoutFactory` |

### Factory

| Vai trò | Lớp cụ thể | Tệp |
|---|---|---|
| **Product** | `IGraphAlgorithm`, `IHeuristic`, `ILayoutStrategy` | `Algorithms/`, `Layout/` |
| **ConcreteProduct** | 3 thuật toán, 2 heuristic, 5 bố trí | như trên |
| **Factory** | `AlgorithmFactory`, `HeuristicFactory`, `LayoutFactory` | `Algorithms/`, `Layout/` |

`AlgorithmFactory` là Simple Factory idiom — một hàm tĩnh chọn theo id — chứ không phải
Factory Method của GoF, vì không có lớp con factory.

## III.3. Cơ chế phối hợp khi chương trình chạy

Phần này trả lời dòng 11: *"cài đặt đúng cơ chế phối hợp (đa hình, ủy quyền, khởi tạo)"*.

### Đa hình — lời gọi không biết lớp cụ thể

```csharp
// GraphViewModel.Run()
var algorithm = AlgorithmFactory.Create(
    SelectedAlgorithmId, SelectedHeuristicId);
var run = algorithm.Solve(                   // gọi qua giao diện
    _graph, parameters, Recorder);
```

Biến `algorithm` có kiểu `IGraphAlgorithm`; khi chạy, `Solve` phân giải tới
`ShortestPathAlgorithmBase.Solve` hoặc `FordFulkersonAlgorithm.Solve`. Trong
`ShortestPathAlgorithmBase`, lời gọi `Priority(label, target)` lại phân giải tiếp tới
`DijkstraAlgorithm` (trả `g`) hoặc `AStarAlgorithm` (trả `g + h`). Một lời gọi như vậy
đi qua ba tầng đa hình, không có `switch` nào ở tầng gọi.

Bằng chứng test: `Factory_CreatesEverySupportedAlgorithm` và
`AStar_WithZeroHeuristicMatchesDijkstra` chạy cùng một biến kiểu `IGraphAlgorithm`.

### Ủy quyền — mỗi bước tự làm phần của mình

```csharp
// StepRecorder.StepForward()
_steps[Cursor].Apply();   // ủy quyền cho bước cụ thể
Cursor++;
Notify();
```

`StepRecorder` không biết thay đổi nào đang diễn ra: nó chỉ giữ con trỏ và ủy quyền.
`VertexStateStep.Apply()` ghi vào `VisualizationState`; `FlowStateStep.Apply()` ghi vào
`ResidualArc.ResidualCapacity`. Nhờ vậy cùng một recorder phục vụ cả trạng thái hiển thị
lẫn trạng thái mạng thặng dư mà không cần biết về chúng.

`FlowStateStep` kiểm mọi cung trước khi sửa cung đầu tiên (`EnsureState`), nên một bước
cũ áp lên trạng thái khác sẽ ném `BR10` mà không để lại trạng thái nửa vời. Việc áp
dụng có tính nguyên tử, hoàn tác cũng vậy.

### Khởi tạo — nơi duy nhất biết tên lớp cụ thể

```csharp
// AlgorithmFactory.Create
"dijkstra"        => new DijkstraAlgorithm(),
"astar" or "a*"   => new AStarAlgorithm(
    HeuristicFactory.Create(heuristicId)),
"ford-fulkerson"  => new FordFulkersonAlgorithm(),
```

Toàn bộ chỗ `new` của tầng thuật toán nằm trong ba factory. Đây là hệ quả của việc dùng
id dạng dữ liệu thay vì `if/else` rải trong UI, và cũng là điều kiện để bảng ở mục
III.4 đo được chi phí mở rộng.

### Luồng phối hợp đầy đủ

```
Người dùng bấm Chạy
  → GraphViewModel.Run()                      [Context của Strategy]
    → AlgorithmFactory.Create(id)             [Factory: khởi tạo]
      → AStarAlgorithm(...)                   [ConcreteStrategy]
    → algorithm.Solve(graph, params, recorder) [đa hình]
      → graph.Validate()                       [BR1]
      → parameters.ValidateFor(...)            [BR6]
      → heuristic.ValidateFor(graph)           [BR7 — Strategy lần 2]
      → vòng lặp: recorder.Record(step)        [Command: ủy quyền]
          → step.Apply()                       [đa hình]
          → recorder.Notify()                  [Observer: phát]
            → GraphViewModel.OnTimelineChanged  [ConcreteObserver 1]
            → ResultViewModel.OnTimelineChanged [ConcreteObserver 2]
  → recorder.SeekTo(0)                         [Command: tua]
```

Bốn mẫu gặp nhau trong một lần bấm nút, và không mẫu nào gọi trực tiếp mẫu khác qua
lớp cụ thể — chỉ qua giao diện.

## III.4. Đánh giá hiệu quả và thực hành mở rộng

Dòng 12 yêu cầu *"đánh giá hiệu quả của Design Pattern và thực hành mở rộng thêm chức
năng/lớp mới ngay trên code"*. Nhóm đo bằng số tệp phải sửa.

### Phép đo 1 — thêm một thuật toán

Muốn thêm Bellman–Ford: viết `BellmanFordAlgorithm : IGraphAlgorithm` (hoặc kế thừa
`ShortestPathAlgorithmBase`), thêm một nhánh trong `AlgorithmFactory.Create`.

| Việc phải làm | Số tệp |
|---|---|
| Thêm lớp thuật toán | **1 tệp mới** |
| Đăng ký trong factory | **1 dòng** trong tệp có sẵn |
| Sửa ViewModel / canvas / test cũ | **0** |

### Phép đo 2 — thêm một bố trí (đã làm thật)

Nhóm đã làm phép đo này ba lần; lần thứ ba là bố trí lực ở mục V.2. Bản mở rộng nằm ở
`docs/demo/` và trên nhánh `demo/grid-layout`:

| Tệp | Loại | Số dòng |
|---|---|---|
| `src/GraphLab.Core/Layout/GridLayout.cs` | **mới** — một lớp cài `ILayoutStrategy` | +42 |
| `src/GraphLab.Core/Layout/LayoutFactory.cs` | sửa — thêm một nhánh `case` và một id trong `SupportedIds` | +3 −2 |
| `tests/GraphLab.Tests/Layout/GridLayoutTests.cs` | **mới** — 4 ca | +74 |

**Tổng: 3 tệp, +119 −2. Không có ca kiểm thử cũ nào phải sửa** (134 → 138 ca, tất cả
xanh), kể cả ca kiểm "factory liệt kê đúng những gì nó tạo được", vì ca đó đối chiếu hai
chiều chứ không ghim số lượng.

Chi phí thêm một bố trí vì vậy là một lớp và một dòng đăng ký. Nếu `GraphViewModel` viết
`switch (layoutId)` thì mỗi bố trí mới phải sửa ViewModel. Bố trí `force` ở mục V.2 đi
theo cùng con đường đó: thêm một lớp, một dòng trong factory, và giao diện tự có thêm lựa
chọn — `GraphViewModel.LayoutIds` đọc từ `LayoutFactory.SupportedIds`, không giữ mảng
cứng.

### Phép đo 3 — chi phí của chính Command (mặt trái)

Mặt trái của thiết kế cũng cần nêu:

| Lợi ích | Giá phải trả |
|---|---|
| Bộ nhớ O(số bước), mỗi bước vài chục byte | Mỗi lớp bước phải cài `Undo()` **đúng** |
| Timeline vừa là dữ liệu vừa là lời giải thích | Lỗi `Undo()` **không ném ngoại lệ** — chỉ tua sai |
| Hoàn tác **một bước** O(|Δ|) — chỉ chạm đúng ô bước đó đổi; tua qua k bước là O(k·|Δ|), vẫn không chạy lại thuật toán | 5 lớp bước + 11 ca kiểm thử để bảo đảm BR10 |

Vì vậy `StepRecorder` và các lớp bước chiếm tỉ lệ lớn nhất trong bộ kiểm thử.

### Phép đo 4 — số đỉnh chốt: A\* so với Dijkstra

Phép đo dưới đây đo hiệu quả của Strategy lần 2 (heuristic):

| Bộ dữ liệu | Cặp đỉnh | Dijkstra | A\* + Euclid | Chi phí |
|---|---|---:|---:|---:|
| `grid-consistent` | `00 → 04` | chốt **11** | chốt **5** | 400 (cả hai) |
| `grid-consistent` | `00 → 34` | chốt 20 | chốt 20 | 700 (cả hai) |
| `small-weighted` | `A → E` | chốt 5 | chốt 5 (h = 0) | 11 (cả hai) |

Hàng thứ hai cần được nói rõ, vì A\* không phải lúc nào cũng chốt ít đỉnh hơn. Khi
nguồn và đích ở hai góc đối diện, mọi đỉnh đều nằm trên một đường đơn điệu nên `f` bằng
nhau ở khắp nơi và A\* không cắt được đỉnh nào. Báo cáo vì vậy chỉ phát biểu khẳng định
có điều kiện: *"trên lưới, với cặp đỉnh `00 → 04`, A\* chốt ít hơn Dijkstra 6 đỉnh"*,
không phải "trên mọi đồ thị". Lý do hình học là với chi phí mỗi cạnh bằng nhau và
heuristic Euclid, `f(n) = g(n) + h(n)` bằng đúng chi phí đường tối ưu với mọi đỉnh nằm
trên đường đơn điệu từ nguồn tới đích; chỉ những đỉnh đi vòng mới có `f` lớn hơn, và chỉ
chúng bị cắt.

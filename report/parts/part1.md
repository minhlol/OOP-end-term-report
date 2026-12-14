# Phần I — Phân tích và xây dựng lớp

> Ứng với mục **"Phân tích & Code (2 điểm)"** của bảng chấm, tương ứng các dòng 1–4.
> Báo cáo: *GraphLab — trực quan hoá thuật toán tìm đường và luồng trên đồ thị*.
> Nhóm 69 — Đinh Thế Minh (202418942), Đoàn Việt Hùng (202418910).

## I.1. Bài toán và phạm vi

Dijkstra, A\* và Ford–Fulkerson là ba thuật toán có vòng lặp trạng thái phức tạp nhất
trong chương trình đại học: mỗi bước chúng thay đổi nhãn, chốt đỉnh hoặc đẩy luồng,
và chính chuỗi thay đổi đó mới là thứ cần hiểu — không phải kết quả cuối.

Đề tài đặt ra một bài toán hẹp hơn bài toán "cài đặt thuật toán": **làm cho từng bước
của ba thuật toán trở thành một đối tượng quan sát được, tua lui được và phát lại
được**, trên cùng một đồ thị đã nạp.

Ba câu hỏi thiết kế mà bài toán này buộc phải trả lời:

1. Trạng thái trung gian của thuật toán được lưu thế nào để vừa hoàn tác được vừa
   giải thích được vì sao trạng thái đổi?
2. Làm sao để đổi thuật toán, đổi cách bố trí mà không sửa giao diện?
3. Làm sao để ba thuật toán dùng chung một mô hình đồ thị, trong khi chỉ Ford–Fulkerson
   cần sức chứa và chỉ A\* cần toạ độ?

### Trong phạm vi

| Hạng mục | Phạm vi |
|---|---|
| Thuật toán | Dijkstra, A\* (heuristic 0 và Euclid), Ford–Fulkerson (DFS) |
| Định dạng dữ liệu | CSV và JSON, **cả đọc và ghi** cho cả hai |
| Giao diện | Ứng dụng desktop Avalonia, một người dùng, chạy trên Windows |
| Tương tác | Tua từng bước, tua tới vị trí bất kỳ, phát lại tự động |
| Bố trí | Vòng tròn (radial), phân tầng (layered), theo lực (force); thêm lưới (grid) ở phần mở rộng |

### Ngoài phạm vi (và lý do)

| Loại trừ | Lý do |
|---|---|
| Cơ sở dữ liệu | Không có nhu cầu lưu trữ lâu dài; tệp là đủ và kiểm thử được |
| Đa người dùng, mạng | Bài toán không có tranh chấp tài nguyên |
| Đồ thị động (thêm/xoá đỉnh khi đang chạy) | Sẽ đổi bản chất timeline: bước phải mô tả cả thay đổi cấu trúc |
| Bellman–Ford, Dijkstra có ràng buộc | Ngoài ba thuật toán của đề tài |
| Trực quan hoá song song hai thuật toán | Hướng phát triển, mục V.6 |

## I.2. Tác nhân và sơ đồ use case

### Tác nhân

Hệ thống có **đúng hai tác nhân**. Cố ý không thêm tác nhân thứ ba: một tác nhân phải
có mục tiêu hoặc quyền khác biệt, và bài toán một người dùng không tạo ra quyền nào
như vậy. "Bộ máy thuật toán" hay "cơ sở dữ liệu" là thành phần **bên trong** hệ thống,
không phải tác nhân.

| Tác nhân | Vai trò | Quyền trên use case |
|---|---|---|
| **Người dùng** | Tác nhân chính; điều khiển ứng dụng | UC1–UC8 |
| **Hệ thống tệp** | Tác nhân phụ; cung cấp và nhận tệp | UC1, UC2, UC8 |

### Tám use case

| Mã | Tên | Mục tiêu người dùng | Phụ trách |
|---|---|---|---|
| UC1 | Mở đồ thị từ tệp | Đưa một đồ thị vào để làm việc | Minh |
| UC2 | Lưu đồ thị ra tệp | Giữ lại đồ thị đang mở | Minh |
| UC3 | Chọn thuật toán và tham số | Chọn cách chạy và điểm đầu/cuối | Hùng |
| UC4 | Chạy thuật toán, xem kết quả | Thấy đường đi hoặc luồng cực đại | Hùng |
| UC5 | Tua từng bước | Hiểu từng bước thuật toán làm gì | Minh |
| UC6 | Phát lại tự động | Xem lại toàn bộ quá trình mà không bấm tay | Hùng |
| UC7 | Đổi kiểu bố trí | Nhìn đồ thị theo cách dễ đọc hơn | Hùng |
| UC8 | Xuất kết quả | Đưa kết quả ra ngoài để dùng tiếp | Minh |

**Sơ đồ use case không dùng `<<include>>` hay `<<extend>>`.** Lý do: cả tám use case là
tám **mục tiêu người dùng độc lập** — UC6 không "bao gồm" UC5 (phát lại tự động không
phải người dùng bấm từng bước), và UC8 không "mở rộng" UC4 (xuất kết quả xảy ra **sau
khi** UC4 kết thúc, không nằm trong luồng của UC4). Những phụ thuộc nội bộ có thật giữa
các use case được thể hiện bằng sơ đồ tuần tự ở Phần II, là nơi đúng để vẽ chúng.
Vẽ một mũi tên `<<include>>` chỉ vì giáo trình có dạy ký pháp đó là thêm một khẳng định
sai vào mô hình.

![Hình H1 — sơ đồ use case: tám oval độc lập, hai tác nhân](../figures/usecase.png){height=17cm}

*Nguồn `diagrams/usecase.puml`, sinh bằng PlantUML.*

## I.3. Đặc tả tám use case

Mỗi use case đặc tả theo 11 trường. Trường **Điểm vào code** là cặp `Lớp.Phương thức`
tồn tại thật trong mã nguồn; cổng 1 của `scripts/check_evidence.py` kiểm tự động rằng
tên đó là **thành viên thật bên trong thân lớp**, không chỉ là một chuỗi xuất hiện
trong tệp.

### UC1 — Mở đồ thị từ tệp

| Trường | Nội dung |
|---|---|
| **Mã** | UC1 |
| **Tên** | Mở đồ thị từ tệp |
| **Tác nhân** | Người dùng (chính), Hệ thống tệp (phụ) |
| **Mục tiêu** | Đồ thị trong tệp trở thành đồ thị đang làm việc |
| **Tiền điều kiện** | Ứng dụng đang chạy |
| **Luồng chính** | 1. Người dùng chọn *Tệp → Mở đồ thị…*<br>2. Hệ thống hiện hộp chọn tệp, lọc `*.csv` và `*.json`<br>3. Người dùng chọn tệp<br>4. Hệ thống chọn repository theo phần mở rộng<br>5. Repository phân tích toàn bộ tệp<br>6. GraphService gán đồ thị mới và tính lại bố trí<br>7. Giao diện hiện đồ thị, chọn mặc định nguồn là đỉnh đầu, đích là đỉnh cuối |
| **Luồng ngoại lệ** | 4a. Tệp không tồn tại → `GraphFormatException`<br>5a. Dòng sai cú pháp → gom **mọi** lỗi kèm số dòng, ném `ValidationException` một lần<br>5b. Trọng số âm, id trùng → `ValidationException` (BR1–BR4)<br>**Trong mọi nhánh lỗi, đồ thị đang mở giữ nguyên (BR9)** |
| **Hậu điều kiện** | Đồ thị mới là đồ thị hiện tại, timeline rỗng, hoặc đồ thị cũ không đổi nếu lỗi |
| **Điểm vào code** | `GraphService.Load`, `GraphViewModel.SetGraph`, `MainWindow.OnOpen` |
| **BR liên quan** | BR1, BR2, BR3, BR4, BR8, BR9 |
| **Ca kiểm thử** | `Load_SampleSmallWeighted_HasExpectedShape`, `BR08_MalformedWeightReportsLineNumber`, `BR09_FailedLoadKeepsPreviousGraphIntact` |

### UC2 — Lưu đồ thị ra tệp

| Trường | Nội dung |
|---|---|
| **Mã** | UC2 |
| **Tên** | Lưu đồ thị ra tệp |
| **Tác nhân** | Người dùng (chính), Hệ thống tệp (phụ) |
| **Mục tiêu** | Đồ thị đang mở được ghi ra tệp để dùng lại |
| **Tiền điều kiện** | Có đồ thị đang mở (có thể rỗng) |
| **Luồng chính** | 1. Người dùng chọn *Tệp → Lưu đồ thị…*<br>2. Hệ thống hiện hộp lưu, mặc định `graph.csv`<br>3. Người dùng chọn tên tệp<br>4. Hệ thống chọn repository theo phần mở rộng đã chọn<br>5. Repository ghi đỉnh (kèm toạ độ) rồi ghi cạnh (kèm sức chứa nếu là `FlowEdge`)<br>6. Giao diện báo tên tệp đã lưu |
| **Luồng ngoại lệ** | 5a. Không có quyền ghi → lỗi hệ điều hành được bắt, hiện thông điệp<br>5b. Đường dẫn cha không tồn tại → tạo thư mục cha |
| **Hậu điều kiện** | Tệp tồn tại và đọc lại được (BR11) |
| **Điểm vào code** | `GraphService.Save`, `CsvGraphRepository.Save`, `JsonGraphRepository.Save` |
| **BR liên quan** | BR11 |
| **Ca kiểm thử** | `BR11_CsvRoundTripPreservesGraph`, `BR11_JsonRoundTripPreservesGraph`, `BR11_CsvToJsonThenBack_PreservesGraph` |

### UC3 — Chọn thuật toán và tham số

| Trường | Nội dung |
|---|---|
| **Mã** | UC3 |
| **Tên** | Chọn thuật toán và tham số |
| **Tác nhân** | Người dùng |
| **Mục tiêu** | Xác định sẽ chạy thuật toán nào, từ đâu tới đâu |
| **Tiền điều kiện** | Đã nạp đồ thị có ≥1 đỉnh |
| **Luồng chính** | 1. Hệ thống hiện danh sách thuật toán, heuristic, đỉnh nguồn, đỉnh đích, kiểu bố trí<br>2. Người dùng chọn thuật toán<br>3. Hệ thống ghi nhớ lựa chọn vào ViewModel<br>4. Nếu là A\*, người dùng chọn thêm heuristic |
| **Luồng ngoại lệ** | 2a. Id thuật toán không có trong factory → `ArgumentException`<br>2b. Heuristic không có → rơi về `ZeroHeuristic` (tường minh, không im lặng) |
| **Hậu điều kiện** | ViewModel giữ bộ tham số hợp lệ về hình thức; kiểm ngữ nghĩa ở UC4 |
| **Điểm vào code** | `AlgorithmFactory.Create`, `HeuristicFactory.Create`, `GraphViewModel.SelectedAlgorithmId` |
| **BR liên quan** | — (kiểm dữ liệu thuộc UC4) |
| **Ca kiểm thử** | `Factory_CreatesEverySupportedAlgorithm`, `Factory_IsCaseInsensitive`, `Factory_UnknownIdThrows` |

### UC4 — Chạy thuật toán, xem kết quả

| Trường | Nội dung |
|---|---|
| **Mã** | UC4 |
| **Tên** | Chạy thuật toán, xem kết quả |
| **Tác nhân** | Người dùng |
| **Mục tiêu** | Thấy đường đi ngắn nhất (hoặc luồng cực đại) và chuỗi bước dẫn tới nó |
| **Tiền điều kiện** | Đã nạp đồ thị; đã chọn thuật toán, nguồn, đích |
| **Luồng chính** | 1. Người dùng bấm **Chạy**<br>2. ViewModel xoá timeline cũ<br>3. Factory tạo thuật toán theo id<br>4. `AlgorithmParameters.ValidateFor` kiểm nguồn/đích<br>5. Thuật toán chạy; mỗi thay đổi trạng thái ghi thành một `IGraphStep` qua `StepRecorder`<br>6. Thuật toán trả về `AlgorithmRun` (lớp con theo họ thuật toán)<br>7. Panel kết quả nhận snapshot cuối qua `IStepObserver`<br>8. Timeline tua về bước 0 để người dùng bấm tiếp |
| **Luồng ngoại lệ** | 4a. Đỉnh nguồn/đích không tồn tại → `ValidationException` BR6<br>4b. Luồng cực đại trên đồ thị vô hướng → BR5<br>4c. Luồng cực đại với nguồn = đích → BR6<br>5a. A\* + Euclid trên hình học không nhất quán → BR7, **không ghi bước nào**<br>5b. Không có đường đi → `GraphPath.Empty`, panel báo "không có đường" |
| **Hậu điều kiện** | Timeline chứa các bước của lần chạy; kết quả hiển thị; đồ thị **không bị sửa** |
| **Điểm vào code** | `GraphViewModel.Run`, `IGraphAlgorithm.Solve`, `AlgorithmParameters.ValidateFor` |
| **BR liên quan** | BR5, BR6, BR7, BR10 |
| **Ca kiểm thử** | `Dijkstra_FindsExpectedCostOnSmallWeighted`, `AStar_MatchesDijkstraOnConsistentGrid`, `FordFulkerson_ComputesMaxFlow23OnClrsNetwork`, `BR07_EuclideanHeuristicRejectsInconsistentGeometry` |

### UC5 — Tua từng bước

| Trường | Nội dung |
|---|---|
| **Mã** | UC5 |
| **Tên** | Tua từng bước |
| **Tác nhân** | Người dùng |
| **Mục tiêu** | Đi tới/lui từng bước và hiểu trạng thái tại mỗi bước |
| **Tiền điều kiện** | Timeline có ≥1 bước |
| **Luồng chính** | 1. Người dùng bấm **Bước sau** (hoặc **Bước trước**, hoặc kéo thanh tua)<br>2. `StepRecorder` gọi `Apply()` của bước kế tiếp hoặc `Undo()` của bước hiện tại<br>3. Recorder phát `TimelineSnapshot` mới<br>4. Canvas và panel kết quả tự vẽ lại |
| **Luồng ngoại lệ** | 1a. Đang ở bước 0 mà bấm lùi → không làm gì, trả `false`<br>1b. Đang ở bước cuối mà bấm tới → không làm gì<br>2a. Một bước bị áp lên trạng thái không khớp → `FlowStateStep` ném BR10 và **không sửa cung nào** |
| **Hậu điều kiện** | Trạng thái hiển thị đúng bằng trạng thái sau bước đang đứng |
| **Điểm vào code** | `StepRecorder.StepForward`, `StepRecorder.StepBack`, `StepRecorder.SeekTo` |
| **BR liên quan** | BR10 |
| **Ca kiểm thử** | `BR10_VertexStep_UndoRestoresPreviousState`, `SeekTo_ReplaysAndRewinds`, `BR10_FlowStep_UndoRestoresResidualCapacity` |

### UC6 — Phát lại tự động

| Trường | Nội dung |
|---|---|
| **Mã** | UC6 |
| **Tên** | Phát lại tự động |
| **Tác nhân** | Người dùng |
| **Mục tiêu** | Xem lại toàn bộ quá trình mà không phải bấm tay |
| **Tiền điều kiện** | Timeline có ≥1 bước |
| **Luồng chính** | 1. Người dùng bấm **Phát**<br>2. ViewModel đặt `IsPlaying`, nếu đang ở cuối thì tua về 0<br>3. `PlaybackController` bắt đầu đồng hồ 350 ms<br>4. Mỗi nhịp gọi `GraphViewModel.Advance` → tiến một bước<br>5. Hết bước → đồng hồ dừng, `IsPlaying = false` |
| **Luồng ngoại lệ** | 4a. Người dùng bấm **Phát** lần nữa giữa chừng → dừng<br>4b. Người dùng tua tay giữa chừng → đồng hồ vẫn chạy tới bước cuối, nhưng trạng thái luôn khớp con trỏ |
| **Hậu điều kiện** | Con trỏ ở bước cuối; trạng thái hiển thị khớp |
| **Điểm vào code** | `GraphViewModel.Advance`, `PlaybackController.Start`, `GraphViewModel.TogglePlay` |
| **BR liên quan** | BR10 (mỗi nhịp là một lần Undo/Apply hợp lệ) |
| **Ca kiểm thử** | `BR10_HighlightPathStep_UndoRestoresPreviousPath`, `Observer_ReceivesSnapshotOnEveryChange` |

### UC7 — Đổi kiểu bố trí

| Trường | Nội dung |
|---|---|
| **Mã** | UC7 |
| **Tên** | Đổi kiểu bố trí |
| **Tác nhân** | Người dùng |
| **Mục tiêu** | Nhìn đồ thị theo cách dễ đọc hơn với bài toán đang làm |
| **Tiền điều kiện** | Đã nạp đồ thị |
| **Luồng chính** | 1. Người dùng chọn kiểu bố trí khác<br>2. ViewModel gọi `LayoutFactory.Create(id).Compute(graph)`<br>3. Canvas vẽ lại với `LayoutResult` mới<br>4. **Kết quả thuật toán và timeline không đổi** |
| **Luồng ngoại lệ** | 1a. Id không có → rơi về `RadialLayout`<br>2a. Đồ thị không liên thông → mỗi thành phần được xếp thành một dải riêng, không đỉnh nào bị bỏ |
| **Hậu điều kiện** | Mọi đỉnh có vị trí, không trùng nhau, nằm trong biên [0,1]² |
| **Điểm vào code** | `LayoutFactory.Create`, `ILayoutStrategy.Compute`, `GraphViewModel.ApplyLayout` |
| **BR liên quan** | — (nhưng là điều kiện để BR7 có nghĩa: toạ độ thuật toán tách khỏi toạ độ hiển thị) |
| **Ca kiểm thử** | `EveryVertexReceivesADistinctPositionInsideBounds`, `LayoutIsDeterministicBetweenRuns`, `DisconnectedGraphStillPlacesEveryVertex`, `ChoosingALayoutDoesNotChangeTheAlgorithmResult` |

### UC8 — Xuất kết quả

| Trường | Nội dung |
|---|---|
| **Mã** | UC8 |
| **Tên** | Xuất kết quả |
| **Tác nhân** | Người dùng (chính), Hệ thống tệp (phụ) |
| **Mục tiêu** | Đưa đường đi/luồng ra ngoài để dùng tiếp (báo cáo, script) |
| **Tiền điều kiện** | Đã chạy xong một thuật toán |
| **Luồng chính** | 1. Người dùng đọc kết quả ở panel (đường đi, chi phí, số bước, min-cut)<br>2. Với đồ thị, người dùng *Lưu* ra CSV/JSON (UC2)<br>3. Chế độ dòng lệnh `--render` ghi ảnh trạng thái ra PNG để đưa vào báo cáo |
| **Luồng ngoại lệ** | 1a. Chưa chạy → panel hiện "—"<br>3a. Không tìm thấy tệp dữ liệu → chương trình dùng đồ thị mẫu nhỏ |
| **Hậu điều kiện** | Kết quả tồn tại ở dạng đọc được bên ngoài chương trình |
| **Điểm vào code** | `MainWindow.OnSave`, `GraphService.Save`, nhánh dòng lệnh trong `Program` |
| **BR liên quan** | BR11 |
| **Ca kiểm thử** | `Save_SelectsRepositoryByExtension`, `BR11_CsvToJsonThenBack_PreservesGraph` |

## I.4. Mười lăm lớp thực thể

Tiêu chí "lớp thực thể" đã dùng: **khái niệm của miền bài toán, có ngữ nghĩa nghiệp vụ
hoặc có vòng đời, và được dùng bởi ít nhất một quy tắc nghiệp vụ hoặc một kết quả**.
Các kiểu không có vòng đời và không mang hành vi nghiệp vụ (ví dụ `TimelineSnapshot`,
`AlgorithmKind`) xếp vào nhóm **kiểu hỗ trợ**, không tính vào 15.

Ba con số trong báo cáo được đọc tách biệt: **15 lớp thực thể** (ba bảng dưới), **5 kiểu
hỗ trợ** (bảng cuối mục này) — tức 20 kiểu miền — và **68 kiểu** mà sơ đồ lớp H3 vẽ, gồm
cả giao diện, thuật toán, bố trí, lưu trữ, service, ViewModel, control và hình học vẽ.
Con số 68 là số kiểu của **cài đặt**, không phải số lớp thực thể, và không được dùng để
trả lời dòng 2 của bảng chấm.

Năm lớp dễ bị coi là "không phải thực thể" — `GraphEdge`, `AlgorithmParameters`,
`AlgorithmRun`, `GraphPath`, `DistanceLabel` — được giải thích ở đoạn "Vì sao đây là thực
thể" dưới mỗi bảng; cột Quan hệ trả lời trực tiếp vì sao chúng có tư cách thực thể.

### Nhóm cấu trúc đồ thị (5 lớp)

| # | Lớp | Vai trò | Thuộc tính chính | Quan hệ |
|---|---|---|---|---|
| 1 | `Graph` | Chứa đỉnh và cạnh; giữ bất biến cấu trúc | `Name`, `IsDirected`, `Vertices`, `Edges`, `VertexCount`, `EdgeCount` | Hợp thành `Vertex`, `WeightedEdge` |
| 2 | `Vertex` | Một đỉnh: định danh, nhãn, toạ độ thuật toán | `Id`, `Label`, `AlgorithmicX`, `AlgorithmicY`, `HasAlgorithmicCoordinates` | — |
| 3 | `GraphEdge` | **Lớp cơ sở**: chỉ định danh và hai đầu mút | `Id`, `From`, `To` | Cha của 4, 5 |
| 4 | `WeightedEdge` | Cạnh có trọng số — loại Dijkstra/A\* duyệt | `Weight` | `: GraphEdge` |
| 5 | `FlowEdge` | Cạnh có sức chứa — loại Ford–Fulkerson yêu cầu | `Capacity` | `: WeightedEdge` |

**Ý nghĩa thuộc tính.**

- `Graph.IsDirected` quyết định `Neighbours` trả một hay hai chiều, và là tiền điều kiện
  của BR5. Không suy ra được từ dữ liệu cạnh, nên phải lưu tường minh.
- `Vertex.AlgorithmicX/Y` là toạ độ **của bài toán**, bất biến sau khi nạp, chỉ dùng cho
  heuristic Euclid. Toạ độ hiển thị nằm ở `LayoutResult`. Tách hai hệ là điều kiện để
  đổi bố trí không đổi chi phí A\* (xem BR7 và UC7).
- `GraphEdge`/`WeightedEdge`/`FlowEdge` là ba mức mà mỗi mức thêm đúng một thứ:
  định danh → trọng số → sức chứa. `GraphEdge` không thừa: nó là kiểu mà tầng hiển thị
  dùng (`EdgeStateStep`) vì tô sáng một cạnh không cần biết trọng số.

### Nhóm tham số và kết quả (5 lớp)

| # | Lớp | Vai trò | Thuộc tính chính | Quan hệ |
|---|---|---|---|---|
| 6 | `AlgorithmParameters` | Bộ tham số của một lần chạy + kiểm BR6 | `SourceId`, `TargetId`, `HeuristicId` | Phụ thuộc `Vertex` (qua id) |
| 7 | `AlgorithmRun` | **Lớp cơ sở** kết quả: tham số + số bước | `Parameters`, `StepCount`, `Summary` | Cha của 8, 9 |
| 8 | `ShortestPathRun` | Kết quả tìm đường | `Path`, `SettledCount`, `ExpandedCount` | `: AlgorithmRun`, hợp thành `GraphPath` |
| 9 | `MaxFlowRun` | Kết quả luồng cực đại | `MaxFlow`, `Augmentations`, `Cut` | `: AlgorithmRun`, hợp thành 14, 15 |
| 10 | `GraphPath` | Đường đi: dãy đỉnh + tổng chi phí | `Vertices`, `TotalCost`, `IsEmpty` | Kết tập `Vertex` |

**Vì sao đây là thực thể, không phải DTO:**

- `AlgorithmParameters` **có hành vi nghiệp vụ**: `ValidateFor` cài BR6 và BR5 — nó là
  nơi duy nhất quyết định "bộ tham số này có hợp lệ cho thuật toán này không". Một DTO
  không ném ngoại lệ.
- `AlgorithmRun` và hai lớp con **có vòng đời và đa hình**: nơi nhận chỉ cần kiểu cơ sở
  là hiển thị được mọi kết quả (`Summary` là thuộc tính trừu tượng). Đây là chỗ thể
  hiện nguyên lý thay thế được ở tầng kết quả (mục IV.2).
- `GraphPath` **có bất biến**: tổng chi phí phải khớp dãy đỉnh, và `Empty` là phần tử
  trung tính của phép "không có đường". Nó là khái niệm của miền, không phải túi dữ liệu.

### Nhóm thuật toán và luồng (5 lớp)

| # | Lớp | Vai trò | Thuộc tính chính | Quan hệ |
|---|---|---|---|---|
| 11 | `DistanceLabel` | Nhãn của một đỉnh trong lúc tìm kiếm | `G`, `F`, `Predecessor`, `IsSettled`, `IsReached` | Tham chiếu `Vertex` |
| 12 | `ResidualNetwork` | Mạng thặng dư dựng cho một lần chạy | `Graph`, `Arcs` | Hợp thành `ResidualArc`, phụ thuộc `FlowEdge` |
| 13 | `ResidualArc` | Một cung xuôi hoặc ngược | `Id`, `From`, `To`, `IsReverse`, `ResidualCapacity`, `Twin` | Tham chiếu `ResidualArc` (cung đối) |
| 14 | `Augmentation` | Một đường tăng luồng | `VertexIds`, `Amount`, `TotalAfter` | — |
| 15 | `MinimumCut` | Lát cắt cực tiểu | `SourceSide`, `SinkSide`, `Capacity` | — |

**Vì sao đây là thực thể:**

- `DistanceLabel` **có vòng đời rõ ràng**: sinh khi bắt đầu tìm kiếm, biến đổi liên tục
  (`G` giảm khi tìm được đường tốt hơn), bị "chốt" một lần, rồi bị bỏ. Thuật toán không
  thể chạy nếu thiếu nó, và nó **không** thuộc đồ thị đã nạp — đây chính là ranh giới
  giữa "trạng thái thực thi" (đối tượng của một lần chạy) và "trạng thái trực quan"
  (`VisualizationState`, do `StepRecorder` sở hữu — mục III.2).
- `ResidualNetwork` **có bất biến do hàm dựng thiết lập** (`From` kiểm BR5) và vòng đời
  gắn với một lần chạy. Nó không phải ảnh chụp của đồ thị: nó có số cung gấp đôi và
  mang đại lượng (sức chứa dư) mà đồ thị gốc không có.
- `ResidualArc` là **đơn vị mà `FlowStateStep` hoàn tác** — không có nó thì không có
  hoàn tác luồng. `Twin` mã hoá quan hệ xuôi↔ngược của cùng một cạnh gốc.
- `Augmentation` và `MinimumCut` là **kết quả nghiệp vụ có ngữ nghĩa riêng**: một
  `Augmentation` không phải "ba con số", nó là một bước quyết định của thuật toán; một
  `MinimumCut` là câu trả lời cho định lý max-flow min-cut, và hệ thống có ca kiểm thử
  khẳng định `Capacity == MaxFlow`.

### Năm kiểu hỗ trợ (không tính vào 15)

| Kiểu | Vì sao không phải thực thể |
|---|---|
| `ValidationIssue` | Chi tiết lỗi của một lần đọc tệp; không có vòng đời, không tham gia quy tắc nào |
| `VertexVisualState` | Ảnh chụp hiển thị của một đỉnh tại một thời điểm |
| `EdgeVisualState` | Ảnh chụp hiển thị của một cạnh |
| `TimelineSnapshot` | Kiểu truyền dữ liệu bất biến giữa recorder và observer |
| `AlgorithmKind` | Enum ba giá trị, chỉ dùng để kiểm tham số (BR6) và chọn cài đặt |

`LayoutResult` không nằm trong năm kiểu này: theo sơ đồ lớp H3 nó thuộc gói **Layout**
(mục II.2), tức là một trong 48 kiểu cài đặt còn lại.

Tổng: **15 lớp thực thể + 5 kiểu hỗ trợ = 20 kiểu miền**. Báo cáo **không** gọi con số
20 là "20 lớp thực thể"; 48 kiểu còn lại của cài đặt (giao diện, thuật toán, bố trí,
repository, service, ViewModel, control và hình học vẽ) được vẽ đủ trong sơ đồ lớp ở
Phần II và bàn về tiêu chí giữ lớp ở mục II.2.

## I.5. Mười hai quy tắc nghiệp vụ

Mỗi quy tắc có **một chỗ cài đặt xác định** và **một ca kiểm thử** mang mã của nó
(cổng 2 của `check_evidence.py` kiểm tự động điều này).

Nguyên tắc đặt chỗ kiểm: **hàm dựng chỉ giữ bất biến cục bộ; quy tắc phụ thuộc ngữ
cảnh nằm ở nơi có đủ ngữ cảnh.**

| Mã | Phát biểu | Nơi cài | Ngoại lệ | Ca kiểm thử |
|---|---|---|---|---|
| **BR1** | Đồ thị phải có ≥1 đỉnh; id đỉnh duy nhất | `Graph.AddVertex`, `Graph.Validate` | `ValidationException` | `BR01_DuplicateVertexIdIsRejected`, `BR01_EmptyGraphFailsValidation` |
| **BR2** | Id cạnh duy nhất; hai đầu mút phải **thuộc** đồ thị (so sánh tham chiếu) | `Graph.AddEdge` | `ValidationException` | `BR02_DuplicateEdgeIdIsRejected`, `BR02_EdgeWithForeignVertexOfSameIdIsRejected` |
| **BR3** | Trọng số phải **hữu hạn**; âm, 0 và số thập phân đều hợp lệ | `WeightedEdge` (hàm dựng) | `ValidationException` | `BR03_NonFiniteWeightIsRejected`, `Weight_KeepsSignAndPrecision` |
| **BR4** | Sức chứa hữu hạn và ≥ 0 | `FlowEdge` (hàm dựng) | `ValidationException` | `BR04_InvalidCapacityIsRejected` |
| **BR5** | Luồng cực đại cần đồ thị có hướng và **mọi** cạnh là `FlowEdge` | `ResidualNetwork.EnsureFlowCapable` (một vị từ, gọi từ hai nơi) | `ValidationException` | `BR05_UndirectedGraphIsRejected`, `BR05_EdgeWithoutCapacityIsRejected` |
| **BR6** | Nguồn và đích phải tồn tại; luồng cực đại cần nguồn ≠ đích | `AlgorithmParameters.ValidateFor` | `ValidationException` | `BR06_UnknownSourceIsRejected`, `BR06_MaxFlowRequiresDistinctEndpoints` |
| **BR7** | A\* + Euclid chỉ hợp lệ khi `w(u,v) ≥ d(u,v)` với mọi cạnh | `EuclideanHeuristic.ValidateFor` | `ValidationException`, **không ghi bước nào** | `BR07_EuclideanHeuristicRejectsInconsistentGeometry`, `BR07_RejectionHappensBeforeAnyStepIsRecorded` |
| **BR8** | Tệp sai phải sinh lỗi có cấu trúc kèm **số dòng** | `CsvGraphRepository.Load`, `JsonGraphRepository.Load` | `ValidationException` mang `ValidationIssue[]` | `BR08_MalformedWeightReportsLineNumber` |
| **BR9** | Nạp lỗi **không** được thay đồ thị đang mở | `GraphService.Load` | — (đồ thị cũ giữ nguyên) | `BR09_FailedLoadKeepsPreviousGraphIntact` |
| **BR10** | `Undo` khôi phục đúng trạng thái ngay trước bước đó | `IGraphStep` (5 lớp cài), `StepRecorder` | `ValidationException` nếu trạng thái không khớp | `BR10_VertexStep_UndoRestoresPreviousState`, `BR10_FlowStep_UndoRestoresResidualCapacity` |
| **BR11** | Lưu rồi nạp lại phải giữ nguyên định danh và dữ liệu thuật toán | cả hai repository | — | `BR11_CsvRoundTripPreservesGraph`, `BR11_JsonRoundTripPreservesGraph` |
| **BR12** | Dijkstra và A\* yêu cầu trọng số không âm; cạnh âm phải bị từ chối trước khi ghi bước nào | `ShortestPathAlgorithmBase.EnsureNonNegativeWeights` | `ValidationException` mang danh sách cạnh âm | `BR12_DijkstraRejectsNegativeWeights` |

### Bốn quy tắc cần giải thích thêm

**BR3 và BR12 — bất biến của cạnh không phải bất biến của thuật toán.** Ban đầu nhóm để
`WeightedEdge` từ chối trọng số âm. Khi bộ dữ liệu mẫu và renderer cần vẽ đồ thị có trọng
số âm, quy tắc đó trở thành sai chỗ: **cạnh âm là dữ liệu hợp lệ**, chỉ có Dijkstra và A\*
là không xử lý được (cả hai chốt đỉnh vĩnh viễn nên chỉ đúng khi trọng số không âm). Vì
vậy BR3 thu về đúng phạm vi của nó — "trọng số phải hữu hạn" — còn điều kiện không âm
chuyển thành BR12, do chính thuật toán kiểm (`ShortestPathAlgorithmBase.EnsureNonNegativeWeights`)
và ném thông điệp chỉ đích danh cạnh vi phạm. Đây là ví dụ của nguyên tắc: **bất biến nên
nằm ở lớp sở hữu đủ ngữ cảnh**, và ngữ cảnh "thuật toán nào" chỉ có ở lớp thuật toán.

**BR5 — một vị từ, hai biên.** Quy tắc này được kiểm ở hai nơi: `AlgorithmParameters.ValidateFor`
(báo sớm, thông điệp thân thiện với người dùng) và `ResidualNetwork.From` (biên tin cậy
cấu trúc — nếu ai đó gọi thẳng `From`, hàm dựng vẫn không cho qua). Hai nơi **gọi cùng
một hàm** `ResidualNetwork.EnsureFlowCapable`, nên chúng không thể lệch nhau về hành vi.
Lý do không kiểm duy nhất một nơi: kiểm sớm cho thông điệp tốt, kiểm ở hàm dựng cho bất
biến của kiểu.

**BR7 — từ chối, không thay thế.** Hình học không thoả thì `EuclideanHeuristic.ValidateFor`
ném ngoại lệ **trước khi** thuật toán ghi bước đầu tiên. Nhóm cố ý **không** tự động rơi
về `ZeroHeuristic`: nếu làm vậy, một lần chạy được gắn nhãn "A\* + Euclid" lại thực chất
chạy bằng `h = 0`, và kết luận "A\* cốt ít đỉnh hơn Dijkstra" sẽ thành sai mà không ai
biết. Muốn dùng `h = 0` thì người dùng chọn tường minh, và khi đó báo cáo không được
nói A\* cắt được đỉnh. Ca kiểm thử `BR07_RejectionHappensBeforeAnyStepIsRecorded` khẳng
định `recorder.Count == 0` sau khi bị từ chối.

**BR2 — so sánh tham chiếu, không so sánh id.** `Graph.AddEdge` kiểm
`ReferenceEquals(from, edge.From)` chứ không so `Id`. Cạnh phải trỏ tới **chính đối
tượng `Vertex` mà đồ thị đang sở hữu**, không phải một đối tượng khác tình cờ có cùng
id. Lý do: `Neighbours` và `DistanceLabel.Predecessor` dựa vào định danh đối tượng, nên
một cạnh trỏ tới đỉnh "ngoài" sẽ làm đồ thị không còn là một cấu trúc kín. Ca kiểm thử
`BR02_EdgeWithForeignVertexOfSameIdIsRejected` dựng đúng tình huống này.

## I.6. Ranh giới giao diện và nghiệp vụ

Ranh giới được **kiểm bằng máy**, không bằng lời khai: cổng 5 của
`scripts/check_evidence.py` đọc mọi tệp `.cs` trong `GraphLab.Core` và báo lỗi nếu thấy
`Avalonia`, `GraphLab.App` hoặc `CommunityToolkit.Mvvm`. Kết quả hiện tại: **0 vi phạm**.

| Tầng | Thư mục | Biết gì | **Không** biết gì |
|---|---|---|---|
| Trình bày | `GraphLab.App` | Avalonia, ViewModel, control | Không chứa thuật toán hay quy tắc nghiệp vụ |
| Nghiệp vụ | `GraphLab.Core` | Đồ thị, thuật toán, bước, lưu trữ | **Không** biết giao diện nào đang vẽ mình |

Chiều gọi lệnh khi chạy một lần Dijkstra:

```
MainWindow.OnRun
  → GraphViewModel.Run                     (tầng trình bày giữ trạng thái UI)
    → AlgorithmFactory.Create              (chọn cài đặt theo id)
      → DijkstraAlgorithm.Solve            (nghiệp vụ; không biết ViewModel tồn tại)
        → StepRecorder.Record              (mỗi bước đi qua một cửa duy nhất)
          → IStepObserver.OnTimelineChanged
            → GraphViewModel / ResultViewModel   (hai observer độc lập)
              → GraphCanvas.Render         (chỉ đọc snapshot và vẽ)
```

Không có mũi tên nào từ `Core` quay lại `App`. Đây là điều kiện để
`GraphLab.Tests` kiểm được toàn bộ logic mà không dựng giao diện: **112 ca kiểm thử chạy
mà không khởi tạo Avalonia**.

Hệ quả thực dụng của ranh giới này: chế độ dòng lệnh `--render` gọi đúng
`GraphViewModel.Run` rồi vẽ canvas ra PNG — không có đường tắt riêng cho báo cáo, nên
ảnh trong báo cáo là ảnh của chính chương trình.

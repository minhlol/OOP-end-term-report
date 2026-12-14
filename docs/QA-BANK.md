# Ngân hàng câu hỏi vấn đáp — GraphLab, nhóm 69

40 câu, chia đúng theo rubric dòng 20 (*"cả 2 thành viên hiểu rõ thiết kế và code của nhau"*):

| Phần | Người trả lời | Câu | Nội dung |
|---|---|---|---|
| A | **Minh** | Q01–Q12 | mô-đun của Minh: Model, Command/Step, Observer, Persistence, Service |
| A | **Minh** | Q13–Q20 | mô-đun của Hùng: thuật toán, heuristic, layout, MVVM |
| B | **Hùng** | Q21–Q32 | mô-đun của Hùng |
| B | **Hùng** | Q33–Q40 | mô-đun của Minh |

**Cách dùng.** Không học thuộc lòng câu chữ. Mỗi câu phải trả lời được theo ba bước:
(1) một câu trả lời trực tiếp; (2) mở đúng tệp và chỉ đúng dòng; (3) nêu **phương án đã
loại** và lý do. Người chấm hỏi "vì sao" nhiều hơn "là gì".

> Quy ước: khi câu trả lời nói "phải", nó phải khớp với mã nguồn thật. Nếu mã đổi mà
> câu trả lời chưa đổi, câu trả lời là sai — cập nhật tệp này cùng commit.

---

## Phần A — Minh trả lời

### Q01 — Vì sao `Graph.Edges` chứa `WeightedEdge` mà không phải `GraphEdge`?
**Trả lời.** Vì dự án chỉ nạp đồ thị có trọng số — mọi cạnh đọc từ CSV/JSON đều có cột
weight, nên kiểu chính xác nhất của tập cạnh là `WeightedEdge`. Giữ kiểu rộng hơn sẽ buộc
Dijkstra/A\* phải kiểm tra và ép kiểu ở mọi vòng lặp, tức là đẩy một bất biến đã biết
xuống thời gian chạy. `GraphEdge` vẫn có chỗ dùng thật: các bước hiển thị chỉ cần định danh
và hai đầu mút, không cần trọng số, nên `EdgeStateStep` giữ `GraphEdge`.
**Mở:** `src/GraphLab.Core/Model/Graph.cs`
**Tham chiếu:** `Graph.Edges`, `EdgeStateStep`, Bảng B2 (Phần I.4)

### Q02 — Ba mức `GraphEdge → WeightedEdge → FlowEdge` chứng minh nguyên lý thay thế thế nào?
**Trả lời.** `FlowEdge` là `WeightedEdge` hợp lệ ở mọi nơi `WeightedEdge` được yêu cầu:
nó không siết tiền điều kiện (capacity ≥ 0 chỉ thêm ràng buộc lúc khởi tạo, không đổi
`Weight`) và không ném ngoại lệ mới trong các thành viên kế thừa. Vì vậy một `Graph` chứa
`FlowEdge` chạy được Dijkstra mà không cần nhánh `if`. Điều **không** làm được là chạy
Ford–Fulkerson trên `Graph` chỉ có `WeightedEdge` — và đó là lý do `ResidualNetwork.From`
tồn tại.
**Mở:** `src/GraphLab.Core/Model/`
**Tham chiếu:** `WeightedEdge`, `FlowEdge`, test LSP trong `tests/.../EdgeHierarchyTests.cs`

### Q03 — Vì sao `Vertex` có hai hệ toạ độ?
**Trả lời.** Một hệ là toạ độ **thuật toán** (`AlgorithmicX/Y`, bất biến sau khi nạp) dùng
cho heuristic Euclid của A\*; hệ kia là toạ độ **hiển thị**, nằm trong `LayoutResult`, do
`ILayoutStrategy` sinh ra. Tách ra để đổi cách bố trí không làm đổi chi phí đường đi —
nếu heuristic đọc toạ độ màn hình thì bấm "đổi layout" sẽ đổi cả kết quả A\*, một lỗi
rất khó phát hiện.
**Mở:** `src/GraphLab.Core/Model/Vertex.cs`
**Tham chiếu:** `Vertex.AlgorithmicX`, `LayoutResult`, BR7

### Q04 — `ResidualNetwork.From` kiểm tra gì, và vì sao không để Ford–Fulkerson tự kiểm?
**Trả lời.** Nó kiểm hai điều: đồ thị có hướng, và **mọi** cạnh là `FlowEdge`. Đặt phép
kiểm ở hàm dựng thay vì trong vòng lặp thuật toán vì như vậy bất biến được thiết lập đúng
một lần, và kiểu trả về (`ResidualNetwork`) tự nói lên rằng dữ liệu đã hợp lệ — thuật toán
không còn phải giả định gì. Nếu để trong thuật toán, mỗi lần sửa vòng lặp là một lần có
thể làm rơi phép kiểm.
**Mở:** `src/GraphLab.Core/Algorithms/ResidualNetwork.cs`
**Tham chiếu:** `ResidualNetwork.From`, BR5

### Q05 — Vì sao mỗi `IGraphStep` phải lưu trạng thái **trước và sau**?
**Trả lời.** Vì `Undo()` phải khôi phục đúng trạng thái trước đó, không phải "trạng thái
ngược lại" — với `FlowStateStep`, hoàn tác một lần đẩy luồng không phải là trừ đi lượng
vừa đẩy nếu đã có nhiều đường tăng luồng chồng lên nhau. Lưu cả hai phía cũng cho phép
kiểm bất biến `Undo(Apply(s)) == s` và `Apply(Undo(s')) == s'` bằng so sánh trạng thái,
thay vì tin vào số học.
**Mở:** `src/GraphLab.Core/Steps/FlowStateStep.cs`
**Tham chiếu:** BR10, test hợp đồng `StepContractTests`

### Q06 — `StepRecorder` giữ gì, và ai được phép đổi con trỏ?
**Trả lời.** Nó giữ danh sách bước đã áp dụng và con trỏ vị trí hiện tại; chỉ nó được đổi
con trỏ. `Apply` chỉ hợp lệ khi trạng thái hiện tại khớp "trước", `Undo` chỉ hợp lệ khi
khớp "sau" — nhờ vậy một bước không bị áp dụng hai lần trong cùng một lượt tiến. Bản thân
thuật toán không biết gì về timeline: nó chỉ phát ra bước qua recorder.
**Mở:** `src/GraphLab.Core/Steps/StepRecorder.cs`
**Tham chiếu:** `StepRecorder.Apply`, `StepRecorder.Undo`, `StepRecorder.Seek`

### Q07 — Vì sao không dùng `event` của C# cho Observer?
**Trả lời.** `event` là một cách cài Observer hoàn toàn hợp lệ; nhóm không chọn nó, chứ
không nói nó sai hay nguy hiểm. `IStepObserver` được chọn vì hợp đồng **tường minh**: một
phương thức `OnTimelineChanged` nhận `TimelineSnapshot` bất biến, đăng ký/huỷ đăng ký qua
`Subscribe`/`Unsubscribe`, một participant có tên trong sơ đồ lớp để rubric dòng 10 đối
chiếu, và một danh sách kiểm được bằng test ("cả hai observer đều được thông báo"). Giá
phải trả là thêm giao diện và mã đăng ký.
**Mở:** `src/GraphLab.Core/Steps/IStepObserver.cs`
**Tham chiếu:** `StepRecorder.Subscribe`, Bảng B5

### Q08 — Vì sao `OnTimelineChanged` nhận `TimelineSnapshot` bất biến?
**Trả lời.** Để observer không thể sửa trạng thái của nguồn — nếu truyền thẳng danh sách
bước hoặc trạng thái hiển thị, một view lỡ tay sẽ làm hỏng timeline của mọi view khác.
Snapshot cũng làm hàm thông báo trở thành hàm thuần theo dữ liệu vào, nên test không cần
UI và không phụ thuộc thứ tự đăng ký.
**Mở:** `src/GraphLab.Core/Steps/TimelineSnapshot.cs`
**Tham chiếu:** `IStepObserver.OnTimelineChanged`

### Q09 — Rò rỉ observer khi đóng cửa sổ thì xử lý thế nào?
**Trả lời.** `StepRecorder` giữ danh sách tham chiếu mạnh, nên ViewModel bị bỏ mà không
`Unsubscribe` sẽ sống mãi cùng recorder. Vì vậy ViewModel gọi `Unsubscribe(this)` khi
được giải phóng, và recorder duyệt trên **bản sao** danh sách khi thông báo để một
observer tự huỷ đăng ký giữa lúc đang thông báo không làm hỏng vòng lặp.
**Mở:** `src/GraphLab.Core/Steps/StepRecorder.cs`
**Tham chiếu:** `StepRecorder.Notify`

### Q10 — BR9 "nạp lỗi không được thay đồ thị hiện tại" cài ở đâu?
**Trả lời.** Ở `GraphService.Load`: đọc và dựng đồ thị mới vào biến cục bộ trước, chỉ gán
vào trạng thái hiện tại khi toàn bộ tệp đã phân tích xong. Nếu repository ném
`ValidationException`, service bắt, trả lỗi cho UI, và đồ thị đang mở vẫn nguyên. Đây là
lý do phải có test riêng: hành vi "không đổi gì khi lỗi" không nhìn thấy được nếu chỉ test
đường thành công.
**Mở:** `src/GraphLab.Core/Services/GraphService.cs`
**Tham chiếu:** BR9, test `GraphServiceTests.LoadFailureKeepsCurrentGraph_BR09`

### Q11 — `IGraphRepository` gộp `Load` và `Save`; sao không tách hai giao diện?
**Trả lời.** Vì hai thao tác dùng chung đúng một khái niệm: định dạng tệp. Tách ra sẽ cho
phép tồn tại lớp chỉ đọc được CSV mà không ghi được, một tổ hợp không có nghĩa trong dự án
này và sẽ đẻ thêm hai giao diện để vẽ trong sơ đồ lớp mà không thêm thông tin. Gộp lại thì
"đổi định dạng" là đổi một cài đặt, và vòng round-trip trở thành một test duy nhất.
Về vị trí: giao diện khai trong `Core/Persistence`, `GraphService` ở tầng Application phụ
thuộc giao diện đó — chiều phụ thuộc là **Application → Persistence → Domain**, không có
chiều ngược lại.
**Mở:** `src/GraphLab.Core/Persistence/IGraphRepository.cs`
**Tham chiếu:** `CsvGraphRepository`, `JsonGraphRepository`, BR11, bảng tầng ở II.1

### Q12 — Vì sao `TimelineSnapshot` không nằm trong 15 lớp thực thể?
**Trả lời.** Vì nó là kiểu **truyền dữ liệu** giữa recorder và view, không phải khái niệm
miền có vòng đời: nó được tạo mỗi lần thông báo và bị bỏ ngay. Báo cáo xếp nó vào nhóm
"kiểu hỗ trợ" cùng `ValidationIssue`, `VertexVisualState`, `LayoutResult` — 15 lớp lõi cộng
4 kiểu hỗ trợ là 19 kiểu, và con số 19 **không** được trình bày như 19 lớp thực thể.
**Mở:** `report/parts/part1.md` (mục I.4)
**Tham chiếu:** Bảng B2

### Q13 — Dijkstra dùng `PriorityQueue` thế nào? "Lazy deletion" là gì?
**Trả lời.** `PriorityQueue<TElement,TPriority>` không có giảm khoá, nên khi tìm được
đường tốt hơn ta **đẩy thêm** một mục mới với khoá nhỏ hơn, và khi lấy ra thì bỏ qua mục
nếu khoá của nó lớn hơn nhãn hiện tại của đỉnh. Nhờ vậy không cần cài đặt heap riêng, độ
phức tạp vẫn `O((V+E) log E)`, và tính đúng không phụ thuộc vào việc cập nhật tại chỗ.
**Mở:** `src/GraphLab.Core/Algorithms/DijkstraAlgorithm.cs`
**Tham chiếu:** `DijkstraAlgorithm.Solve`

### Q14 — Vì sao bỏ `PriorityEntry`?
**Trả lời.** Vì kiểu phần tử của `PriorityQueue` có thể là bộ `(đỉnh, khoảng cách, số thứ
tự)`, không cần lớp riêng. Thêm một lớp chỉ để bọc một tuple là đúng loại abstraction
trang trí mà nhóm đã tự cấm. Cái mất duy nhất là một cái tên trong sơ đồ lớp — và sơ đồ
vẫn vượt 16 lớp nhờ các lớp bước, thuật toán, repository, service, ViewModel. Danh sách 15
lớp lõi cố định nằm ở Bảng B2 (Phần I.4); `PriorityEntry` **không** có trong danh sách đó,
và không có lớp nào được thêm vào để bù.
**Mở:** `src/GraphLab.Core/Algorithms/DijkstraAlgorithm.cs`
**Tham chiếu:** Quyết định Q16/Q19, Bảng B2

### Q15 — A\* khác Dijkstra ở đâu **trong code**?
**Trả lời.** Ba điểm: khoá ưu tiên là `f = g + h` thay vì `g`; có thêm `IHeuristic` được
tiêm vào constructor (Strategy); và có bước kiểm tra điều kiện heuristic trước khi chạy.
Vòng lặp, cách chốt đỉnh và cách dựng đường đi thì giống — đó là lý do hai lớp có thể
chia sẻ cấu trúc mà không cần kế thừa chung.
**Mở:** `src/GraphLab.Core/Algorithms/AStarAlgorithm.cs`
**Tham chiếu:** `AStarAlgorithm.Solve`, `IHeuristic`

### Q16 — Vì sao `w(u,v) ≥ d_Euclid(u,v)` là đủ để heuristic nhất quán?
**Trả lời.** Nhất quán cần `h(u) ≤ w(u,v) + h(v)`, tức `h(u) − h(v) ≤ w(u,v)`. Với `h` là
khoảng cách Euclid, bất đẳng thức tam giác cho `|h(u) − h(v)| ≤ d_E(u,v)`, nên chỉ cần
`w(u,v) ≥ d_E(u,v)` là điều kiện trên luôn đúng. Nhất quán mạnh hơn admissible: nó bảo đảm
A\* không phải mở lại đỉnh đã chốt, nên chi phí tìm được là tối ưu.
**Mở:** `src/GraphLab.Core/Algorithms/EuclideanHeuristic.cs`
**Tham chiếu:** BR7, `grid-consistent.csv`

### Q17 — Vì sao cần cả `grid-inconsistent.csv`?
**Trả lời.** Để chứng minh BR7 chạy thật, không chỉ tồn tại trong báo cáo. Bộ dữ liệu này
cố tình đặt trọng số nhỏ hơn khoảng cách hình học; `EuclideanHeuristic.ValidateFor` phải
từ chối và hệ thống rơi về `ZeroHeuristic`. Nếu thiếu nó, người chấm chỉ thấy nhánh đúng
và không có bằng chứng rằng phép kiểm từng được thực thi.
**Mở:** `data/graphs/grid-inconsistent.csv`
**Tham chiếu:** BR7, test `AStarHeuristicTests.EuclideanRejectedWhenGeometryInvalid_BR07`

### Q18 — Ford–Fulkerson dùng DFS hay BFS? Khác Edmonds–Karp chỗ nào?
**Trả lời.** Dùng DFS để tìm đường tăng luồng, đúng như tên gọi. Nếu đổi sang BFS thì
cùng một kết quả luồng cực đại nhưng độ phức tạp bị chặn tốt hơn — và khi đó phải gọi
đúng tên là Edmonds–Karp, một biến thể của Ford–Fulkerson. Báo cáo ghi rõ đang cài bản
DFS và nêu hệ quả về độ phức tạp, thay vì gọi lẫn lộn hai tên.
**Mở:** `src/GraphLab.Core/Algorithms/FordFulkersonAlgorithm.cs`
**Tham chiếu:** `FordFulkersonAlgorithm.FindAugmentingPath`

### Q19 — Vì sao `ILayoutStrategy` cần đúng hai cài đặt?
**Trả lời.** Vì một cài đặt duy nhất không chứng minh được gì: nó chỉ là một lớp bình
thường. Hai cài đặt (`RadialLayout`, `LayeredLayout`) với cùng giao diện mới chứng minh
được rằng nơi gọi thực sự không biết lớp cụ thể, và đó cũng là điều kiện để phép thử
"thêm layout mới không sửa chỗ khác" có nghĩa.
**Mở:** `src/GraphLab.Core/Layout/`
**Tham chiếu:** UC7, nhánh demo `demo/grid-layout`

### Q20 — ViewModel giữ gì và **không** giữ gì?
**Trả lời.** Giữ trạng thái giao diện: thuật toán đang chọn, tham số, layout, vị trí con
trỏ timeline, đang phát hay tạm dừng, và các `ICommand` cho nút bấm. Không giữ danh sách
bước, không chạy thuật toán, không đọc/ghi tệp — ba việc đó thuộc Core/service. Ranh giới
này là điều kiện để `GraphLab.Tests` kiểm được logic mà không cần dựng UI.
**Mở:** `src/GraphLab.App/ViewModels/GraphViewModel.cs`
**Tham chiếu:** `IStepObserver`, Hình H4

---

## Phần B — Hùng trả lời

### Q21 — Vì sao Dijkstra từ chối trọng số âm?
**Trả lời.** Vì thuật toán dựa trên giả thiết "đỉnh chốt đầu tiên là tối ưu"; với cạnh âm,
một đường đi vòng có thể rẻ hơn đường đã chốt, nên kết quả sai chứ không chỉ chậm. Nhóm
kiểm ở đầu vào (`AlgorithmParameters`/kiểm tra đồ thị) và ném ngoại lệ có thông điệp rõ,
thay vì trả một kết quả sai mà người dùng không biết.
**Mở:** `src/GraphLab.Core/Algorithms/DijkstraAlgorithm.cs`
**Tham chiếu:** BR3, `DijkstraTests.RejectsNegativeWeight`

### Q22 — Làm sao bảo đảm thứ tự chốt đỉnh là tất định?
**Trả lời.** Khoá ưu tiên là bộ `(f, g, id)` — thêm id đỉnh làm thành phần phá thế hoà, nên
hai đỉnh cùng `f` luôn được xử lý theo cùng một thứ tự. Cần điều này vì hai lý do: kết quả
test ổn định, và so sánh "A\* chốt ít đỉnh hơn Dijkstra" chỉ có nghĩa khi cả hai dùng cùng
chính sách phá thế hoà.
**Mở:** `src/GraphLab.Core/Algorithms/`
**Tham chiếu:** `grid-consistent.csv`, Bảng kết quả so sánh

### Q23 — A\* với `ZeroHeuristic` có khác Dijkstra không?
**Trả lời.** Về lý thuyết là cùng một thuật toán: `f = g + 0 = g`. Trên thực tế vẫn khác
một chút ở thứ tự phá thế hoà và ở chi phí gọi hàm heuristic, nên nhóm **không** tuyên bố
"hai cái giống hệt"; nhóm nói "A\* với heuristic bằng 0 suy biến thành Dijkstra". Đây cũng
là lý do phải dùng `grid-consistent.csv` nếu muốn chứng minh A\* cắt được đỉnh.
**Mở:** `src/GraphLab.Core/Algorithms/ZeroHeuristic.cs`
**Tham chiếu:** Hình so sánh số đỉnh chốt

### Q24 — `ResidualNetwork` biểu diễn cạnh ngược thế nào?
**Trả lời.** Mỗi cạnh gốc sinh hai `ResidualArc`: một xuôi mang sức chứa dư
`capacity − flow`, một ngược mang `flow`. Đẩy `x` đơn vị trên cung xuôi thì trừ `x` ở xuôi
và cộng `x` ở ngược — nhờ vậy "huỷ luồng" chỉ là đẩy trên cung ngược, không cần thao tác
đặc biệt nào trong thuật toán.
**Mở:** `src/GraphLab.Core/Model/ResidualNetwork.cs`
**Tham chiếu:** `ResidualArc`, `Augmentation`

### Q25 — Min-cut tính từ đâu sau khi Ford–Fulkerson kết thúc?
**Trả lời.** Từ mạng thặng dư cuối cùng: BFS/DFS từ nguồn trên các cung còn sức chứa dư
dương, tập đỉnh tới được là phía nguồn, phần còn lại là phía đích; các cạnh gốc đi từ
phía nguồn sang phía đích chính là lát cắt. Sức chứa lát cắt bằng luồng cực đại — đó là
định lý max-flow min-cut, và nhóm kiểm cả hai vế trong cùng một test.
**Mở:** `src/GraphLab.Core/Algorithms/FordFulkersonAlgorithm.cs`
**Tham chiếu:** `MinimumCut`, `flow-directed.json`

### Q26 — Vì sao Ford–Fulkerson bắt buộc đồ thị có hướng?
**Trả lời.** Vì luồng trên cạnh vô hướng không có nghĩa xác định: hai chiều dùng chung một
sức chứa, và mạng thặng dư sẽ sinh cặp cung ngược chiều nhau trên cùng một cạnh, khiến
"đẩy luồng" và "huỷ luồng" không còn phân biệt được. Nhóm kiểm điều này ở
`ResidualNetwork.From` và báo lỗi rõ thay vì tự ý nhân đôi cạnh.
**Mở:** `src/GraphLab.Core/Model/ResidualNetwork.cs`
**Tham chiếu:** BR5

### Q27 — `AlgorithmFactory` giải quyết gì? Thêm thuật toán mới sửa ở đâu?
**Trả lời.** Nó ánh xạ id (`"dijkstra"`, `"astar"`, `"ford-fulkerson"`) sang lớp cài đặt, để
UI và ViewModel không phải `new` lớp cụ thể và không phải `switch`. Thêm thuật toán mới =
thêm một lớp cài `IGraphAlgorithm` + một dòng đăng ký; không sửa service, ViewModel hay test
cũ. Đó chính là phép đo cho rubric dòng 12.
**Mở:** `src/GraphLab.Core/Algorithms/AlgorithmFactory.cs`
**Tham chiếu:** UC3, `AlgorithmFactoryTests`

### Q28 — `GraphCanvas` vẽ gì và **không** làm gì?
**Trả lời.** Nó override `Render(DrawingContext)` và chỉ đọc trạng thái hiển thị
(`VertexVisualState`, `LayoutResult`) để vẽ đỉnh, cạnh, nhãn. Nó không chạy thuật toán,
không sửa đồ thị, không giữ timeline — nhờ vậy có thể thay cách vẽ mà không đụng nghiệp vụ,
và ngược lại.
**Mở:** `src/GraphLab.App/Controls/GraphCanvas.cs`
**Tham chiếu:** `Control.Render`, Hình H4

### Q29 — `LayoutResult` chuẩn hoá toạ độ để làm gì?
**Trả lời.** Chiến lược bố trí trả toạ độ trong một khung chuẩn (ví dụ `[0,1]²`), còn
canvas nhân với kích thước thật. Nhờ vậy cùng một layout dùng được ở mọi cỡ cửa sổ, test
kiểm được "mọi đỉnh nằm trong biên" mà không cần dựng UI, và đổi kích thước cửa sổ không
làm layout chạy lại.
**Mở:** `src/GraphLab.Core/Layout/LayoutResult.cs`
**Tham chiếu:** `RadialLayout`, `LayeredLayout`

### Q30 — Hai layout khác nhau thế nào? Đồ thị không liên thông thì sao?
**Trả lời.** `RadialLayout` đặt đỉnh trên vòng tròn theo thứ tự id tất định;
`LayeredLayout` xếp theo mức BFS từ đỉnh nguồn (hoặc từ đỉnh đầu tiên nếu không có nguồn).
Với đồ thị không liên thông, duyệt thành phần liên thông theo thứ tự id rồi xếp từng thành
phần thành một dải riêng — không đỉnh nào bị bỏ lại mà không có toạ độ, và kết quả vẫn tất
định giữa hai lần chạy.
**Mở:** `src/GraphLab.Core/Layout/`
**Tham chiếu:** test `LayoutTests`, UC7

### Q31 — Vì sao đổi layout không được đổi chi phí đường đi?
**Trả lời.** Vì layout chỉ là cách nhìn. Nếu heuristic đọc toạ độ hiển thị thì đổi layout
sẽ đổi giá trị `h`, đổi thứ tự chốt đỉnh, và có thể đổi cả đường đi mà chi phí tối ưu
không đổi — người dùng sẽ thấy "đổi cách vẽ mà kết quả khác". Tách `AlgorithmicX/Y` khỏi
`LayoutResult` là cách loại bỏ hẳn lớp lỗi này.
**Mở:** `src/GraphLab.Core/Model/Vertex.cs`
**Tham chiếu:** BR7, Q03

### Q32 — `TimelineSnapshot` đến canvas bằng đường nào?
**Trả lời.** `StepRecorder` gọi `IStepObserver.OnTimelineChanged(snapshot)`; `GraphViewModel`
nhận, cập nhật thuộc tính quan sát được; canvas bind/đọc lại trạng thái và `InvalidateVisual()`.
Không có đường tắt nào từ recorder thẳng tới control — đó là điều giữ cho Core không biết
Avalonia tồn tại.
**Mở:** `src/GraphLab.App/ViewModels/GraphViewModel.cs`
**Tham chiếu:** `IStepObserver`, check 5 của `scripts/check_evidence.py`

### Q33 — Vì sao dùng Command thay vì lưu ảnh trạng thái ở mỗi bước?
**Trả lời.** Ảnh trạng thái cho tua `O(1)` nhưng tốn bộ nhớ `O(số bước × kích thước ảnh)` và
không giải thích được **vì sao** trạng thái đổi. Command lưu đúng phần chênh lệch, nên bộ
nhớ nhỏ, và mỗi bước tự mô tả hành động của nó — timeline vừa là dữ liệu vừa là lời giải
thích, đúng thứ cần cho một ứng dụng trực quan hóa. Về chi phí: hoàn tác **một bước** là
`O(|Δ|)` (chỉ chạm đúng ô bước đó đổi); tua qua `k` bước là `O(k·|Δ|)`, và vẫn không phải
chạy lại thuật toán.
**Mở:** `src/GraphLab.Core/Steps/`
**Tham chiếu:** Bảng B5, BR10

### Q34 — `StepRecorder` hoàn tác một `FlowStateStep` thế nào?
**Trả lời.** Bước đó lưu sức chứa dư **trước** và **sau** của đúng những `ResidualArc` bị
đẩy luồng. `Undo` ghi lại bộ giá trị "trước"; `Apply` ghi bộ "sau". Không có phép trừ nào
được suy ra lúc hoàn tác, nên sai số kiểu "hoàn tác hai lần thì trôi" không xảy ra.
**Mở:** `src/GraphLab.Core/Steps/FlowStateStep.cs`
**Tham chiếu:** Q05, test hợp đồng bước

### Q35 — Vì sao năm lớp bước mà không phải ba?
**Trả lời.** Ba lớp không nói được điều gì khác nhau về dữ liệu cần khôi phục: đổi màu đỉnh,
đổi sức chứa dư, đổi nhãn số, đổi đường tô sáng là bốn loại trạng thái khác nhau, gộp lại
thì mỗi bước phải mang hợp của mọi trường và `Undo` phải rẽ nhánh theo loại — đúng thứ mà
Command sinh ra để loại bỏ. Năm lớp là mức nhỏ nhất mà mỗi lớp chỉ có một lý do để đổi.
**Mở:** `src/GraphLab.Core/Steps/`
**Tham chiếu:** `VertexStateStep`, `EdgeStateStep`, `MetricUpdateStep`, `FlowStateStep`,
`HighlightPathStep`

### Q36 — Repository chọn cài đặt theo phần mở rộng ở đâu?
**Trả lời.** Ở một điểm duy nhất trong tầng service: nhìn phần mở rộng của đường dẫn, trả
`CsvGraphRepository` hoặc `JsonGraphRepository`. Không rải `if` trong UI hay trong ViewModel,
và không để repository tự nhận ra định dạng — vì như vậy "thêm định dạng" sẽ phải sửa từng
repository thay vì thêm một lớp.
**Mở:** `src/GraphLab.Core/Services/GraphService.cs`
**Tham chiếu:** `IGraphRepository`, BR11

### Q37 — Lỗi CSV báo số dòng bằng cách nào?
**Trả lời.** Bộ phân tích đếm dòng khi đọc; khi một dòng sai (thiếu cột, trọng số không
phải số, id trùng) nó tạo `ValidationIssue` gắn số dòng và ném `ValidationException` mang
theo danh sách issue. UI hiển thị nguyên văn thông điệp, nên người dùng sửa được ngay thay
vì đoán. Đây là BR8, và test kiểm đúng số dòng chứ không chỉ kiểm "có ném ngoại lệ".
**Mở:** `src/GraphLab.Core/Persistence/CsvGraphRepository.cs`
**Tham chiếu:** BR8, `malformed.csv`

### Q38 — Vì sao `IStepObserver` là giao diện chứ không phải `event`?
**Trả lời.** Cùng lý do ở Q07: hợp đồng tường minh và kiểm soát đăng ký. Giao diện cho
phép kiểm bằng test mà không cần UI, cho sơ đồ lớp một participant có tên, và buộc người
viết nghĩ tới đăng ký/huỷ đăng ký. `event` vẫn đúng về kỹ thuật, nhưng quan hệ
subject–observer khi đó không hiện thành một kiểu trong sơ đồ lớp và việc đăng ký không
nằm sau một lớp gọi được trong test.
**Mở:** `src/GraphLab.Core/Steps/IStepObserver.cs`
**Tham chiếu:** Q07, Q09

### Q39 — Vì sao `Graph` không generic (`Graph<TEdge>`)?
**Trả lời.** Vì tham số kiểu sẽ lan ra mọi hợp đồng: `IGraphAlgorithm<TEdge>`,
`IGraphRepository<TEdge>`, service, ViewModel, và mọi test — trong khi chỉ có đúng hai loại
cạnh. Đổi lại ta được type-safety ở một chỗ duy nhất là `ResidualNetwork.From`, nơi phép
kiểm "mọi cạnh là `FlowEdge`" vốn dĩ phải chạy lúc thực thi. Non-generic + một phép kiểm
tường minh rẻ hơn nhiều so với generic xuyên suốt.
**Mở:** `src/GraphLab.Core/Model/Graph.cs`
**Tham chiếu:** Q01, BR5

### Q40 — Tổng hợp "vì sao **không**": Facade, CLI, heap tự viết.
**Trả lời.** **Facade:** dự án chỉ có một điểm vào (`GraphService` + `AlgorithmService`), nên
thêm lớp che không che được gì — nó chỉ thêm một tầng gọi. **CLI:** không cần để chứng minh
Core độc lập UI, vì điều đó kiểm được bằng csproj và bằng test không tham chiếu Avalonia;
thêm CLI là thêm một executable, một bộ tham số dòng lệnh và một bề mặt lỗi. **Heap tự
viết:** `PriorityQueue` của BCL đã đúng và đã được kiểm; tự viết là đổi một rủi ro đã biết
lấy một rủi ro mới, trong khi rubric không thưởng cho việc cài lại cấu trúc dữ liệu. Cả ba
đều là quyết định *có chủ ý*, không phải thiếu sót — và báo cáo phải nói đúng như vậy.
**Mở:** `report/parts/part3.md` (mục III.1)
**Tham chiếu:** Quyết định Q10, Q12, Q16

---

## Bảng tra nhanh: câu hỏi khó nhất và nơi trả lời

| Chủ đề dễ bị hỏi | Câu | Tệp phải mở được trong 5 giây |
|---|---|---|
| Vì sao Command, không phải ảnh trạng thái | Q33 | `Steps/StepRecorder.cs` |
| Vì sao lưu cả trước và sau | Q05, Q34 | `Steps/FlowStateStep.cs` |
| Điều kiện heuristic | Q16, Q17 | `Algorithms/EuclideanHeuristic.cs` |
| Vì sao không generic | Q39 | `Model/Graph.cs` |
| Ranh giới UI/Core | Q28, Q32 | `Controls/GraphCanvas.cs` + check 5 |
| Ba quyết định "không làm" | Q40 | `report/parts/part3.md` |
| BR nào chứng minh bằng test nào | Q10, Q17, Q37 | `tests/` + `.trx` |

## Lịch luyện

- **Ngày 7:** mỗi người trả lời 20 câu của mình **thành tiếng**, bấm giờ 60 giây/câu.
  Câu nào quá 90 giây → viết lại câu trả lời, không học thêm.
- **Ngày 8:** đổi vai — Minh trả lời Q21–Q40, Hùng trả lời Q01–Q20. Đây là bài kiểm thật
  của rubric dòng 20.
- Câu trả lời sai so với mã nguồn là lỗi **của tệp này**, không phải của người trả lời:
  sửa tệp cùng lúc với mã.

Số liệu dưới đây **chép từ `.trx`**, không đếm `[Fact]` trong mã nguồn. Tệp sinh bằng:

```powershell
dotnet test tests\GraphLab.Tests --logger "trx;LogFileName=team69.trx"
```

## C.1. Tổng hợp

| Chỉ số | Giá trị |
|---|---|
| Tổng số ca | **112** |
| Chạy được | 112 |
| Đạt | **112** |
| Thất bại | **0** |
| Bỏ qua | 0 |
| Thời gian | ≈ 150 ms (không khởi tạo Avalonia) |
| Phân chia theo Owner | Minh **65/65**, Hùng **47/47** |

## C.2. Phân bố theo tệp kiểm thử

Số ca là số **lần thực thi**, nên một `[Theory]` có nhiều dòng dữ liệu được tính nhiều ca
(ví dụ `BR03_NonFiniteWeightIsRejected` chạy với `NaN`, `+∞`, `−∞`).

| Tệp | Số ca | Người phụ trách | Nội dung chính |
|---|---:|---|---|
| `Algorithms/DijkstraTests.cs` | 7 | Hùng | chi phí `A→E = 11`, đích không tới được, nguồn = đích, hoàn tác/tua lại, **bỏ mục hàng đợi cũ**, tính tất định, **BR12** (cạnh âm) |
| `Algorithms/AStarTests.cs` | 7 | Hùng | bằng Dijkstra trên lưới nhất quán, **chốt ít đỉnh hơn**, `h = 0` trùng Dijkstra, BR7 (ba ca), BR7 không ghi bước nào |
| `Algorithms/FordFulkersonTests.cs` | 9 | Hùng | luồng 23 trên mạng CLRS, min-cut = luồng, **bảo toàn luồng trên mọi nhãn**, hoàn tác đầy đủ, BR5, BR6, tính đơn điệu của tổng luồng, **sức chứa dư ngược = luồng**, **huỷ luồng khi đẩy trên cung ngược** |
| `Algorithms/AlgorithmFactoryTests.cs` | 4 | Hùng | tạo đủ ba thuật toán, không phân biệt hoa/thường, id lạ ném lỗi, A\* phơi heuristic đang dùng |
| `Layout/LayoutTests.cs` | 11 | Hùng | vị trí phân biệt trong biên, tất định, đồ thị không liên thông, tầng nguồn ở trên, **đổi bố trí không đổi kết quả** — mỗi ca chạy cho cả ba bố trí (`radial`, `layered`, `force`) |
| `Layout/LayoutQualityTests.cs` | 6 | Minh | **số giao cắt** và **độ dài cạnh** của bố trí vòng tròn so với thứ tự id, con nằm dưới đúng đỉnh cha (trọng tâm), bố trí lực kéo đỉnh kề lại gần, factory liệt kê đúng các chiến lược nó tạo được, đồ thị rỗng/một đỉnh |
| `Service/GraphServiceTests.cs` | 4 | Hùng | BR9 (hai ca), thay đồ thị khi nạp thành công, chọn repository theo đuôi tệp |
| `Rendering/RenderingGeometryTests.cs` | 12 | 7 Minh / 5 Hùng | cạnh thẳng cắt đúng biên, **cung song song hai phía**, vòng tự thân phía trên đỉnh, tiếp tuyến luôn là vectơ đơn vị, `Vector2` suy biến không sinh `NaN`, **xếp nhãn tránh chồng lấn** (2 ca), `ViewportTransform` khứ hồi world↔screen, **zoom giữ điểm dưới con trỏ**, chặn zoom, `Fit` chừa lề (2 ca) |
| `Steps/StepRecorderTests.cs` | 10 | Minh | BR10 cho cả năm lớp bước, ghi bước, `SeekTo`, cắt "tương lai" sau khi tua lui, observer, huỷ đăng ký |
| `Model/GraphInvariantsTests.cs` | 6 | Minh | BR1 (hai ca), BR2 (ba ca, gồm cạnh trỏ đỉnh *cùng id nhưng khác đối tượng*), `Neighbours` hai chiều |
| `Model/EdgeHierarchyTests.cs` | 13 | Minh | BR3 (ba dòng dữ liệu: `NaN`, `∞`, `−∞`), **dấu và độ chính xác của trọng số** (năm dòng dữ liệu, gồm số âm), BR4 (bốn dòng), **LSP: `FlowEdge` thay được `WeightedEdge` trong hợp đồng lớp cha** (`AddEdge`, `Neighbours`, `Weight`; `ResidualNetwork.From` vẫn kiểm riêng BR5), lớp cơ sở chỉ mang định danh + hai đầu mút |
| `Model/AlgorithmParametersTests.cs` | 5 | Minh | BR6 (bốn ca), BR5 qua tham số |
| `Model/ResidualNetworkTests.cs` | 3 | Minh | BR5 (hai ca), dựng cung xuôi/ngược có `Twin` |
| `Persistence/CsvRepositoryTests.cs` | 8 | Minh | BR8 (hai ca, kèm số dòng), hình dạng tệp mẫu, BR11 vòng đọc-ghi, **cạnh song song sinh id `A->B#2`**, **mọi tệp mẫu trong `data/graphs/` đều nạp được** (trừ tệp cố tình sai), **mẫu không toạ độ** |
| `Persistence/JsonRepositoryTests.cs` | 3 | Minh | nạp `flow-directed` ra `FlowEdge`, BR11 JSON, BR11 CSV→JSON→CSV |
| `ViewModel/GraphViewModelTests.cs` | 3 | Minh | nạp đồ thị mới thì danh sách đỉnh được báo **trước** nguồn/đích mặc định (thứ tự mà combo box dựa vào), nguồn/đích mặc định là đỉnh đầu/cuối của đồ thị mới, combo ghi `null` về thì ép thành chuỗi rỗng |
| **Tổng** | **112** | 65 Minh / 47 Hùng | |

## C.3. Phủ quy tắc nghiệp vụ

Cổng 2 của `scripts/check_evidence.py` đọc tên phương thức kiểm thử, tìm mã `BRnn`, và
xác nhận **12/12** quy tắc có ít nhất một ca. Bảng dưới đây ghi ca đại diện:

| BR | Phát biểu ngắn | Ca đại diện |
|---|---|---|
| BR1 | Đỉnh phải có id duy nhất; đồ thị rỗng không hợp lệ | `BR01_EmptyGraphFailsValidation`, `BR01_DuplicateVertexIdIsRejected` |
| BR2 | Cạnh có id duy nhất và hai đầu mút **thuộc** đồ thị | `BR02_DuplicateEdgeIdIsRejected`, `BR02_EdgeWithForeignVertexOfSameIdIsRejected` |
| BR3 | Trọng số phải hữu hạn (âm, 0 và thập phân đều hợp lệ) | `BR03_NonFiniteWeightIsRejected` |
| BR4 | Sức chứa hữu hạn, ≥ 0 | `BR04_InvalidCapacityIsRejected` |
| BR5 | Luồng chỉ trên đồ thị có hướng, mọi cạnh có sức chứa | `BR05_UndirectedGraphIsRejected`, `BR05_EdgeWithoutCapacityIsRejected` |
| BR6 | Nguồn/đích tồn tại; luồng cực đại cần nguồn ≠ đích | `BR06_UnknownSourceIsRejected`, `BR06_MaxFlowRequiresDistinctEndpoints` |
| BR7 | Euclid chỉ dùng khi `w(u,v) ≥ d(u,v)` và mọi đỉnh có toạ độ | `BR07_EuclideanHeuristicRejectsInconsistentGeometry` |
| BR8 | Lỗi tệp gom lại kèm số dòng | `BR08_MalformedWeightReportsLineNumber` |
| BR9 | Nạp lỗi không thay đồ thị đang mở | `BR09_FailedLoadKeepsPreviousGraphIntact` |
| BR10 | Mỗi bước hoàn tác đúng trạng thái trước | `BR10_FlowStep_UndoRestoresResidualCapacity` |
| BR11 | Đọc-ghi phải giữ nguyên đồ thị | `BR11_CsvToJsonThenBack_PreservesGraph` |
| BR12 | Dijkstra/A\* từ chối cạnh âm, và không ghi bước nào | `BR12_DijkstraRejectsNegativeWeights` |

## C.4. Đầu ra cổng kiểm minh chứng

Chạy `python scripts/check_evidence.py` tại HEAD (`c0ca388`):

```
[PASS] 1. Điểm vào code của use case là thành viên thật  (93 tham chiếu)
[PASS] 2. BR01–BR12 mỗi quy tắc có ít nhất một ca kiểm thử  (12/12)
[PASS] 3. Số ca kiểm thử và phân chia, lấy từ .trx  (112 ca; 65/47)
[PASS] 4. Sơ đồ lớp khớp mã nguồn  (68 kiểu / 206 thành viên / 90 quan hệ)
[PASS] 5. GraphLab.Core không phụ thuộc Avalonia  (0 vi phạm)
[PASS] 6. Không có đường dẫn tuyệt đối trong src/  (0 vi phạm)
[PASS] 7. Git: ≥10 commit/người, ≥20 tổng  (minhlol=53, Đoàn Việt Hùng=10)
[PASS] 8. Mọi ảnh được tham chiếu đều tồn tại  (14 ảnh)
```

**Tám cổng đạt.** Cổng 7 đạt vì lý do thật, không phải nhờ tên tác giả bị chia: lịch sử đã
được gộp về một tên cho mỗi người (`minhlol`, `Đoàn Việt Hùng`) và Hùng đã có commit thật
thứ 10 (xem Phụ lục E.3). Nhóm không sửa script để cổng xanh và không tạo commit rỗng cho
đủ số; hai thứ đó vẫn là điều kiện của nhóm, kể cả khi lịch sử trước đó có lúc in ra một
dòng `PASS` nhờ tên bị chia đôi (E.3 ghi lại đúng chuyện đó).

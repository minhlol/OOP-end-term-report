Số liệu dưới đây **chép từ `.trx`**, không đếm `[Fact]` trong mã nguồn. Tệp sinh bằng:

```powershell
dotnet test tests\GraphLab.Tests --logger "trx;LogFileName=team69.trx"
```

## C.1. Tổng hợp

| Chỉ số | Giá trị |
|---|---|
| Tổng số ca | **75** |
| Chạy được | 75 |
| Đạt | **75** |
| Thất bại | **0** |
| Bỏ qua | 0 |
| Thời gian | ≈ 80–150 ms (không khởi tạo Avalonia) |
| Phân chia theo Owner | Minh **39/39**, Hùng **36/36** |

## C.2. Phân bố theo tệp kiểm thử

Số ca là số **lần thực thi**, nên một `[Theory]` có bốn dòng dữ liệu được tính bốn ca
(ví dụ `BR03_InvalidWeightIsRejected` chạy với `-1`, `NaN`, `∞`).

| Tệp | Số ca | Người phụ trách | Nội dung chính |
|---|---:|---|---|
| `Algorithms/DijkstraTests.cs` | 6 | Hùng | chi phí `A→E = 11`, đích không tới được, nguồn = đích, hoàn tác/tua lại, **bỏ mục hàng đợi cũ**, tính tất định |
| `Algorithms/AStarTests.cs` | 7 | Hùng | bằng Dijkstra trên lưới nhất quán, **chốt ít đỉnh hơn**, `h = 0` trùng Dijkstra, BR7 (ba ca), BR7 không ghi bước nào |
| `Algorithms/FordFulkersonTests.cs` | 7 | Hùng | luồng 23 trên mạng CLRS, min-cut = luồng, **bảo toàn luồng trên mọi nhãn**, hoàn tác đầy đủ, BR5, BR6, tính đơn điệu của tổng luồng |
| `Algorithms/AlgorithmFactoryTests.cs` | 4 | Hùng | tạo đủ ba thuật toán, không phân biệt hoa/thường, id lạ ném lỗi, A\* phơi heuristic đang dùng |
| `Layout/LayoutTests.cs` | 8 | Hùng | vị trí phân biệt trong biên (2 bố trí), tất định, đồ thị không liên thông, tầng nguồn ở trên, **đổi bố trí không đổi kết quả** |
| `Service/GraphServiceTests.cs` | 4 | Hùng | BR9 (hai ca), thay đồ thị khi nạp thành công, chọn repository theo đuôi tệp |
| `Steps/StepRecorderTests.cs` | 10 | Minh | BR10 cho cả năm lớp bước, ghi bước, `SeekTo`, cắt "tương lai" sau khi tua lui, observer, huỷ đăng ký |
| `Model/GraphInvariantsTests.cs` | 6 | Minh | BR1 (hai ca), BR2 (ba ca, gồm cạnh trỏ đỉnh *cùng id nhưng khác đối tượng*), `Neighbours` hai chiều |
| `Model/EdgeHierarchyTests.cs` | 8 | Minh | BR3 (ba dòng dữ liệu), BR4 (ba dòng), **LSP `FlowEdge` thay được `WeightedEdge`**, lớp cơ sở chỉ mang định danh + hai đầu mút |
| `Model/AlgorithmParametersTests.cs` | 5 | Minh | BR6 (bốn ca), BR5 qua tham số |
| `Model/ResidualNetworkTests.cs` | 3 | Minh | BR5 (hai ca), dựng cung xuôi/ngược có `Twin` |
| `Persistence/CsvRepositoryTests.cs` | 4 | Minh | BR8 (hai ca, kèm số dòng), hình dạng tệp mẫu, BR11 vòng đọc-ghi |
| `Persistence/JsonRepositoryTests.cs` | 3 | Minh | nạp `flow-directed` ra `FlowEdge`, BR11 JSON, BR11 CSV→JSON→CSV |
| **Tổng** | **75** | 39 Minh / 36 Hùng | |

## C.3. Phủ quy tắc nghiệp vụ

Cổng 2 của `scripts/check_evidence.py` đọc tên phương thức kiểm thử, tìm mã `BRnn`, và
xác nhận **11/11** quy tắc có ít nhất một ca. Bảng dưới đây ghi ca đại diện:

| BR | Phát biểu ngắn | Ca đại diện |
|---|---|---|
| BR1 | Đỉnh phải có id duy nhất; đồ thị rỗng không hợp lệ | `BR01_EmptyGraphFailsValidation`, `BR01_DuplicateVertexIdIsRejected` |
| BR2 | Cạnh có id duy nhất và hai đầu mút **thuộc** đồ thị | `BR02_DuplicateEdgeIdIsRejected`, `BR02_EdgeWithForeignVertexOfSameIdIsRejected` |
| BR3 | Trọng số hữu hạn, ≥ 0 | `BR03_InvalidWeightIsRejected` |
| BR4 | Sức chứa hữu hạn, ≥ 0 | `BR04_InvalidCapacityIsRejected` |
| BR5 | Luồng chỉ trên đồ thị có hướng, mọi cạnh có sức chứa | `BR05_UndirectedGraphIsRejected`, `BR05_EdgeWithoutCapacityIsRejected` |
| BR6 | Nguồn/đích tồn tại; luồng cực đại cần nguồn ≠ đích | `BR06_UnknownSourceIsRejected`, `BR06_MaxFlowRequiresDistinctEndpoints` |
| BR7 | Euclid chỉ dùng khi `w(u,v) ≥ d(u,v)` và mọi đỉnh có toạ độ | `BR07_EuclideanHeuristicRejectsInconsistentGeometry` |
| BR8 | Lỗi tệp gom lại kèm số dòng | `BR08_MalformedWeightReportsLineNumber` |
| BR9 | Nạp lỗi không thay đồ thị đang mở | `BR09_FailedLoadKeepsPreviousGraphIntact` |
| BR10 | Mỗi bước hoàn tác đúng trạng thái trước | `BR10_FlowStep_UndoRestoresResidualCapacity` |
| BR11 | Đọc-ghi phải giữ nguyên đồ thị | `BR11_CsvToJsonThenBack_PreservesGraph` |

## C.4. Đầu ra cổng kiểm minh chứng

Chạy `python scripts/check_evidence.py` ngày cuối:

```
[PASS] 1. Điểm vào code của use case là thành viên thật  (82 tham chiếu)
[PASS] 2. BR01–BR11 mỗi quy tắc có ít nhất một ca kiểm thử  (11/11)
[PASS] 3. Số ca kiểm thử và phân chia, lấy từ .trx  (75 ca; 39/36)
[PASS] 4. Sơ đồ lớp khớp mã nguồn  (59 kiểu / 161 thành viên / 77 quan hệ)
[PASS] 5. GraphLab.Core không phụ thuộc Avalonia  (0 vi phạm)
[PASS] 6. Không có đường dẫn tuyệt đối trong src/  (0 vi phạm)
[FAIL] 7. Git: ≥10 commit/người, ≥20 tổng            (xem Phụ lục E)
[PASS] 8. Mọi ảnh được tham chiếu đều tồn tại  (11 ảnh)
```

Bảy cổng đạt và **một cổng chưa đạt**, ghi nguyên trạng. Nhóm không sửa script để cổng
7 xanh, và không đánh dấu dòng 19 của bảng chấm là "đầy đủ" (Phụ lục A).

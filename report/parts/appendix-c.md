Số liệu dưới đây được chép từ `.trx`, không đếm `[Fact]` trong mã nguồn. Tệp được sinh bằng:

```powershell
dotnet test tests\GraphLab.Tests --logger "trx;LogFileName=team69.trx"
```

## B.1. Tổng hợp

| Chỉ số | Giá trị |
|---|---|
| Tổng số ca | **134** |
| Chạy được | 134 |
| Đạt | **134** |
| Thất bại | **0** |
| Bỏ qua | 0 |
| Thời gian | ≈ 150 ms (không khởi tạo Avalonia) |
| Phân chia theo Owner | Minh **79/79**, Hùng **55/55** |

## B.2. Phân bố theo tệp kiểm thử

Số ca là số lần thực thi, nên một `[Theory]` có nhiều dòng dữ liệu được tính nhiều ca
(ví dụ `BR03_NonFiniteWeightIsRejected` chạy với `NaN`, `+∞`, `−∞`).

| Tệp | Số ca | Người phụ trách | Nội dung chính |
|---|---:|---|---|
| `Algorithms/DijkstraTests.cs` | 7 | Hùng | chi phí `A→E = 11`, đích không tới được, nguồn = đích, hoàn tác/tua lại, bỏ mục hàng đợi cũ, tính tất định, BR12 |
| `Algorithms/AStarTests.cs` | 7 | Hùng | bằng Dijkstra trên lưới nhất quán, chốt ít đỉnh hơn, `h = 0` trùng Dijkstra, BR7 (3 ca), BR7 không ghi bước nào |
| `Algorithms/FordFulkersonTests.cs` | 9 | Hùng | luồng 23 trên mạng CLRS, min-cut = luồng, bảo toàn luồng trên mọi nhãn, hoàn tác, BR5, BR6, đơn điệu của tổng luồng, sức chứa dư ngược, huỷ luồng trên cung ngược |
| `Algorithms/AlgorithmFactoryTests.cs` | 4 | Hùng | tạo đủ ba thuật toán, không phân biệt hoa/thường, id lạ ném lỗi, A\* phơi heuristic |
| `Layout/LayoutTests.cs` | 17 | Hùng | vị trí phân biệt trong biên, tất định, không liên thông, tầng nguồn ở trên, đổi bố trí không đổi kết quả — mỗi ca chạy cho cả năm bố trí |
| `Layout/LayoutQualityTests.cs` | 7 | Minh | số giao cắt, độ dài cạnh, con dưới đúng đỉnh cha, bố trí lực kéo đỉnh kề, factory liệt kê đúng, đồ thị rỗng/một đỉnh |
| `Layout/AutoLayoutTests.cs` | 11 | 9 Minh / 2 Hùng | chọn `coordinates` khi có toạ độ, `radial` cho cây, `layered` cho DAG, `force` cho chu trình (vô hướng/có hướng), cạnh song song không phải cây, uỷ quyền đúng bố trí được chọn, bộ chấm điểm chạy trên mọi bộ dữ liệu, lưới giữ vuông |
| `Service/GraphServiceTests.cs` | 4 | Hùng | BR9 (2 ca), thay đồ thị khi nạp thành công, chọn repository theo đuôi tệp |
| `Rendering/RenderingGeometryTests.cs` | 12 | 7 Minh / 5 Hùng | cạnh cắt biên, cung song song, vòng tự thân, tiếp tuyến đơn vị, `Vector2` suy biến, xếp nhãn tránh chồng lấn (2 ca), khứ hồi world↔screen, zoom giữ điểm dưới con trỏ, chặn zoom, `Fit` chừa lề (2 ca) |
| `Steps/StepRecorderTests.cs` | 10 | Minh | BR10 cho cả năm lớp bước, ghi bước, `SeekTo`, cắt "tương lai", observer, huỷ đăng ký |
| `Model/GraphInvariantsTests.cs` | 6 | Minh | BR1 (2 ca), BR2 (3 ca, gồm cạnh trỏ đỉnh cùng id nhưng khác đối tượng), `Neighbours` hai chiều |
| `Model/EdgeHierarchyTests.cs` | 13 | Minh | BR3 (3 dòng), dấu và độ chính xác của trọng số (5 dòng, gồm số âm), BR4 (4 dòng), LSP: `FlowEdge` thay được `WeightedEdge` trong hợp đồng lớp cha (`AddEdge`, `Neighbours`, `Weight`; `ResidualNetwork.From` kiểm riêng BR5), lớp cơ sở chỉ mang định danh + hai đầu mút |
| `Model/AlgorithmParametersTests.cs` | 5 | Minh | BR6 (4 ca), BR5 qua tham số |
| `Model/ResidualNetworkTests.cs` | 3 | Minh | BR5 (2 ca), dựng cung xuôi/ngược có `Twin` |
| `Persistence/CsvRepositoryTests.cs` | 8 | Minh | BR8 (2 ca, kèm số dòng), hình dạng tệp mẫu, BR11 vòng đọc-ghi, cạnh song song sinh id `A->B#2`, mọi tệp mẫu nạp được (trừ tệp cố tình sai), mẫu không toạ độ |
| `Persistence/JsonRepositoryTests.cs` | 3 | Minh | nạp `flow-directed` ra `FlowEdge`, BR11 JSON, BR11 CSV→JSON→CSV |
| `ViewModel/GraphViewModelTests.cs` | 4 | Minh | báo danh sách đỉnh trước nguồn/đích mặc định, nguồn/đích mặc định là đỉnh đầu/cuối, combo ghi `null` về thì ép thành chuỗi rỗng |
| **Tổng** | **134** | 79 Minh / 55 Hùng | |

## B.3. Phủ quy tắc nghiệp vụ

Cổng 2 của `scripts/check_evidence.py` đọc tên phương thức kiểm thử, tìm mã `BRnn` và xác
nhận 12/12 quy tắc có ít nhất một ca. Bảng dưới đây ghi ca đại diện:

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

## B.4. Cách kiểm lại — đầu ra cổng kiểm minh chứng

Toàn bộ con số trong báo cáo lấy từ máy, không chép tay:

```powershell
dotnet test tests\GraphLab.Tests --logger "trx;LogFileName=team69.trx"
python scripts/check_evidence.py --strict
```

Tám cổng của `check_evidence.py`:

| # | Cổng | Kiểm gì |
|---|---|---|
| 1 | Điểm vào use case | Mọi `Lớp.Phương thức` trong bảng đặc tả là **thành viên thật trong thân lớp** |
| 2 | Quy tắc nghiệp vụ | BR01–BR12 mỗi quy tắc có ≥1 ca kiểm thử mang mã |
| 3 | Số ca kiểm thử | Đọc từ `.trx`; mọi ca **thất bại đều chặn**, kể cả không có Owner |
| 4 | Sơ đồ lớp | Kiểu, thành viên và **hai đầu quan hệ** khớp mã |
| 5 | Ranh giới tầng | Core không tham chiếu Avalonia / `GraphLab.App` / `CommunityToolkit.Mvvm` |
| 6 | Đường dẫn | Không có đường dẫn tuyệt đối trong `src/` |
| 7 | Git | ≥20 commit, ≥10 mỗi người |
| 8 | Hình | Mọi ảnh được tham chiếu tồn tại |

**Điều các cổng này không chứng minh**: cổng 1 là kiểm tĩnh, nên một phương thức tồn tại
nhưng ném `NotImplementedException` vẫn đạt; cổng 4 không kiểm ngữ nghĩa quan hệ UML;
cổng 3 không chứng minh các ca kiểm thử có ý nghĩa. Những phần đó được kiểm tay và ghi
lại ở mục V.7 §2.4 (rà 96 quan hệ, sửa 5 chỗ — ghi chép rà tay của nhóm, không có log tự
động) và V.3 (mỗi ca kiểm một giá trị cụ thể).

Chạy `python scripts/check_evidence.py` tại HEAD (`21018f2`):

```
[PASS] 1. Điểm vào code của use case là thành viên thật  (97 tham chiếu)
[PASS] 2. BR01–BR12 mỗi quy tắc có ít nhất một ca kiểm thử  (12/12)
[PASS] 3. Số ca kiểm thử và phân chia, lấy từ .trx  (134 ca; 79/55)
[PASS] 4. Sơ đồ lớp khớp mã nguồn (72 kiểu / 218 thành viên / 96 quan hệ)
[PASS] 5. GraphLab.Core không phụ thuộc Avalonia  (0 vi phạm)
[PASS] 6. Không có đường dẫn tuyệt đối trong src/  (0 vi phạm)
[PASS] 7. Git: ≥10 commit/người, ≥20 tổng (minhlol=66, Đoàn Việt Hùng=10)
[PASS] 8. Mọi ảnh được tham chiếu đều tồn tại  (14 ảnh)
```

**Tám cổng đạt.** Cổng 7 đạt vì lý do thật: lịch sử đã được gộp về một tên cho mỗi người
(`minhlol`, `Đoàn Việt Hùng`) và Hùng đã có commit thật thứ 10 (xem Phụ lục D.3). Nhóm
không sửa script để cổng xanh và không tạo commit rỗng cho đủ số, kể cả khi lịch sử trước
đó có lúc in ra một dòng `PASS` nhờ tên bị chia đôi (D.3 ghi lại đúng chuyện đó).

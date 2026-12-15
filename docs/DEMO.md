# Kịch bản demo (10 phút) — nhóm 69

Dùng cho buổi báo cáo/vấn đáp. Mọi con số dưới đây là số **thật** của chương trình;
nếu chạy lại mà thấy khác, sửa kịch bản chứ không sửa lời nói.

## 0. Chuẩn bị (trước khi vào phòng)

```powershell
# 1. Bản đóng gói, chạy được trên máy không có .NET
.\dist\GraphLab.App.exe

# 2. Nếu cần dựng lại
dotnet build GraphLab.sln -c Release
dotnet test tests\GraphLab.Tests --logger "trx;LogFileName=team69.trx"
```

- Mở sẵn cửa sổ ở `small-weighted`, bố trí `auto` (chọn `coordinates` vì đồ thị có toạ độ).
- Dự phòng: ảnh trong `report/figures/` nếu máy chiếu trục trặc.
- Dự phòng 2: `--render` sinh lại đúng ảnh đó bằng dòng lệnh (không cần chuột).

## 1. Chạy Dijkstra (2 phút)

1. Thuật toán **dijkstra**, Nguồn `A`, Đích `E` → **Chạy**.
2. Chỉ vào canvas: nhãn dưới mỗi đỉnh là `g`, đỉnh đã chốt tô xanh, đường kết quả
   tô nền xanh nhạt nối bằng nét đứt.
3. Bấm **◀ Bước trước** 3–4 lần: nhãn tự quay về giá trị cũ. Nói rõ: *"đây là
   hoàn tác thật — mỗi bước lưu giá trị trước và sau, không phải vẽ lại từ đầu."*
4. Kéo thanh timeline về giữa → **Phát** → tua tiếp từ đúng chỗ đó. Thanh vận chuyển
   nằm ngay dưới canvas; `Space` phát/tạm dừng, `←`/`→` lùi/tiến một bước, `+`/`-` phóng.
   Nút đổi thành **Tạm dừng** khi đang phát, và nút bước tự tắt khi không còn bước nào.
5. Kết quả ở panel phải: **chi phí A → E = 11**, đường `A → C → B → D → E`.
6. Cuộn chuột để phóng quanh con trỏ, kéo chuột để di chuyển, nháy đúp hoặc bấm
   **Vừa khung** để trở lại. Nói rõ: *"chỉ vị trí đỉnh đi qua hệ toạ độ; cỡ chữ và
   bán kính đỉnh giữ nguyên pixel, nên phóng to không làm nhãn trọng số phình ra."*

> Câu chốt: "Dijkstra dùng `PriorityQueue` của BCL, không có giảm khoá nên đẩy
> trùng rồi bỏ mục cũ khi lấy ra — *lazy deletion*. Số lần lấy khỏi hàng đợi lớn
> hơn số đỉnh chốt đúng bằng số mục bị loại."

## 2. A\* và so sánh có kiểm soát (2 phút)

1. Mở `data/graphs/grid-consistent.csv` (Tệp → Mở đồ thị…).
2. Chạy **dijkstra** với `00 → 04`: ghi lại số đỉnh đã chốt.
3. Đổi sang **astar** (ô **Heuristic** chỉ hiện ra từ lúc này, vì chỉ A\* dùng nó),
   heuristic **euclid**, cùng cặp `00 → 04`.
   Nhãn dưới đỉnh đổi thành bộ ba `g… h… f…`: với A\*, chính `f = g + h` mới quyết
   định thứ tự chốt đỉnh, nên báo cáo hiển thị đủ ba giá trị chứ không chỉ `g`.

| | Chi phí | Số đỉnh chốt |
|---|---:|---:|
| Dijkstra | 400 | 11 |
| A\* + Euclid | 400 | **5** |

4. Nói rõ điều kiện: *"A\* chỉ cắt được đỉnh khi `w(u,v) ≥ d(u,v)` với mọi cạnh.
Trên lưới này đúng, nên heuristic nhất quán."*
5. Mở `grid-inconsistent.csv` (cạnh 50, toạ độ cách 100) và chạy **astar + euclid**
   → chương trình **từ chối**, báo lỗi `BR7`.
6. Câu chốt: *"Nhóm không tự động thay bằng heuristic 0, vì làm vậy thì một lần
   chạy gắn nhãn 'A\* + Euclid' lại thực chất chạy bằng h = 0 — kết luận 'A\* cắt
   được đỉnh' sẽ thành sai. Muốn dùng h = 0 thì chọn tường minh."*
7. Nếu bị hỏi "vì sao chi phí hai bên bằng nhau?" → cùng chi phí là điều phải đúng;
   A\* chỉ đổi **thứ tự chốt đỉnh**, không đổi đường tối ưu.

> **Hai lần "bấm Chạy mà không chạy" là đúng thiết kế, không phải lỗi — nói trước để
> không bị bất ngờ khi trình diễn:**
> - Chọn **A\* + euclid** ngay trên `small-weighted` (bộ dữ liệu mở sẵn lúc khởi động):
>   trọng số 1–8 trong khi toạ độ cách nhau 80–320 ⇒ **BR7 từ chối**, bảng kết quả hiện
>   *"BR7: … 6 cạnh có w < d (A→B (w=4 < d=200)…). Hãy chọn heuristic zero, hoặc mở đồ thị
>   thoả w(u,v) ≥ d(u,v) như grid-consistent."* Đổi **Heuristic → `zero`** là chạy được
>   ngay, hoặc mở `grid-consistent` rồi mới dùng `euclid`.
> - Chọn **ford-fulkerson** trên đồ thị vô hướng ⇒ **BR5 từ chối** (cần đồ thị có hướng,
>   mọi cạnh có sức chứa) — chỉ `flow-directed` dùng được.
>
> Nhóm xem các lần từ chối này là **bằng chứng**, không phải trục trặc: mỗi lần đều có mã
> BR trong thông điệp và không ghi bước nào (timeline 0/0).

## 3. Ford–Fulkerson (2 phút)

1. Mở `flow-directed.csv`, thuật toán **ford-fulkerson**, Nguồn `s`, Đích `t` → **Chạy**.
2. Nhãn trên cạnh dạng `luồng/sức chứa`; kéo timeline xem từng lần đẩy.
3. Kết quả: **luồng cực đại = 23**, min-cut = 23, 3 đường tăng luồng
   (`4 → 7 → 12`).
4. Chỉ vào cạnh `v2 → v1` có nhãn `0/4` và giải thích: *"đây là cạnh ngược được
   đẩy để huỷ luồng; nếu chỉ cập nhật nhãn cho cung xuôi thì nhãn sẽ sai."*
5. Câu chốt: *"Mạng thặng dư dựng riêng cho mỗi lần chạy, nên đồ thị đã nạp không
   bị sửa — chạy lại ba thuật toán trên cùng một đồ thị vẫn đúng."*

## 4. Xử lý lỗi (1 phút)

1. Mở `malformed.csv` → hộp thoại/báo lỗi **kèm số dòng**:
   `Dòng 5: trọng số không phải số: 'khong-phai-so'`.
2. Mở lại `small-weighted.csv` → đồ thị cũ vẫn nguyên. Nói: *"BR9 — nạp lỗi không
   thay đồ thị đang mở; service chỉ gán sau khi phân tích xong toàn bộ tệp."*
3. Chọn **ford-fulkerson** trên đồ thị vô hướng → báo lỗi BR5. Mở `directed-weighted.csv`
   rồi chọn ford-fulkerson → **BR5 lần hai, khác nội dung**: *"mỗi cạnh phải có sức chứa"*
   (đồ thị có hướng nhưng cạnh là `WeightedEdge`, không phải `FlowEdge`).
4. Mở `negative-edge.csv` → chạy **dijkstra** → báo lỗi `BR12` kèm tên cạnh
   (`B->C (w=-1.5)`), và **không** có bước nào được ghi. Nói: *"cạnh âm là dữ liệu
   hợp lệ — BR3 chỉ đòi trọng số hữu hạn; điều kiện không âm là của riêng Dijkstra
   và A\*, nên nó được kiểm trong lớp thuật toán, không phải trong lớp cạnh."*

## 4b. Các bộ dữ liệu khác để thử khi bị hỏi (1 phút)

| Mở tệp | Chạy | Kỳ vọng |
|---|---|---|
| `negative-edge.csv` | dijkstra | BR12, tên cạnh âm, 0 bước |
| `directed-weighted.csv` | dijkstra `s→t` / ford-fulkerson | 11, đường `s,b,c,d,t` / BR5 (thiếu sức chứa) |
| `parallel-loop.csv` | dijkstra `A→C` | 6; thấy 2 cung song song `A→B`(4), `A→B#2`(9) và vòng `C→C`(5) |
| `no-coords.csv` | dijkstra / astar + euclid | `A→D = 6` / BR7 *thiếu toạ độ* |
| `disconnected.csv` | dijkstra `A→F` / `D→E` | "Không có đường từ A tới F" / 1 |
| `mesh-6x6.csv` | dijkstra vs astar `00→05` | 500; Dijkstra chốt **16**, A\* chốt **6**; zoom quanh con trỏ để thử |
| `vietnam-roads.csv` | bố trí `auto` | mạng đường bộ 35 thành phố; `auto` chọn `coordinates` (hình địa lý thật); A\* + euclid hợp lệ (`hanoi→hcm = 1615`) |

## 5. Kiểm thử và đóng gói (1 phút)

```powershell
dotnet test tests\GraphLab.Tests --logger "trx;LogFileName=team69.trx"
# Passed! - Failed: 0, Passed: 134
python scripts\check_evidence.py
# 8 cổng: BR 12/12, sơ đồ 72 kiểu khớp mã, Core không phụ thuộc Avalonia
```

- Mở `dist\GraphLab.App.exe` từ thư mục đã copy sang chỗ khác → chạy được, không
  cần cài .NET.
- Nói: *"một tệp thực thi, đường dẫn dữ liệu tương đối, không hard-code."*

## 6. Mở rộng tại chỗ (1 phút) — tuỳ thời gian

Nhánh `demo/grid-layout`: thêm **một lớp** `GridLayout` + một dòng trong
`LayoutFactory`, không sửa model, thuật toán hay test cũ.

```powershell
git switch demo/grid-layout
dotnet build GraphLab.sln && dotnet test tests\GraphLab.Tests
git diff --stat master
```

> Câu chốt: "Đây là phép đo cho 'đánh giá hiệu quả mẫu thiết kế': 3 tệp đổi
> (+119 −2), 0 test cũ phải sửa. Strategy + Factory làm được điều này; nếu viết
> `switch` trong ViewModel thì mỗi lần thêm bố trí phải sửa UI."

## 7. Câu hỏi giảng viên hay hỏi (mở sẵn các tệp này)

| Câu hỏi | Mở tệp | Ý trả lời một câu |
|---|---|---|
| Vì sao Command chứ không lưu ảnh trạng thái? | `Steps/StepRecorder.cs` | Bộ nhớ O(số bước), và mỗi bước tự giải thích hành động |
| Vì sao so `g` chứ không so `f` khi bỏ mục cũ? | `Algorithms/ShortestPathAlgorithmBase.cs` | `f` đã cộng `h`; với A\* so `f` với `g` là sai đơn vị |
| Vì sao `Graph` so sánh **tham chiếu** hai đầu mút? | `Model/Graph.cs` | Cạnh phải trỏ tới chính đỉnh của đồ thị đó, không phải đỉnh cùng id |
| Vì sao BR5 kiểm hai nơi? | `Model/ResidualNetwork.cs` | Cùng một vị từ: `EnsureFlowCapable`; một chỗ báo sớm, một chỗ là biên tin cậy |
| Vì sao hai hệ toạ độ? | `Model/Vertex.cs` | Đổi bố trí không được đổi chi phí A\* |
| Vì sao không generic `Graph<TEdge>`? | `Model/Graph.cs` | Tham số kiểu sẽ lan ra mọi hợp đồng; chỉ 2 loại cạnh |
| Vì sao bỏ CLI / heap tự viết / Facade? | `report/parts/part3.md` | Không có vấn đề tương ứng; thêm vào là trang trí |

## 8. Nếu có sự cố

| Sự cố | Xử lý |
|---|---|
| Máy chiếu không nhận | Dùng ảnh trong `report/figures/` (đã render từ chính chương trình) |
| App không mở | `\dist\GraphLab.App.exe` từ thư mục copy; kiểm tra `data/graphs` nằm cạnh exe |
| Test đỏ | Không sửa tại chỗ; trình bày `.trx` đã chạy và ghi chú nguyên nhân |
| Bị hỏi ngoài phạm vi | "Phần đó nằm ngoài 8 use case của nhóm; hướng phát triển ở mục V.6" |

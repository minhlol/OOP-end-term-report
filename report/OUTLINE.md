# GraphLab — Dàn ý báo cáo (Nhóm 69)

Tài liệu này là **bản đồ yêu cầu** của báo cáo, không phải báo cáo. Mỗi tiêu đề dưới đây
trả lời ba câu: nó phục vụ **dòng nào** trong bảng chấm 20 dòng, **minh chứng nào** buộc
phải xuất hiện ở đó, và **ai viết**. Nếu một mục không trả lời được "dòng nào", mục đó
không được viết.

- Nguồn: `Checklist_BTL_LTHDT_v2.xlsx`, sheet **Nhóm 02 người** (nhóm 69 có 2 thành viên).
- Ngôn ngữ: tiếng Việt; định danh lớp/phương thức giữ nguyên tiếng Anh trong dấu `` ` ``.
- Số trang là **khoảng**, không phải chỉ tiêu. Mục 28–34 trang là hợp lý; không thêm chữ để đủ trang.

---

## 1. Ánh xạ 20 dòng rubric → phần của báo cáo

| Dòng | Yêu cầu (tóm tắt) | Phần | Mục |
|---|---|---|---|
| 1 | Bài toán, tác nhân, ≥8 use case khớp hàm điều khiển | I | I.1–I.3 |
| 2 | ≥15 lớp thực thể + ý nghĩa thuộc tính | I | I.4 |
| 3 | ≥8 quy tắc nghiệp vụ, cài trong phương thức | I | I.5 |
| 4 | Tách giao diện khỏi nghiệp vụ | I | I.6 |
| 5 | Sơ đồ lớp ≥16 lớp, đồng bộ code | II | II.2 |
| 6 | Quan hệ: kế thừa, thực thi, kết tập, hợp thành, phụ thuộc | II | II.3 |
| 7 | ≥4 sơ đồ tuần tự/hoạt động khớp thứ tự gọi | II | II.4 |
| 8 | Kiến trúc ≥3 tầng khớp package | II | II.1 |
| 9 | ≥3 mẫu thiết kế + lý do | III | III.1 |
| 10 | Vai trò từng lớp trong mẫu | III | III.2 |
| 11 | Cơ chế phối hợp (đa hình, ủy quyền, khởi tạo) | III | III.3 |
| 12 | Đánh giá hiệu quả mẫu + mở rộng trên code | III | III.4 |
| 13 | Đóng gói + trừu tượng hóa | IV | IV.1 |
| 14 | Kế thừa + đa hình, con thay được cha | IV | IV.2 |
| 15 | Mỗi lớp một nhiệm vụ, interface gọn, coding convention | IV | IV.3 |
| 16 | Phụ thuộc qua interface, mở rộng không sửa code cũ | IV | IV.4 |
| 17 | Đóng gói 1 tệp/thư mục chạy được trên máy khác | V | V.1 |
| 18 | Dữ liệu mẫu + ≥20 test case | V | V.2–V.3 |
| 19 | Ngoại lệ, cấu hình, Git ≥20 commit | V | V.4–V.5 |
| 20 | Báo cáo, README, kịch bản demo, Git, thuyết trình | V + Phụ lục | V.6, PL A–D |

---

## 2. Danh mục minh chứng chuẩn (mỗi thứ chỉ định nghĩa **một lần**)

Các phần sau **trích dẫn lại** bằng số hiệu, không vẽ lại. Đây là quy tắc chống lặp của
báo cáo: cùng một sơ đồ lớp không được xuất hiện hai lần với hai nội dung khác nhau.

| Mã | Minh chứng | Tệp nguồn | Xuất hiện đầy đủ ở | Được trích ở |
|---|---|---|---|---|
| H1 | Sơ đồ use case (8 oval, 2 tác nhân, **không** include/extend) | `diagrams/usecase.puml` | I.2 | PL A |
| B1 | Bảng 8 đặc tả use case (11 trường/bảng, 2 cột) | `report/parts/part1.md` | I.3 | PL A |
| B2 | Bảng 15 lớp thực thể + ý nghĩa từng thuộc tính | I.4 | I.4 | — |
| B3 | Bảng 12 quy tắc nghiệp vụ BR1–BR12 | I.5 | I.5 | III, V.3 |
| H2 | Sơ đồ kiến trúc 4 tầng + chiều phụ thuộc | `diagrams/layers.puml` | II.1 | IV.4 |
| H3a–H3k | Sơ đồ lớp: H3a là sơ đồ gói, H3b–H3k là sơ đồ lớp từng gói (72 kiểu) | `diagrams/class-diagram.puml` → `scripts/split-class-diagram.py` | II.2 | PL A |
| B4 | Bảng quan hệ giữa các lớp + cách cài trong C# | II.3 | II.3 | — |
| H4 | Tuần tự: chạy Dijkstra từ nút bấm tới lần vẽ lại | `diagrams/sequence/run-dijkstra.puml` | II.4 | III.3 |
| H5 | Tuần tự: tua lui (undo) và kéo thanh tua | `diagrams/sequence/undo-seek.puml` | II.4 | III.3 |
| H6 | Tuần tự: Ford–Fulkerson trên mạng thặng dư | `diagrams/sequence/ford-fulkerson.puml` | PL B | II.4 |
| H7 | Hoạt động: nạp tệp có xử lý lỗi | `diagrams/activity/load-graph.puml` | PL B | I.6 |
| B5 | Bảng 4 mẫu: lớp tham gia, cơ chế, lý do | III.1 | III.1 | PL A |
| B6 | Bảng 28 test: tệp, số ca, người phụ trách, kết quả `.trx` | V.3 | V.3 | PL C |
| H8 | Ảnh giao diện: 3 khung của cùng một lần chạy | `report/figures/ui-*.png` | V.2 | PL D |

> H8 hiện có bảy ảnh: `ui-dijkstra-start.png`, `ui-dijkstra-mid.png`, `ui-dijkstra.png` là
> **ba mốc của cùng một lần chạy** Dijkstra trên `small-weighted` (bước 0, bước 9/18, kết
> quả A→E = 11); `ui-ford-fulkerson.png` (luồng 23 trên `flow-directed`); `ui-astar.png`
> và `ui-dijkstra-grid.png` (cùng cặp `00→04` trên `grid-consistent`, để so sánh số đỉnh
> chốt); `ui-force-grid.png` (cùng lưới đó, bố trí `force`). Sinh lại bằng `--render`,
> không chụp màn hình tay.

---

## 3. Cấu trúc chi tiết

### Phần I — Phân tích và xây dựng lớp (≈ 9–11 trang, Minh viết)

**I.1. Bài toán và phạm vi** — *dòng 1*
- Phát biểu: trực quan hóa từng bước chạy của Dijkstra, A\*, Ford–Fulkerson.
- Ranh giới: ứng dụng desktop một người dùng; **không** CSDL, **không** mạng, **không** đa người dùng.
- Minh chứng: 1 đoạn văn + bảng "trong phạm vi / ngoài phạm vi".

**I.2. Tác nhân và sơ đồ use case** — *dòng 1*
- Đúng **hai** tác nhân: `Người dùng` (chính), `Hệ thống tệp` (phụ).
- H1: 8 use case độc lập, **không** có `<<include>>`/`<<extend>>` — ghi rõ một câu lý do:
  *"mỗi use case là một mục tiêu người dùng riêng; phụ thuộc nội bộ được thể hiện bằng
  sơ đồ tuần tự (H4–H6), không bằng quan hệ use case."*
- Minh chứng: H1 + bảng "tác nhân → use case → quyền".

**I.3. Đặc tả 8 use case** — *dòng 1*
- 8 bảng, mỗi bảng **hai cột** (trường | nội dung), đúng 11 trường:
  `Mã · Tên · Tác nhân · Mục tiêu · Tiền điều kiện · Luồng chính · Luồng ngoại lệ ·
  Hậu điều kiện · Điểm vào code · BR liên quan · Ca kiểm thử`.
- Phân công: Minh UC1, UC2, UC5, UC8; Hùng UC3, UC4, UC6, UC7.
- **Điểm vào code phải là cặp `Lớp.Phương thức` tồn tại thật** — ngày 5 đối chiếu lại;
  cổng 1 kiểm bằng cách so khớp ngoặc để xác nhận thành viên nằm **trong thân lớp**, và
  chỉ chấp nhận kiểu ngoài dự án khi thuộc thư viện đã biết (`System`, `Avalonia`, …).

**I.4. Lớp thực thể** — *dòng 2*
- B2: **đúng 15 lớp lõi** dưới đây, không thêm không bớt. Với mỗi lớp: vai trò một câu +
  bảng thuộc tính (tên, kiểu, ý nghĩa).

| # | Lớp | Vai trò | Quan hệ |
|---|---|---|---|
| 1 | `Graph` | chứa đỉnh + cạnh có trọng số, kiểm cấu trúc | hợp thành `Vertex`, `WeightedEdge` |
| 2 | `Vertex` | định danh, nhãn, toạ độ thuật toán (bất biến) | — |
| 3 | `GraphEdge` | lớp cơ sở: định danh + hai đầu mút | lớp cha của 4, 5 |
| 4 | `WeightedEdge` | thêm `Weight` | `: GraphEdge` |
| 5 | `FlowEdge` | thêm `Capacity` | `: WeightedEdge` |
| 6 | `AlgorithmParameters` | nguồn, đích, heuristic; tự kiểm theo thuật toán | phụ thuộc `Vertex` |
| 7 | `AlgorithmRun` | lớp cơ sở của một lần chạy: tham số, kết quả, số bước | lớp cha của 8, 9 |
| 8 | `ShortestPathRun` | lần chạy tìm đường: `DistanceLabel`, `GraphPath` | `: AlgorithmRun` |
| 9 | `MaxFlowRun` | lần chạy luồng: `Augmentation`, `MinimumCut` | `: AlgorithmRun` |
| 10 | `GraphPath` | dãy đỉnh + cạnh, tổng chi phí | kết tập `Vertex` |
| 11 | `DistanceLabel` | `g`, `f`, đỉnh trước, trạng thái chốt | — |
| 12 | `ResidualNetwork` | mạng thặng dư dựng từ một `Graph` (BR5) | hợp thành `ResidualArc` |
| 13 | `ResidualArc` | cung xuôi/ngược + sức chứa dư | — |
| 14 | `Augmentation` | một đường tăng luồng + lượng tăng + tổng luồng sau đó | — |
| 15 | `MinimumCut` | phân hoạch phía nguồn/phía đích + sức chứa lát cắt | — |

- **Năm kiểu hỗ trợ** — `ValidationIssue`, `VertexVisualState`, `EdgeVisualState`,
  `TimelineSnapshot`, `AlgorithmKind` — trình bày ở **bảng riêng**, ghi rõ "kiểu hỗ trợ,
  không tính vào 15 lớp thực thể". Tổng 20 kiểu miền/hỗ trợ; báo cáo **không** được gọi
  20 là "20 lớp thực thể". Mã nguồn hiện khai **72 kiểu** (gồm giao diện, thuật toán, bố
  trí, repository, service, ViewModel, control, hình học vẽ) — sơ đồ lớp H3a–H3k vẽ đủ 72 kiểu.
- Các lớp **không** nằm trong 15 nhưng có mặt trong sơ đồ lớp (Command 6 lớp, giao diện,
  repository, service, ViewModel) trình bày ở Phần II, không trộn vào bảng B2.
- Câu bắt buộc: nêu tiêu chí "thực thể" đã dùng (khái niệm miền dùng chung, có ngữ nghĩa
  nghiệp vụ hoặc vòng đời), để người chấm không phải tự suy.

**I.5. Quy tắc nghiệp vụ** — *dòng 3*
- B3: BR1–BR12, mỗi dòng: mã · phát biểu · nơi cài (`Lớp.Phương thức`) · ngoại lệ ném ra · ca kiểm thử.
- Ba BR dễ bị hỏi nhất phải có đoạn giải thích riêng: BR5 (chỉ đồ thị có hướng + toàn `FlowEdge`),
  BR7 (điều kiện hình học của heuristic), BR9 (nạp lỗi không thay đồ thị hiện tại).

**I.6. Ranh giới giao diện và nghiệp vụ** — *dòng 4*
- Bằng chứng máy kiểm được: `GraphLab.Core.csproj` không tham chiếu Avalonia; không tệp `.cs`
  nào trong `src/GraphLab.Core` chứa chuỗi `Avalonia` (check 5 của script).
- H7: hoạt động "nạp tệp" có nhánh lỗi.
- Câu kết: UI chỉ gọi service, không gọi thuật toán trực tiếp.

---

### Phần II — Thiết kế hệ thống (≈ 9–11 trang, Minh viết)

**II.1. Kiến trúc bốn tầng** — *dòng 8*
- H2: bốn tầng và **chiều phụ thuộc một chiều**, kèm vị trí đặt giao diện:

| Tầng | Namespace / thư mục | Được phép phụ thuộc |
|---|---|---|
| 1 Presentation | `GraphLab.App` (`Views`, `ViewModels`, `Controls`) | 2, 3, 4 |
| 2 Application | `GraphLab.Core/Services` | 3, 4 |
| 3 Domain | `GraphLab.Core/{Model, Algorithms, Steps, Layout}` | 3 |
| 4 Persistence | `GraphLab.Core/Persistence` | 3 |

- Quy tắc chiều: **1 → 2 → 3**, **2 → 4**, **4 → 3**. Không có chiều ngược 4 → 2 và không
  có 3 → 2/4.
- `IGraphRepository` **khai báo trong `Core/Persistence`**, cài đặt cũng ở đó
  (`CsvGraphRepository`, `JsonGraphRepository`). `GraphService` (tầng 2) phụ thuộc **giao
  diện** đó, không phụ thuộc lớp cụ thể — đây là chiều 2 → 4, không phải "Application nằm
  trong Persistence".
- Bằng chứng máy kiểm được: `Core` không tham chiếu Avalonia/`GraphLab.App`/CommunityToolkit
  (cổng 5), và không có đường dẫn tuyệt đối (cổng 6).
- Bảng: thư mục ↔ namespace ↔ tầng ↔ được phép gọi tầng nào (chép lại bảng trên vào báo cáo).

**II.2. Sơ đồ lớp** — *dòng 5*
- H3a–H3k: H3a là sơ đồ gói (31 quan hệ giữa các gói), H3b–H3k là sơ đồ lớp từng gói
  (72 kiểu, 218 thành viên); tách theo gói để chữ in ra còn 8–10 pt thay vì ~1 pt.
- Ghi rõ: đây là **sơ đồ chuẩn**; các phần sau trích `Hình H3a–H3k`, không vẽ lại.
- Bảng đối chiếu: tên lớp trong sơ đồ ↔ tệp nguồn. Cổng 4 kiểm **kiểu, thành viên và hai
  đầu của mỗi quan hệ**, không chỉ tên lớp.

**II.3. Quan hệ giữa các lớp** — *dòng 6*
- B4: mỗi quan hệ một dòng, kèm **ký pháp UML** và **cách cài trong C#**:

| Quan hệ | Ví dụ trong dự án | Cài trong C# |
|---|---|---|
| Kế thừa (generalization) | `WeightedEdge : GraphEdge` | `class ... : ...` |
| Thực thi (realization) | `DijkstraAlgorithm : IGraphAlgorithm` | `: I...` + `<<interface>>` |
| Kết tập (aggregation) | `Graph ◇— Vertex` | tham chiếu, không sở hữu vòng đời |
| Hợp thành (composition) | `StepRecorder ◆— IGraphStep` | tạo và giữ danh sách bước |
| Phụ thuộc (dependency) | `GraphService ⇢ IGraphRepository` | tham số/trường giao diện |

- Ghi chú: Bai 17 không dạy ký pháp realization/dependency — nêu ngắn gọn ký pháp đã dùng
  để người chấm đối chiếu được.

**II.4. Bốn sơ đồ tuần tự/hoạt động** — *dòng 7*
- H4 (Dijkstra: bấm nút → service → factory → solve → bước → canvas), H5 (undo/seek),
  H6 (Ford–Fulkerson, đặt ở PL B nhưng **đếm vào 4 sơ đồ**), H7 (activity nạp tệp, PL B).
- Mỗi sơ đồ kèm 3–4 câu: "thứ tự này khớp với `Tệp.dòng` khi chạy".

---

### Phần III — Mẫu thiết kế (≈ 7–9 trang, Hùng viết)

**III.1. Bốn mẫu và lý do chọn** — *dòng 9*
- B5: Command, Observer, Strategy, Factory. Mỗi mẫu: vấn đề nếu không dùng → mẫu giải quyết gì
  → phương án đã cân nhắc và loại.
- Nêu rõ **vì sao không** thêm Facade, không Adapter, không Singleton: một câu mỗi cái,
  kèm lý do "không có vấn đề tương ứng trong bài toán này".

**III.2. Vai trò từng lớp** — *dòng 10*
- Bảng 4 mẫu × (participant | lớp cụ thể | tệp nguồn). Trỏ về H3a–H3k.

**III.3. Cơ chế phối hợp khi chạy** — *dòng 11*
- Đa hình: lời gọi `IGraphAlgorithm.Solve` không biết lớp cụ thể (dẫn H4).
- Ủy quyền: `StepRecorder` gọi `IGraphStep.Apply/Undo`; `IStepObserver` được thông báo (dẫn H5).
- Khởi tạo: `AlgorithmFactory` tạo theo id; ViewModel không `new` thuật toán.

**III.4. Đánh giá hiệu quả và mở rộng** — *dòng 12*
- Đo được, không cảm tính: (a) số tệp phải sửa khi thêm thuật toán = **1 tệp mới + 1 dòng đăng ký**;
  (b) demo nhánh `demo/grid-layout`: thêm `GridLayout` chỉ 1 lớp + 1 đăng ký, không sửa model/thuật toán.
- Bảng "trước/sau khi thêm": tệp thay đổi, số dòng, test cũ có phải sửa không (kỳ vọng: không).

---

### Phần IV — Nguyên lý LTHĐT (≈ 5–7 trang, Hùng viết)

**IV.1. Trừu tượng hóa và đóng gói** — *dòng 13*
- Trừu tượng: `IGraphAlgorithm`, `IGraphRepository`, `ILayoutStrategy`, `IStepObserver`.
- Đóng gói: thuộc tính `private`/`init`; setter kiểm tra; BR1–BR4 ném `ValidationException`.
- Mỗi khẳng định kèm `Tệp:Lớp.Phương thức`.

**IV.2. Kế thừa, đa hình, thay thế được** — *dòng 14*
- Cây 1: `GraphEdge → WeightedEdge → FlowEdge`.
- Cây 2: `IGraphAlgorithm` (giao diện) + 3 cài đặt.
- LSP có **test cụ thể**: một test chạy cả 3 thuật toán qua cùng biến kiểu `IGraphAlgorithm`.

**IV.3. Trách nhiệm đơn nhất và quy ước mã** — *dòng 15*
- Bảng: lớp ↔ một câu mô tả nhiệm vụ duy nhất; chỉ ra interface nhỏ (`IStepObserver` 1 phương thức).
- Coding convention: PascalCase cho kiểu/phương thức công khai, `_camel` cho trường private,
  giao diện tiền tố `I`, tên tệp = tên kiểu. Nêu rõ đây là quy ước nhóm tự đặt **nhất quán toàn dự án**.

**IV.4. Phụ thuộc qua giao diện** — *dòng 16*
- Bảng "nơi nào phụ thuộc vào cái gì": service → interface, không → lớp cụ thể.
- Kết luận có bằng chứng: đổi repository CSV→JSON chỉ đổi 1 dòng khởi tạo (dẫn check 5, IV.4).

---

### Phần V — Triển khai và đóng gói (≈ 6–8 trang, Hùng viết)

**V.1. Cấu trúc dự án và đóng gói** — *dòng 17*
- Cây thư mục; `global.json` ghim SDK `10.0.404` với `rollForward: latestPatch` (chạy được
  trên mọi bản vá 10.0.4xx); `dotnet publish -c Release -r win-x64 --self-contained`.
- Kết quả `dist/`; đường dẫn dữ liệu **tương đối**; thử nghiệm trên máy không có .NET (ngày 4).
- Nếu dùng single-file: nêu đã bật `IncludeNativeLibrariesForSelfExtract`.

**V.2. Giao diện và dữ liệu mẫu** — *dòng 18*
- H8: 3 ảnh (bước đầu / giữa / kết quả) của **cùng một** lần chạy.
- 12 bộ dữ liệu: `small-weighted`, `flow-directed`, `grid-consistent`, `grid-inconsistent`, `malformed`, `directed-weighted`, `negative-edge`, `parallel-loop`, `no-coords`, `disconnected`, `mesh-6x6`
  — mỗi bộ một câu nêu mục đích và điều nó chứng minh.

**V.3. Kiểm thử** — *dòng 18*
- B6: 28 ca, 14/14; số liệu lấy từ **`.trx`**, không đếm `[Fact]`.
- Nêu phương pháp: `dotnet test --logger "trx;LogFileName=team69.trx"`, `[Trait("Owner",...)]`.
- Ba ca tiêu biểu trình bày đầy đủ: đầu vào, kỳ vọng, kết quả.

**V.4. Ngoại lệ và cấu hình** — *dòng 19*
- Bảng: tình huống ↔ loại ngoại lệ ↔ nơi ném ↔ nơi bắt ↔ thông điệp cho người dùng.
- `appsettings.json`/`config`: nêu khóa cấu hình, **không** hard-code đường dẫn (check 6).

**V.5. Quản lý mã nguồn** — *dòng 19*
- Nhánh, merge `--no-ff`, quy ước commit; bảng phân công theo commit (14/14 mục tiêu, sàn 10/10).
- Chín lỗi thật đã sửa, mỗi lỗi: triệu chứng → nguyên nhân → cách sửa → test hồi quy.

**V.6. Kết luận và hướng phát triển** — *dòng 20*
- Đối chiếu lại mục tiêu; hạn chế đã biết; hướng phát triển 3–4 ý, ngắn.
- **Hạn chế bắt buộc phải nêu (nguyên văn ý, không giấu):**
  *"Cả hai thuật toán tìm đường đều chốt đỉnh vĩnh viễn nên chỉ đúng khi trọng số không
  âm; chương trình chưa có thuật toán nào chạy được với cạnh âm — BR12 từ chối thay vì
  trả lời sai."*
  Kèm ghi chú: cạnh song song **đã** biểu diễn được (id do `Graph.NextEdgeId` cấp:
  `<from>-><to>`, rồi `#2`, `#3`…), nhưng id đó là sinh tự động nên id đỉnh vẫn bị cấm
  chứa `->` và `,`, và id cạnh không giữ được nếu người dùng tự sửa tay trong tệp.
- Hạn chế khác: chỉ 3 thuật toán; không có đồ thị động; A* chỉ tối ưu khi BR7 thoả.
- **Chính sách BR7 phải nói rõ:** hình học không thoả thì **từ chối chạy** (ném
  `ValidationException` mang mã BR7, không ghi bước nào), **không** tự động thay bằng
  `ZeroHeuristic`. Nhờ vậy một lần chạy được báo là "A* + Euclid" không bao giờ thực chất
  lại chạy bằng h = 0; muốn dùng h = 0 thì người dùng chọn heuristic zero một cách tường
  minh, và khi đó báo cáo không được nói A* cắt được đỉnh.

---

## 4. Phụ lục

- **PL A — Đối chiếu 20 dòng rubric:** bảng 4 cột (STT | yêu cầu | minh chứng | mức đầy đủ).
  Không đánh dấu tất cả là "đầy đủ"; dòng nào yếu thì ghi rõ và giải thích.
- **PL B — Sơ đồ bổ sung:** H6 và H7.
- **PL C — Kết quả kiểm thử:** ảnh/đoạn `.trx` tóm tắt + đầu ra `check_evidence.py`.
- **PL D — Kịch bản demo:** 10 phút, theo trình tự, có câu chuyển ý.
- **PL E — Phân công và hiểu chéo:** bảng mô-đun ↔ người ↔ "người kia cần nắm gì".

---

## 5. Quy ước trình bày

1. Mọi hình/bảng có số hiệu và chú thích; chú thích nêu **điều nó chứng minh**, không chỉ mô tả.
2. Mọi khẳng định kỹ thuật phải trỏ được tới `Tệp:Lớp.Phương thức` hoặc một hình/bảng.
3. Số liệu (số lớp, số ca, số commit) **không gõ tay**: lấy từ `scripts/check_evidence.py`
   và `.trx`; nếu lệch, sửa số liệu chứ không sửa script.
4. Không lặp sơ đồ: dùng "xem Hình H3a–H3k" thay vì vẽ lại.
5. Tài liệu tham khảo: giáo trình MI4090 (Bai 16, Bai 17), GoF 1994, CLRS, tài liệu Avalonia/.NET.

## 6. Checklist trước khi nộp

- [ ] Chạy `python scripts/check_evidence.py --strict` → **0 FAIL, 0 SKIP**
  (mặc định dùng ngưỡng nộp 20 ca/10 mỗi người; `--strict` nâng lên mục tiêu 28/14)
- [ ] `dotnet test` xanh; `.trx` mới nhất khớp bảng B6
- [ ] `dotnet publish` chạy được từ thư mục copy trên máy sạch
- [ ] 8 bảng UC: mọi `Lớp.Phương thức` là **thành viên thật trong thân lớp** (cổng 1,
  kiểm bằng so khớp ngoặc, không phải tìm chuỗi trong tệp)
- [ ] BR1–BR12 mỗi quy tắc có ≥1 test (cổng 2)
- [ ] Sơ đồ lớp khớp mã theo **kiểu + thành viên + hai đầu quan hệ** (cổng 4);
  khai báo ngoại lệ trong `class-diagram.ignore` / `.ignore-members` nếu có lý do
- [ ] Không có ca thất bại nào trong `.trx`, **kể cả ca không có `Trait("Owner")`** (cổng 3)
- [ ] Ảnh trong báo cáo tồn tại (cổng 8)
- [ ] Xuất `.docx` và `.pdf` từ cùng một nguồn Markdown; kiểm phân trang, mục lục, số trang
- [ ] Cả hai thành viên giải thích được mọi mục của người kia (PL E)

Kịch bản đầy đủ ở `docs/DEMO.md`. Bảng dưới đây là bản rút gọn để ban chấm theo dõi.

| Phút | Nội dung | Số liệu phải khớp |
|---|---|---|
| 0:00–0:30 | Mở `small-weighted`, bố trí `radial` | — |
| 0:30–2:30 | Dijkstra `A → E`; tua lui 3–4 bước; kéo thanh tua rồi Phát | chi phí **11**, đường `A → C → B → D → E` |
| 2:30–4:30 | `grid-consistent`: Dijkstra `00 → 04`, rồi A\* + Euclid | **11** so với **5** đỉnh chốt, cùng chi phí **400** |
| 4:30–5:00 | `grid-inconsistent` + A\* + Euclid | **từ chối**, mã BR7, không ghi bước nào |
| 5:00–7:00 | `flow-directed`: Ford–Fulkerson `s → t` | luồng cực đại **23**, min-cut **23**, 3 đường tăng `4 → 7 → 12` |
| 7:00–8:00 | `malformed.csv` rồi mở lại `small-weighted` | báo **dòng 5**; đồ thị cũ còn nguyên (BR9) |
| 8:00–9:00 | `dotnet test`, `check_evidence.py`, chạy `dist/GraphLab.App.exe` từ thư mục copy | **134/134**, tám cổng đạt |
| 9:00–10:00 | Nhánh `demo/grid-layout`: `git diff --stat master` | **3 tệp, +119 −2**, 138 ca xanh |

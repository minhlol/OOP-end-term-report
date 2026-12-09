# Phần mở rộng tại chỗ — `GridLayout`

Dùng cho mục III.4 của báo cáo (*"đánh giá hiệu quả mẫu thiết kế và thực hành mở rộng
thêm chức năng/lớp mới ngay trên code"*) và cho bước 6 của `docs/DEMO.md`.

## Phạm vi thay đổi

`grid-layout.patch` thêm **một bố trí mới** và chứng minh nó không đụng gì khác:

| Tệp | Loại | Số dòng |
|---|---|---|
| `src/GraphLab.Core/Layout/GridLayout.cs` | **mới** — một lớp cài `ILayoutStrategy` | 42 |
| `src/GraphLab.Core/Layout/LayoutFactory.cs` | sửa — thêm một nhánh `case` + `SupportedIds` | +5 |
| `src/GraphLab.App/ViewModels/GraphViewModel.cs` | sửa — dùng `LayoutFactory.SupportedIds` thay vì mảng cứng | ±1 |
| `tests/GraphLab.Tests/Layout/GridLayoutTests.cs` | **mới** — 4 ca kiểm thử | 74 |

**Không** sửa: model, thuật toán, bước (Command), repository, service, ViewModel khác,
và **không có ca kiểm thử cũ nào phải sửa**. Đây là phép đo cho Strategy + Factory.

## Cách áp và commit (Hùng)

```powershell
git config user.name  "Đoàn Việt Hùng"
git config user.email "202418910@st.example.edu.vn"

git switch -c demo/grid-layout
git apply docs/demo/grid-layout.patch
dotnet build GraphLab.sln
dotnet test tests\GraphLab.Tests        # 79 ca, 0 thất bại

git add -A
git commit -m "feat(layout): thêm GridLayout — mở rộng Strategy không sửa mã cũ"
git switch master
# KHÔNG merge vào master trước khi báo cáo: giữ nhánh này làm bằng chứng mở rộng.
git push -u origin demo/grid-layout
```

Khi trình diễn:

```powershell
git switch demo/grid-layout
git diff --stat master        # 4 tệp, +122 −1
```

## Vì sao bản mở rộng này chứ không phải Bellman–Ford

- Bellman–Ford là một thuật toán mới: phải thêm dữ liệu, ca kiểm thử, và giải thích
  chu trình âm — rủi ro cao nếu làm sát ngày bảo vệ.
- `GridLayout` chứng minh **cùng một mẫu (Strategy) dùng lại được ở chỗ thứ hai**, và
  chứng minh **chi phí mở rộng bằng 0** cho phần còn lại của hệ thống.
- Nếu bị hỏi "sao không thêm thuật toán?", câu trả lời: *"Thêm thuật toán là việc của
  Strategy thứ nhất; nhóm đã chứng minh bằng `AlgorithmFactory`. Phần mở rộng này cố ý
  chọn Strategy thứ hai để tránh nói lại cùng một điều."*

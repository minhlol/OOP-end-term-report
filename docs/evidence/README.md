# Minh chứng kiểm thử — nhóm 69

Thư mục này chứa kết quả máy sinh, không sửa tay. Sinh lại bằng:

```powershell
dotnet test tests\GraphLab.Tests --logger "trx;LogFileName=team69.trx"
python scripts\check_evidence.py
```

| Tệp | Nội dung | Sinh bởi |
|---|---|---|
| `team69.trx` | Kết quả 108 ca kiểm thử (mã TRX của `dotnet test`) | `dotnet test --logger trx` |
| `gates-run.txt` | Đầu ra tám cổng kiểm minh chứng | `python scripts\check_evidence.py` |
| `numbers.txt` | Toàn bộ số liệu báo cáo dùng, đo trên máy chạy | `scripts\get-numbers.ps1 -Save` |

## Tóm tắt kết quả (2026-12-15)

| Chỉ số | Giá trị |
|---|---|
| Tổng ca | 108 |
| Đạt / Thất bại | **108 / 0** |
| Phân chia theo Owner | Minh 61/61, Hùng 47/47 |
| Quy tắc nghiệp vụ có ca kiểm thử | 12/12 (BR1–BR12) |
| Sơ đồ lớp khớp mã | 68 kiểu · 206 thành viên · 90 quan hệ |
| Nhánh `demo/grid-layout` | 112 ca, 0 thất bại (108 trên `master` + 4 ca `GridLayoutTests`) |
| Cổng đạt | **8/8** |

Cổng **7 (Git)** đạt tại HEAD `c0ca388`: lịch sử có `minhlol` 53 và `Đoàn Việt Hùng` 10 —
mỗi người vượt sàn 10, tổng 63 commit (không tính merge). Mốc đầu tiên đạt là sau commit
thứ 10 của Hùng (`3d4611e`): `minhlol` 46, `Đoàn Việt Hùng` 10, tổng 56 commit. Nhóm
**không** dùng `--author` và không lùi ngày commit: commit thứ 10 là số liệu thật Hùng đo
trên máy mình.

> Trước đó cổng 7 từng báo đạt **giả**: 45 commit của Minh nằm dưới hai tên hiển thị
> (`minhlol` 20 + `Đinh Thế Minh` 25), nên `[20, 15]` đủ điều kiện trong khi Hùng mới có 9.
> Ngày 14/12 nhóm gộp về một tên `minhlol` bằng `git filter-branch --env-filter` (chỉ đổi
> trường tên, email/thông điệp/ngày giữ nguyên), để cổng chỉ còn điều kiện thật.

> `scripts\get-numbers.ps1` từng ghi `numbers.txt` với chữ Việt bị lỗi mã hoá khi console
> đặt bảng mã 437/850 (máy Hùng). Đã sửa: script ép bảng mã đầu ra UTF-8 cho mọi tiến trình
> con trước khi ghi tệp (`docs/evidence/numbers.txt` hiện là UTF-8 sạch).

> `*.trx` bị `.gitignore` chặn. Nếu cần đính kèm vào Git: `git add -f docs/evidence/team69.trx`.

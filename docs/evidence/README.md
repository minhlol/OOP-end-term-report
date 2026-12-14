# Minh chứng kiểm thử — nhóm 69

Thư mục này chứa kết quả máy sinh, không sửa tay. Sinh lại bằng:

```powershell
dotnet test tests\GraphLab.Tests --logger "trx;LogFileName=team69.trx"
python scripts\check_evidence.py
```

| Tệp | Nội dung | Sinh bởi |
|---|---|---|
| `team69.trx` | Kết quả 105 ca kiểm thử (mã TRX của `dotnet test`) | `dotnet test --logger trx` |
| `gates-run.txt` | Đầu ra tám cổng kiểm minh chứng | `python scripts\check_evidence.py` |

## Tóm tắt kết quả (2026-12-14)

| Chỉ số | Giá trị |
|---|---|
| Tổng ca | 105 |
| Đạt / Thất bại | **105 / 0** |
| Phân chia theo Owner | Minh 58/58, Hùng 47/47 |
| Quy tắc nghiệp vụ có ca kiểm thử | 12/12 (BR1–BR12) |
| Sơ đồ lớp khớp mã | 68 kiểu · 206 thành viên · 90 quan hệ |
| Nhánh `demo/grid-layout` | 109 ca, 0 thất bại (105 trên `master` + 4 ca `GridLayoutTests`) |
| Cổng đạt | **8/8** — nhưng đọc ghi chú dưới về cổng 7 |

Cổng **7 (Git)** hiện báo đạt, nhưng lý do chưa trọn vẹn: 35 commit của Minh nằm dưới hai
tên hiển thị (`minhlol` 20 và `Đinh Thế Minh` 15), còn Hùng mới có **9**. Cổng đếm theo
tên hiển thị nên `[20, 15]` đủ điều kiện, trong khi điều kiện thật là *mỗi người ≥ 10 dưới
một tên*. Cách xử lý: Hùng tạo commit thật thứ 10 (`scripts\get-numbers.ps1 -Save` rồi
commit `docs/evidence/numbers.txt`), sau đó gộp tên hiển thị của Minh về một tên. Nhóm
**không** dùng `--author` và không lùi ngày commit.

> `*.trx` bị `.gitignore` chặn. Nếu cần đính kèm vào Git: `git add -f docs/evidence/team69.trx`.

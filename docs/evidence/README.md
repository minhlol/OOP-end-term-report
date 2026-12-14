# Minh chứng kiểm thử — nhóm 69

Thư mục này chứa kết quả máy sinh, không sửa tay. Sinh lại bằng:

```powershell
dotnet test tests\GraphLab.Tests --logger "trx;LogFileName=team69.trx"
python scripts\check_evidence.py
```

| Tệp | Nội dung | Sinh bởi |
|---|---|---|
| `team69.trx` | Kết quả 75 ca kiểm thử (mã TRX của `dotnet test`) | `dotnet test --logger trx` |
| `gates-run.txt` | Đầu ra tám cổng kiểm minh chứng | `python scripts\check_evidence.py` |

## Tóm tắt kết quả (2026-12-14)

| Chỉ số | Giá trị |
|---|---|
| Tổng ca | 75 |
| Đạt / Thất bại | **75 / 0** |
| Phân chia theo Owner | Minh 39/39, Hùng 36/36 |
| Quy tắc nghiệp vụ có ca kiểm thử | 11/11 (BR1–BR11) |
| Sơ đồ lớp khớp mã | 59 kiểu · 161 thành viên · 77 quan hệ |
| Nhánh `demo/grid-layout` | 79 ca, 0 thất bại (75 trên `master` + 4 ca `GridLayoutTests`) |
| Cổng đạt | **7/8** — cổng 7 là cổng duy nhất còn thiếu |

Cổng **7 (Git)** chưa đạt vì số commit theo người: `master` có 36 commit, trong đó Hùng
**9** — còn thiếu **1** so với sàn 10/người (tổng đã vượt 20). Không có cách nào hợp lệ
để bù bằng commit của người khác: cổng đọc `git log --format=%an`, nên commit phải do
chính Hùng tạo từ máy Hùng. Nhóm **không** dùng `--author` và không lùi ngày commit.

Khi Hùng có commit thứ 10, `check_evidence.py` báo `8 PASS · 0 FAIL` và `--strict` cũng
đạt; khi đó sinh lại hai tệp trong thư mục này.

> `*.trx` bị `.gitignore` chặn. Nếu cần đính kèm vào Git: `git add -f docs/evidence/team69.trx`.

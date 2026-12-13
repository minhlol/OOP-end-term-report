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
| Ảnh được tham chiếu và tồn tại | 11 |
| Cổng đạt | **7/8** |

Cổng **7 (Git)** chưa đạt: `master` có 5 commit, toàn bộ của Minh. Cần Hùng commit phần
của mình từ máy Hùng (≥10 commit/người, ≥20 tổng). Nhóm **không** dùng `--author` để gán
tên cho commit do người khác tạo.

> `*.trx` bị `.gitignore` chặn. Nếu cần đính kèm vào Git: `git add -f docs/evidence/team69.trx`.

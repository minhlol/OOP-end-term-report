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
| Cổng đạt | **7/8** — cổng 7 là cổng duy nhất còn thiếu |

Cổng **7 (Git)** chưa đạt: `minhlol` có 45 commit, `Đoàn Việt Hùng` có **9** — thiếu một
commit nữa của Hùng cho đủ sàn 10/người (tổng đã vượt 20). Không có cách nào hợp lệ để bù
bằng commit của người khác: cổng đọc `git log --format=%an`, nên commit phải do chính Hùng
tạo từ máy Hùng. Nhóm **không** dùng `--author` và không lùi ngày commit.

> Trước đó cổng 7 báo đạt **giả**: 45 commit của Minh nằm dưới hai tên hiển thị
> (`minhlol` 20 + `Đinh Thế Minh` 25). Ngày 14/12 nhóm gộp về một tên `minhlol` bằng
> `git filter-branch --env-filter` (chỉ đổi trường tên, email/thông điệp/ngày giữ nguyên),
> nên con số bây giờ đúng bản chất: `[45, 9]`.

Khi Hùng có commit thứ 10, `check_evidence.py` báo `8 PASS · 0 FAIL`; khi đó sinh lại hai
tệp trong thư mục này.

> `*.trx` bị `.gitignore` chặn. Nếu cần đính kèm vào Git: `git add -f docs/evidence/team69.trx`.

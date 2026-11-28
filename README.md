# Hệ thống quản lý cửa hàng sách (C#, kiến trúc 3 tầng)

## Chạy chương trình
Yêu cầu Windows 10/11. Không cần cài thêm gì.

```
build.bat run     biên dịch và mở chương trình
build.bat test    biên dịch và chạy kiểm thử
python tests\test_sql.py    kiểm tra riêng script SQLite (cần Python)
```

Hoặc mở `BookStore.sln` bằng Visual Studio (chọn BookStore.GUI làm startup project, nhấn F5).
Giao diện được dựng bằng code nên không kéo thả được trong Designer.

| Tài khoản | Mật khẩu | Vai trò |
|---|---|---|
| admin | admin123 | Quản trị |
| kho | kho123 | Nhân viên kho |
| banhang | banhang123 | Nhân viên bán hàng |

Lần chạy đầu tạo `bookstore.db` cạnh tệp exe. Xóa tệp này để nạp lại dữ liệu mẫu.

## Cấu trúc
```
src/BookStore.GUI   Tầng trình bày (Windows Forms)
src/BookStore.BLL   Tầng nghiệp vụ, phân quyền
src/BookStore.DAL   Tầng dữ liệu (SQLite qua winsqlite3.dll)
src/BookStore.DTO   Đối tượng dùng chung
database/BookStore_SQLServer.sql   Script SQL Server (nộp bài)
database/sqlite/                   schema.sql, seed.sql (chương trình sử dụng)
tests/                             Kiểm thử
docs/                              Báo cáo
```

## Lưu ý
- Chương trình chạy bằng SQLite. Script SQL Server **chưa được chạy hay kiểm tra cú pháp trên SQL Server**.
- Mã nguồn dùng cú pháp C# 5 để biên dịch được bằng trình biên dịch có sẵn trong Windows.

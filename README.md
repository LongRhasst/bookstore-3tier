# Hệ thống quản lý cửa hàng sách (C#, kiến trúc 3 tầng)

## Chạy chương trình
Yêu cầu Windows 10/11.

### Kết nối SQL Server (mặc định)
1. Cài SQL Server (ví dụ bản Express) và SSMS.
2. Mở `database\BookStore_SQLServer.sql` trong SSMS, chạy một lần.
3. Sửa `Server=` trong `src\BookStore.GUI\App.config` cho đúng tên máy chủ, rồi build lại.
   (Hoặc sửa trực tiếp `bin\BookStore.exe.config`; lần build sau sẽ ghi đè.)

### Chạy không cần SQL Server
Đặt `connectionString=""` trong `App.config`: chương trình dùng SQLite, không cần cài gì thêm.

### Lệnh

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

Ở chế độ SQLite, lần chạy đầu tạo `bookstore.db` cạnh tệp exe. Xóa tệp này để nạp lại dữ liệu mẫu.

## Cấu trúc
```
src/BookStore.GUI   Tầng trình bày (Windows Forms)
src/BookStore.BLL   Tầng nghiệp vụ, phân quyền
src/BookStore.DAL   Tầng dữ liệu (SQL Server hoặc SQLite)
src/BookStore.DTO   Đối tượng dùng chung
database/BookStore_SQLServer.sql   Script SQL Server
database/sqlite/                   schema.sql, seed.sql (chế độ SQLite và kiểm thử)
tests/                             Kiểm thử
docs/                              Báo cáo
```

## Lưu ý
- Kiểm thử chỉ chạy trên SQLite. Phần kết nối và script SQL Server **chưa được chạy thử trên SQL Server thật**.
- Mã nguồn dùng cú pháp C# 5 để biên dịch được bằng trình biên dịch có sẵn trong Windows.

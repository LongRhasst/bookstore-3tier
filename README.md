# Hệ thống quản lý cửa hàng sách (C#, kiến trúc 3 tầng)

## Chạy chương trình
Yêu cầu Windows 10/11.

### Kết nối SQL Server (mặc định)
1. Cài SQL Server (ví dụ bản Express) và SSMS.
2. Mở `database\BookStore_SQLServer.sql` trong SSMS, chạy một lần.
3. Sửa `Server=` trong `src\BookStore.GUI\App.config` cho đúng tên máy chủ, rồi build lại.
   (Hoặc sửa trực tiếp `bin\BookStore.exe.config`; lần build sau sẽ ghi đè.)

### Lệnh

```
build.bat run     biên dịch và mở chương trình
build.bat test    biên dịch và chạy kiểm thử trên CSDL SQL Server tạm
```

Để chạy kiểm thử, đặt biến môi trường `BOOKSTORE_TEST_CONNECTION_STRING` thành chuỗi kết nối có quyền tạo/xóa CSDL kiểm thử; bộ test tự tạo CSDL tên `BookStoreTest_*` riêng cho từng ca và xóa sau khi chạy.

Hoặc mở `BookStore.sln` bằng Visual Studio (chọn BookStore.GUI làm startup project, nhấn F5).
Các form `LoginForm.cs`, `MainForm.cs`, `BooksView.cs`, `CategoriesForm.cs` có file
`.Designer.cs` và `.resx`, hỗ trợ kéo thả trực tiếp trong Visual Studio. Trong
Solution Explorer, nhấp phải file `.cs` → **View Designer** (hoặc **Shift+F7**).
Mở file `.cs` chính, không mở `.Designer.cs` để chỉnh bằng giao diện.

Bố cục lấy từ bài mẫu `btapTH3`: form chính MDI, đăng nhập 330 × 220,
quản lý sách 642 × 597 (mẫu Sinh viên), thể loại 641 × 585 (mẫu Môn học).
Đây là kích thước thiết kế trước khi Windows tự co giãn theo DPI và font.
Nhãn và trường dữ liệu được đổi sang sách/thể loại. Trong màn hình sách,
nhấp phải bảng để tìm kiếm, sửa và cập nhật giá; nhấp đúp một dòng để sửa.
Trong màn hình thể loại, nhấp đúp một dòng để đổi tên. Các chức năng nhập kho,
bán hàng, báo cáo, người dùng nằm trong menu Danh mục theo quyền tài khoản.
Các màn hình nghiệp vụ bổ sung này vẫn dựng bằng code, không có trong bài mẫu.

| Tài khoản | Mật khẩu | Vai trò |
|---|---|---|
| admin | admin123 | Quản trị |
| kho | kho123 | Nhân viên kho |
| banhang | banhang123 | Nhân viên bán hàng |

Ứng dụng chỉ kết nối SQL Server; cơ sở dữ liệu phải được chuẩn bị trước bằng script triển khai. Nếu cần kiểm thử, dùng chuỗi kết nối riêng có quyền tạo/xóa cơ sở dữ liệu kiểm thử.

## Cấu trúc
```
src/BookStore.GUI   Tầng trình bày (Windows Forms)
src/BookStore.BLL   Tầng nghiệp vụ, phân quyền
src/BookStore.DAL   Tầng dữ liệu (SQL Server)
src/BookStore.DTO   Đối tượng dùng chung
database/BookStore_SQLServer.sql   Script SQL Server
tests/                             Kiểm thử trên SQL Server
docs/                              Báo cáo
```

## Lưu ý
- Bộ kiểm thử SQL Server tạo các CSDL riêng theo từng ca; không trỏ `BOOKSTORE_TEST_CONNECTION_STRING` tới môi trường dữ liệu cần bảo toàn.
- Mã nguồn dùng cú pháp C# 5 để biên dịch được bằng trình biên dịch có sẵn trong Windows.

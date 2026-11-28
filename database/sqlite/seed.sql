-- Dữ liệu mẫu. Tài khoản: admin/admin123, kho/kho123, banhang/banhang123
-- Mật khẩu lưu dạng PBKDF2-SHA256 (số vòng:salt:hash)
INSERT INTO Roles (RoleId, RoleName) VALUES
    (1, 'Admin'),
    (2, 'Warehouse'),
    (3, 'Sales');

INSERT INTO Users (UserId, Username, PasswordHash, FullName, RoleId) VALUES
    (1, 'admin', '100000:qoyrE53Ebv75Unv5cEnNVQ==:S+z91AZxYOVkJQyjHXIlx5VzXD8e4um1v4LqcAW9wqY=', 'Quản trị viên', 1),
    (2, 'kho', '100000:ta1Z9F85YDt2+AYxSwFzbQ==:BVUc88f+RK5ClPj8Eahu6Ju2bO30Tz14jWkTRM47dsU=', 'Nhân viên kho', 2),
    (3, 'banhang', '100000:NSvoiFASTFkTbdC6O/Cvtg==:ZoSLbQiGlNaLriwskfBQLCem5/Ooiu2zKKBWNO8gG24=', 'Nhân viên bán hàng', 3);

INSERT INTO Categories (CategoryId, Name) VALUES
    (1, 'Văn học'),
    (2, 'Công nghệ thông tin'),
    (3, 'Kinh tế'),
    (4, 'Thiếu nhi');

INSERT INTO Suppliers (SupplierId, Name, Phone, Address) VALUES
    (1, 'Công ty Phát hành sách Phương Nam', '02838000001', 'TP. Hồ Chí Minh'),
    (2, 'Nhà sách Fahasa', '02838000002', 'TP. Hồ Chí Minh');

INSERT INTO Books (BookId, Code, Title, Author, Publisher, CategoryId, SalePrice, Quantity) VALUES
    (1, 'VH001', 'Dế Mèn phiêu lưu ký', 'Tô Hoài', 'Kim Đồng', 4, 55000, 40),
    (2, 'VH002', 'Số đỏ', 'Vũ Trọng Phụng', 'Văn học', 1, 72000, 25),
    (3, 'VH003', 'Tắt đèn', 'Ngô Tất Tố', 'Văn học', 1, 60000, 4),
    (4, 'IT001', 'Lập trình C# căn bản', 'Phạm Văn A', 'Giáo dục', 2, 120000, 30),
    (5, 'IT002', 'Cơ sở dữ liệu', 'Nguyễn Văn B', 'ĐHQG', 2, 95000, 18),
    (6, 'KT001', 'Kinh tế học vi mô', 'Trần Thị C', 'Kinh tế', 3, 110000, 12),
    (7, 'TN001', 'Truyện cổ tích Việt Nam', 'Nhiều tác giả', 'Kim Đồng', 4, 48000, 0);

INSERT INTO ImportReceipts (ReceiptId, SupplierId, UserId, CreatedAt, TotalAmount) VALUES
    (1, 1, 2, '2026-10-05 09:00:00', 4070000),
    (2, 2, 2, '2026-11-02 14:30:00', 1000000);

INSERT INTO ImportDetails (ReceiptId, BookId, Quantity, UnitCost) VALUES
    (1, 1, 40, 38000),
    (1, 4, 30, 85000),
    (2, 2, 20, 50000);

INSERT INTO Invoices (InvoiceId, UserId, CustomerName, CreatedAt, TotalAmount, PaymentMethod, AmountPaid, ChangeAmount) VALUES
    (1, 3, 'Lê Minh', '2026-10-12 10:15:00', 230000, 'CASH', 250000, 20000),
    (2, 3, 'Khách lẻ', '2026-11-08 16:40:00', 216000, 'TRANSFER', 216000, 0),
    (3, 3, 'Hoàng Anh', '2026-11-20 11:05:00', 370000, 'CARD', 370000, 0);

INSERT INTO InvoiceDetails (InvoiceId, BookId, Quantity, UnitPrice) VALUES
    (1, 1, 2, 55000),
    (1, 4, 1, 120000),
    (2, 2, 3, 72000),
    (3, 1, 5, 55000),
    (3, 5, 1, 95000);

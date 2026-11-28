-- ============================================================
-- HỆ THỐNG QUẢN LÝ CỬA HÀNG SÁCH - SCHEMA SQLite
-- Tiền tệ lưu bằng số nguyên (VND), ngày giờ dạng 'yyyy-MM-dd HH:mm:ss'
-- ============================================================
PRAGMA foreign_keys = ON;

CREATE TABLE Roles (
    RoleId   INTEGER PRIMARY KEY,
    RoleName TEXT NOT NULL UNIQUE
);

CREATE TABLE Users (
    UserId       INTEGER PRIMARY KEY AUTOINCREMENT,
    Username     TEXT NOT NULL UNIQUE COLLATE NOCASE,
    PasswordHash TEXT NOT NULL,
    FullName     TEXT NOT NULL,
    RoleId       INTEGER NOT NULL REFERENCES Roles(RoleId),
    IsActive     INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0,1))
);

CREATE TABLE Categories (
    CategoryId INTEGER PRIMARY KEY AUTOINCREMENT,
    Name       TEXT NOT NULL UNIQUE
);

CREATE TABLE Books (
    BookId     INTEGER PRIMARY KEY AUTOINCREMENT,
    Code       TEXT NOT NULL UNIQUE COLLATE NOCASE,
    Title      TEXT NOT NULL,
    Author     TEXT NOT NULL DEFAULT '',
    Publisher  TEXT NOT NULL DEFAULT '',
    CategoryId INTEGER NOT NULL REFERENCES Categories(CategoryId),
    SalePrice  INTEGER NOT NULL CHECK (SalePrice >= 0),
    Quantity   INTEGER NOT NULL DEFAULT 0 CHECK (Quantity >= 0),
    IsActive   INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0,1))
);

CREATE TABLE PriceHistory (
    HistoryId INTEGER PRIMARY KEY AUTOINCREMENT,
    BookId    INTEGER NOT NULL REFERENCES Books(BookId) ON DELETE CASCADE,
    OldPrice  INTEGER NOT NULL,
    NewPrice  INTEGER NOT NULL,
    ChangedAt TEXT NOT NULL,
    UserId    INTEGER NOT NULL REFERENCES Users(UserId)
);

CREATE TABLE Suppliers (
    SupplierId INTEGER PRIMARY KEY AUTOINCREMENT,
    Name       TEXT NOT NULL UNIQUE,
    Phone      TEXT NOT NULL DEFAULT '',
    Address    TEXT NOT NULL DEFAULT ''
);

CREATE TABLE ImportReceipts (
    ReceiptId   INTEGER PRIMARY KEY AUTOINCREMENT,
    SupplierId  INTEGER NOT NULL REFERENCES Suppliers(SupplierId),
    UserId      INTEGER NOT NULL REFERENCES Users(UserId),
    CreatedAt   TEXT NOT NULL,
    TotalAmount INTEGER NOT NULL CHECK (TotalAmount >= 0)
);

CREATE TABLE ImportDetails (
    ReceiptId INTEGER NOT NULL REFERENCES ImportReceipts(ReceiptId) ON DELETE CASCADE,
    BookId    INTEGER NOT NULL REFERENCES Books(BookId),
    Quantity  INTEGER NOT NULL CHECK (Quantity > 0),
    UnitCost  INTEGER NOT NULL CHECK (UnitCost >= 0),
    PRIMARY KEY (ReceiptId, BookId)
);

CREATE TABLE Invoices (
    InvoiceId     INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId        INTEGER NOT NULL REFERENCES Users(UserId),
    CustomerName  TEXT NOT NULL DEFAULT '',
    CreatedAt     TEXT NOT NULL,
    TotalAmount   INTEGER NOT NULL CHECK (TotalAmount >= 0),
    PaymentMethod TEXT NOT NULL CHECK (PaymentMethod IN ('CASH','TRANSFER','CARD')),
    AmountPaid    INTEGER NOT NULL,
    ChangeAmount  INTEGER NOT NULL CHECK (ChangeAmount >= 0),
    CHECK (AmountPaid - ChangeAmount = TotalAmount)
);

CREATE TABLE InvoiceDetails (
    InvoiceId INTEGER NOT NULL REFERENCES Invoices(InvoiceId) ON DELETE CASCADE,
    BookId    INTEGER NOT NULL REFERENCES Books(BookId),
    Quantity  INTEGER NOT NULL CHECK (Quantity > 0),
    UnitPrice INTEGER NOT NULL CHECK (UnitPrice >= 0),
    PRIMARY KEY (InvoiceId, BookId)
);

CREATE INDEX IX_Books_Category ON Books(CategoryId);
CREATE INDEX IX_Invoices_CreatedAt ON Invoices(CreatedAt);
CREATE INDEX IX_InvoiceDetails_Book ON InvoiceDetails(BookId);
CREATE INDEX IX_ImportDetails_Book ON ImportDetails(BookId);

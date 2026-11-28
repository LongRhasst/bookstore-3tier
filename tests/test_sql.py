"""Kiem tra rieng file SQL tren SQLite trong bo nho:  python tests/test_sql.py"""
import pathlib
import sqlite3

folder = pathlib.Path(__file__).resolve().parent.parent / "database" / "sqlite"
db = sqlite3.connect(":memory:")
db.executescript((folder / "schema.sql").read_text(encoding="utf-8"))
db.executescript((folder / "seed.sql").read_text(encoding="utf-8"))
db.execute("PRAGMA foreign_keys = ON")


def one(sql):
    return db.execute(sql).fetchone()[0]


def rejected(sql):
    try:
        db.execute(sql)
    except sqlite3.IntegrityError:
        return True
    return False


checks = {
    "khong vi pham khoa ngoai": not db.execute("PRAGMA foreign_key_check").fetchall(),
    "toan ven tep": one("PRAGMA integrity_check") == "ok",
    "tong hoa don khop chi tiet": one(
        "SELECT COUNT(*) FROM Invoices i WHERE TotalAmount <> "
        "(SELECT SUM(Quantity*UnitPrice) FROM InvoiceDetails d WHERE d.InvoiceId=i.InvoiceId)") == 0,
    "tong phieu nhap khop chi tiet": one(
        "SELECT COUNT(*) FROM ImportReceipts r WHERE TotalAmount <> "
        "(SELECT SUM(Quantity*UnitCost) FROM ImportDetails d WHERE d.ReceiptId=r.ReceiptId)") == 0,
    "chan ton kho am": rejected("UPDATE Books SET Quantity = -1 WHERE BookId = 1"),
    "chan gia am": rejected("UPDATE Books SET SalePrice = -1 WHERE BookId = 1"),
    "chan trung ma sach": rejected(
        "INSERT INTO Books(Code,Title,CategoryId,SalePrice) VALUES('vh001','x',1,1)"),
    "chan xoa the loai con sach": rejected("DELETE FROM Categories WHERE CategoryId = 1"),
    "chan xoa sach da ban": rejected("DELETE FROM Books WHERE BookId = 1"),
    "chan so luong ban bang 0": rejected("INSERT INTO InvoiceDetails VALUES(1, 3, 0, 1000)"),
}
for name, ok in checks.items():
    print("[%s] %s" % ("DAT" if ok else "LOI", name))
failed = sum(not ok for ok in checks.values())
print("%d dat, %d loi" % (len(checks) - failed, failed))
raise SystemExit(1 if failed else 0)

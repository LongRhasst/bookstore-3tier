using System;
using System.Collections.Generic;

namespace BookStore.DTO
{
    public enum Role { Admin = 1, Warehouse = 2, Sales = 3 }

    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string FullName { get; set; }
        public Role Role { get; set; }
        public bool IsActive { get; set; }
    }

    public class Category
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public override string ToString() { return Name; }
    }

    public class Book
    {
        public int BookId { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Publisher { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public long SalePrice { get; set; }
        public int Quantity { get; set; }
        public override string ToString() { return Code + " - " + Title; }
    }

    public class Supplier
    {
        public int SupplierId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public override string ToString() { return Name; }
    }

    /// <summary>Một dòng của phiếu nhập hoặc hóa đơn bán.</summary>
    public class LineItem
    {
        public int BookId { get; set; }
        public string BookTitle { get; set; }
        public int Quantity { get; set; }
        public long UnitPrice { get; set; }
        public long Amount { get { return Quantity * UnitPrice; } }
    }

    public class ImportReceipt
    {
        public int ReceiptId { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public DateTime CreatedAt { get; set; }
        public long TotalAmount { get; set; }
        public List<LineItem> Lines { get; set; }
    }

    public class Invoice
    {
        public int InvoiceId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string CustomerName { get; set; }
        public DateTime CreatedAt { get; set; }
        public long TotalAmount { get; set; }
        public string PaymentMethod { get; set; }
        public long AmountPaid { get; set; }
        public long ChangeAmount { get; set; }
        public List<LineItem> Lines { get; set; }
    }

    public class RevenueRow
    {
        public string Period { get; set; }
        public int InvoiceCount { get; set; }
        public long Revenue { get; set; }
    }

    public class StockRow
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public string CategoryName { get; set; }
        public int Quantity { get; set; }
        public long SalePrice { get; set; }
        public long StockValue { get; set; }
    }

    public class BestSellerRow
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public int SoldQuantity { get; set; }
        public long Revenue { get; set; }
    }
}

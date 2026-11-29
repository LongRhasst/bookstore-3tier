using System;
using System.Windows.Forms;
using BookStore.BLL;
using BookStore.DTO;

namespace BookStore.GUI
{
    public partial class BooksView : Form
    {
        private readonly AppServices app;
        private string keyword = "";
        private int categoryId;

        public BooksView()
        {
            InitializeComponent();
            btnThem.Click += (s, e) => Ui.Try(AddBook);
            btnSua.Click += (s, e) => Ui.Try(EditBook);
            btnXoa.Click += (s, e) => Ui.Try(DeleteBook);
            btnThoat.Click += (s, e) => Close();
        }

        public BooksView(AppServices app) : this()
        {
            this.app = app;
            bool manage = app.Session.Can(Permission.ManageBooks);
            btnThem.Enabled = manage;
            btnSua.Enabled = manage;
            btnXoa.Enabled = manage;
            var menu = new ContextMenuStrip();
            menu.Items.Add("Tìm kiếm / lọc", null, (s, e) => Ui.Try(Filter));
            menu.Items.Add("Tải lại", null, (s, e) => Ui.Try(Reload));
            if (manage)
            {
                menu.Items.Add("Sửa sách", null, (s, e) => Ui.Try(EditBook));
                menu.Items.Add("Cập nhật giá", null, (s, e) => Ui.Try(ChangePrice));
                dgvSach.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Ui.Try(EditBook); };
            }
            dgvSach.ContextMenuStrip = menu;
            FormClosed += (s, e) => menu.Dispose();
            Activated += (s, e) => Ui.Try(Reload);
            Load += (s, e) => Ui.Try(Reload);
        }

        public void Reload()
        {
            if (app == null) return;
            var selected = cboTheLoai.SelectedItem as Category;
            var categories = app.Books.Categories();
            Ui.Fill(cboTheLoai, categories);
            if (selected != null)
            {
                int index = categories.FindIndex(c => c.CategoryId == selected.CategoryId);
                if (index >= 0) cboTheLoai.SelectedIndex = index;
            }
            Ui.Bind(dgvSach, app.Books.Search(keyword, categoryId));
        }

        private void AddBook()
        {
            if (app == null) return;
            var category = cboTheLoai.SelectedItem as Category;
            app.Books.Add(new Book
            {
                Title = txtTenSach.Text, Code = txtMaSach.Text, Author = txtTacGia.Text,
                CategoryId = category == null ? 0 : category.CategoryId, SalePrice = (long)nudGiaBan.Value
            });
            Reload();
            txtTenSach.Clear();
            txtMaSach.Clear();
            txtTacGia.Clear();
            nudGiaBan.Value = 0;
            txtTenSach.Focus();
        }

        private Book Current()
        {
            var book = Ui.Selected<Book>(dgvSach);
            if (book == null) throw new BusinessException("Hãy chọn một cuốn sách.");
            return book;
        }

        private void DeleteBook()
        {
            if (app == null) return;
            var book = Current();
            if (!Ui.Confirm("Xóa sách \"" + book.Title + "\"?")) return;
            app.Books.Delete(book.BookId);
            Reload();
        }

        private void EditBook()
        {
            var existing = Current();
            var code = new TextBox { Text = existing.Code };
            var title = new TextBox { Text = existing.Title };
            var author = new TextBox { Text = existing.Author };
            var publisher = new TextBox { Text = existing.Publisher };
            var category = Ui.Combo(260);
            var categories = app.Books.Categories();
            Ui.Fill(category, categories);
            category.SelectedIndex = categories.FindIndex(c => c.CategoryId == existing.CategoryId);
            if (Ui.Dialog("Sửa sách", () =>
            {
                var selected = category.SelectedItem as Category;
                app.Books.Update(new Book
                {
                    BookId = existing.BookId, Code = code.Text, Title = title.Text, Author = author.Text,
                    Publisher = publisher.Text, CategoryId = selected == null ? 0 : selected.CategoryId
                });
            }, "Mã sách", code, "Tên sách", title, "Tác giả", author, "Nhà xuất bản", publisher, "Thể loại", category))
                Reload();
        }

        private void ChangePrice()
        {
            var book = Current();
            var price = Ui.Number(1000000000, book.SalePrice);
            if (Ui.Dialog("Cập nhật giá: " + book.Title, () => app.Books.ChangePrice(book.BookId, (long)price.Value),
                "Giá bán mới", price)) Reload();
        }

        private void Filter()
        {
            var search = new TextBox { Text = keyword };
            var category = Ui.Combo(260);
            category.Items.Add(new Category { CategoryId = 0, Name = "(Tất cả)" });
            foreach (var item in app.Books.Categories()) category.Items.Add(item);
            category.SelectedIndex = 0;
            for (int i = 0; i < category.Items.Count; i++)
                if (((Category)category.Items[i]).CategoryId == categoryId) category.SelectedIndex = i;
            if (Ui.Dialog("Tìm kiếm sách", () =>
            {
                keyword = search.Text;
                categoryId = ((Category)category.SelectedItem).CategoryId;
            }, "Tìm kiếm", search, "Thể loại", category)) Reload();
        }
    }
}

using System.Collections.Generic;
using System.Windows.Forms;
using BookStore.BLL;
using BookStore.DTO;

namespace BookStore.GUI
{
    /// <summary>Quản lý sách: thêm, sửa, xóa, cập nhật giá, phân loại.</summary>
    public class BooksView : ViewBase
    {
        private readonly TextBox keyword = new TextBox { Width = 220 };
        private readonly ComboBox category = Ui.Combo(180);
        private readonly DataGridView grid = Ui.Grid("Code|Mã", "Title|Tên sách", "Author|Tác giả", "Publisher|Nhà XB",
            "CategoryName|Thể loại", "SalePrice|Giá bán", "Quantity|Tồn kho");
        private bool loading;

        public BooksView(AppServices app) : base(app)
        {
            var filter = Ui.Bar(Ui.Label("Tìm kiếm"), keyword, Ui.Label("Thể loại"), category);
            keyword.TextChanged += (s, e) => Ui.Try(Search);
            category.SelectedIndexChanged += (s, e) => { if (!loading) Ui.Try(Search); };

            var actions = Ui.Bar(
                Ui.Button("Thêm sách", () => Edit(null)),
                Ui.Button("Sửa", () => Edit(Current())),
                Ui.Button("Cập nhật giá", ChangePrice),
                Ui.Button("Xóa", Delete),
                Ui.Button("Thêm thể loại", () => EditCategory(false)),
                Ui.Button("Sửa thể loại đang lọc", () => EditCategory(true)),
                Ui.Button("Xóa thể loại đang lọc", DeleteCategory));
            actions.Visible = app.Session.Can(Permission.ManageBooks);
            Controls.Add(Ui.Stack(grid, filter, actions));
        }

        public override void Reload()
        {
            int selected = SelectedCategoryId();
            loading = true;
            var items = new List<Category> { new Category { CategoryId = 0, Name = "(Tất cả)" } };
            items.AddRange(App.Books.Categories());
            Ui.Fill(category, items);
            int index = items.FindIndex(c => c.CategoryId == selected);
            category.SelectedIndex = index < 0 ? 0 : index;
            loading = false;
            Search();
        }

        private int SelectedCategoryId()
        {
            var c = category.SelectedItem as Category;
            return c == null ? 0 : c.CategoryId;
        }

        private void Search()
        {
            Ui.Bind(grid, App.Books.Search(keyword.Text, SelectedCategoryId()));
        }

        private Book Current()
        {
            var book = Ui.Selected<Book>(grid);
            if (book == null) throw new BusinessException("Hãy chọn một cuốn sách.");
            return book;
        }

        private void Edit(Book existing)
        {
            var code = new TextBox();
            var title = new TextBox();
            var author = new TextBox();
            var publisher = new TextBox();
            var cat = Ui.Combo(260);
            var price = Ui.Number(1000000000, 0);
            var categories = App.Books.Categories();
            Ui.Fill(cat, categories);
            if (existing != null)
            {
                code.Text = existing.Code;
                title.Text = existing.Title;
                author.Text = existing.Author;
                publisher.Text = existing.Publisher;
                cat.SelectedIndex = categories.FindIndex(c => c.CategoryId == existing.CategoryId);
            }

            var fields = new List<object>
            {
                "Mã sách", code, "Tên sách", title, "Tác giả", author, "Nhà xuất bản", publisher, "Thể loại", cat
            };
            // Giá chỉ nhập khi thêm mới; về sau đổi bằng nút "Cập nhật giá" để có lịch sử
            if (existing == null) fields.AddRange(new object[] { "Giá bán", price });

            bool ok = Ui.Dialog(existing == null ? "Thêm sách" : "Sửa sách", () =>
            {
                var selected = cat.SelectedItem as Category;
                var book = new Book
                {
                    BookId = existing == null ? 0 : existing.BookId,
                    Code = code.Text, Title = title.Text, Author = author.Text, Publisher = publisher.Text,
                    CategoryId = selected == null ? 0 : selected.CategoryId, SalePrice = (long)price.Value
                };
                if (existing == null) App.Books.Add(book);
                else App.Books.Update(book);
            }, fields.ToArray());
            if (ok) Search();
        }

        private void ChangePrice()
        {
            var book = Current();
            var price = Ui.Number(1000000000, book.SalePrice);
            if (Ui.Dialog("Cập nhật giá: " + book.Title, () => App.Books.ChangePrice(book.BookId, (long)price.Value),
                    "Giá bán mới", price))
                Search();
        }

        private void Delete()
        {
            var book = Current();
            if (!Ui.Confirm("Xóa sách \"" + book.Title + "\"?")) return;
            App.Books.Delete(book.BookId);
            Search();
        }

        private void EditCategory(bool rename)
        {
            int id = SelectedCategoryId();
            if (rename && id == 0) throw new BusinessException("Hãy chọn thể loại ở ô lọc trước.");
            var name = new TextBox { Text = rename ? category.Text : "" };
            if (Ui.Dialog(rename ? "Sửa thể loại" : "Thêm thể loại", () =>
                {
                    if (rename) App.Books.RenameCategory(id, name.Text);
                    else App.Books.AddCategory(name.Text);
                }, "Tên thể loại", name))
                Reload();
        }

        private void DeleteCategory()
        {
            int id = SelectedCategoryId();
            if (id == 0) throw new BusinessException("Hãy chọn thể loại ở ô lọc trước.");
            if (!Ui.Confirm("Xóa thể loại \"" + category.Text + "\"?")) return;
            App.Books.DeleteCategory(id);
            Reload();
        }
    }
}

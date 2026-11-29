using System;
using System.Linq;
using System.Windows.Forms;
using BookStore.BLL;
using BookStore.DTO;

namespace BookStore.GUI
{
    public partial class CategoriesForm : Form
    {
        private readonly AppServices app;

        public CategoriesForm()
        {
            InitializeComponent();
            btnThem.Click += (s, e) => Ui.Try(AddCategory);
            btnSua.Click += (s, e) => Ui.Try(RenameCategory);
            btnXoa.Click += (s, e) => Ui.Try(DeleteCategory);
            btnThoat.Click += (s, e) => Close();
        }

        public CategoriesForm(AppServices app) : this()
        {
            this.app = app;
            bool manage = app.Session.Can(Permission.ManageBooks);
            btnThem.Enabled = manage;
            btnSua.Enabled = manage;
            btnXoa.Enabled = manage;
            dgvTheLoai.SelectionChanged += (s, e) =>
            {
                if (dgvTheLoai.CurrentRow == null) return;
                txtMaTheLoai.Text = Convert.ToString(dgvTheLoai.CurrentRow.Cells["CategoryId"].Value);
                txtSoSach.Text = Convert.ToString(dgvTheLoai.CurrentRow.Cells["BookCount"].Value);
            };
            if (manage) dgvTheLoai.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Ui.Try(RenameCategory); };
            Activated += (s, e) => Ui.Try(Reload);
            Load += (s, e) => Ui.Try(Reload);
        }

        public void Reload()
        {
            if (app == null) return;
            var books = app.Books.Search("", 0);
            var categories = app.Books.Categories().Select(c => new
            {
                c.Name, c.CategoryId, BookCount = books.Count(b => b.CategoryId == c.CategoryId)
            }).ToList();
            Ui.Bind(dgvTheLoai, categories);
            if (categories.Count == 0) { txtMaTheLoai.Clear(); txtSoSach.Clear(); }
        }

        private void AddCategory()
        {
            if (app == null) return;
            app.Books.AddCategory(txtTenTheLoai.Text);
            Reload();
            txtTenTheLoai.Clear();
            txtTenTheLoai.Focus();
        }

        private int CurrentId()
        {
            if (dgvTheLoai.CurrentRow == null) throw new BusinessException("Hãy chọn một thể loại.");
            return Convert.ToInt32(dgvTheLoai.CurrentRow.Cells["CategoryId"].Value);
        }

        private void DeleteCategory()
        {
            if (app == null) return;
            int id = CurrentId();
            if (!Ui.Confirm("Xóa thể loại đang chọn?")) return;
            app.Books.DeleteCategory(id);
            Reload();
        }

        private void RenameCategory()
        {
            int id = CurrentId();
            var categoryId = Ui.Number(int.MaxValue, id);
            var name = new TextBox { Text = Convert.ToString(dgvTheLoai.CurrentRow.Cells["Name"].Value) };
            if (Ui.Dialog("Sửa thể loại", () => app.Books.UpdateCategory(id, (int)categoryId.Value, name.Text),
                "Mã thể loại", categoryId, "Tên thể loại", name)) Reload();
        }
    }
}

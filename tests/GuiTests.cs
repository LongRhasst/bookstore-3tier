using System;
using System.ComponentModel.Design;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using BookStore.BLL;
using BookStore.GUI;

namespace BookStore.Tests
{
    internal static class GuiTests
    {
        private static void Check(bool condition, string message)
        {
            if (!condition) throw new Exception(message);
        }

        private static Control Find(Control parent, string name)
        {
            return parent.Controls.Find(name, true).Single();
        }

        private static void Call(object instance, string name, params object[] args)
        {
            instance.GetType().GetMethod(name, BindingFlags.NonPublic | BindingFlags.Instance).Invoke(instance, args);
        }

        [STAThread]
        private static int Main(string[] args)
        {
            Application.EnableVisualStyles();
            try
            {
                // Designer phải khởi tạo từng form được mà không cần đăng nhập hay CSDL.
                foreach (Type type in new[] { typeof(LoginForm), typeof(MainForm), typeof(BooksView), typeof(CategoriesForm) })
                {
                    Check(type.BaseType == typeof(Form), type.Name + " must derive directly from Form");
                    using (var surface = new DesignSurface(type))
                    {
                        Check(surface.IsLoaded, type.Name + " designer failed to load");
                        var host = (IDesignerHost)surface.GetService(typeof(IDesignerHost));
                        Check(host.RootComponent is Form, type.Name + " designer has no form");
                    }
                }
                Console.WriteLine("PASS: all four forms load in a WinForms design host without a database.");
                if (args.Length == 0) throw new ArgumentException("Thiếu đường dẫn BookStore_SQLServer.sql.");

                using (var testDatabase = SqlServerTestDatabase.Create(args[0]))
                {
                var app = AppServices.ForSqlServer(testDatabase.ConnectionString);
                app.Auth.Login("admin", "admin123");
                using (var books = new BooksView(app))
                using (var categories = new CategoriesForm(app))
                using (var parent = new UserControl { Size = new Size(1000, 800) })
                {
                    books.TopLevel = false;
                    books.FormBorderStyle = FormBorderStyle.None;
                    parent.Controls.Add(books);
                    books.Visible = true;
                    var handle = parent.Handle;
                    books.CreateControl();
                    books.Reload();
                    var grid = (DataGridView)Find(books, "dgvSach");
                    Check(grid.Rows.Count > 0, "Books did not load");
                    Check(books.Controls.OfType<Button>().Count() == 4, "Book management should show add, edit, delete and close buttons");
                    Check(Find(books, "btnSua").Enabled, "Book edit button should be enabled for admin");
                    Check(grid.Top > Find(books, "btnThem").Bottom, "Grid must be below the buttons");
                    Find(books, "txtTenSach").Text = "Designer test book";
                    Find(books, "txtMaSach").Text = "GUI-TEST";
                    Find(books, "txtTacGia").Text = "Author";
                    ((NumericUpDown)Find(books, "nudGiaBan")).Value = 12000;
                    Call(books, "AddBook");
                    Check(app.Books.Search("GUI-TEST", 0).Count == 1, "Add book failed");
                    Check(Find(books, "txtTenSach").Text == "", "Add must clear inputs like the sample");
                    categories.TopLevel = false;
                    categories.FormBorderStyle = FormBorderStyle.None;
                    parent.Controls.Add(categories);
                    categories.Visible = true;
                    categories.CreateControl();
                    categories.Reload();
                    Find(categories, "txtTenTheLoai").Text = "Designer test category";
                    Call(categories, "AddCategory");
                    var testCategory = app.Books.Categories().Single(c => c.Name == "Designer test category");
                    Check(testCategory != null, "Add category failed");
                    Check(((TextBox)Find(categories, "txtMaTheLoai")).ReadOnly, "Generated category ID must be read-only");
                    Check(Find(categories, "btnSua").Enabled, "Category edit button should be enabled for admin");
                    Console.WriteLine("PASS: sample layout, data loading, add actions and category edit availability.");
                    if (args.Length > 1)
                    {
                        Directory.CreateDirectory(args[1]);
                        SavePreview(books, Path.Combine(args[1], "books.png"));
                        SavePreview(categories, Path.Combine(args[1], "categories.png"));
                    }
                }
                using (var main = new MainForm(app))
                {
                    Check(main.IsMdiContainer, "Main form must be MDI");
                    Check(main.MainMenuStrip.Items.Count == 3, "Main form must have three menus");
                    Func<Form> create = () => new BooksView(app);
                    Call(main, "OpenChild", "Sách", create);
                    Call(main, "OpenChild", "Sách", create);
                    Check(main.MdiChildren.Length == 1, "Opening the same form twice must activate the existing form");
                }
                app.Auth.Logout();
                app.Auth.Login("banhang", "banhang123");
                using (var books = new BooksView(app))
                using (var categories = new CategoriesForm(app))
                {
                    Check(!Find(books, "btnThem").Enabled && !Find(books, "btnSua").Enabled &&
                        !Find(books, "btnXoa").Enabled, "Sales cannot manage books");
                    Check(!Find(categories, "btnThem").Enabled && !Find(categories, "btnSua").Enabled &&
                        !Find(categories, "btnXoa").Enabled, "Sales cannot manage categories");
                }
                Console.WriteLine("PASS: MDI reuses child forms and sales permissions remain enforced.");
                }
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex);
                return 1;
            }
        }

        private static void SavePreview(Form form, string path)
        {
            using (var bitmap = new Bitmap(form.Width, form.Height))
            {
                form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, form.Size));
                bitmap.Save(path);
            }
        }
    }
}
